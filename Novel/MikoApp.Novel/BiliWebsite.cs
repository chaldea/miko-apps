using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using System.Text.RegularExpressions;

namespace MikoApp.Novel;

internal sealed class BiliWebsite : IDisposable
{
    private readonly HttpClient _http = new() { BaseAddress = new("https://www.bilinovel.com"), Timeout = TimeSpan.FromSeconds(20) };

    private async Task<IDocument> Page(string path, CancellationToken ct)
    {
        var html = await _http.GetStringAsync(path, ct);
        return await new HtmlParser().ParseDocumentAsync(html, ct);
    }

    public async Task<Book[]> Browse(string path, CancellationToken ct)
    {
        using var doc = await Page(path, ct);
        var books = Cards(doc);
        return books.Length > 0 ? books : throw new InvalidDataException("站点未返回书目，请稍后重试。");
    }
    public async Task<SearchResult> Search(string query, CancellationToken ct)
    {
        using var form = new FormUrlEncodedContent(new Dictionary<string,string> { ["searchkey"] = query });
        using var response = await _http.PostAsync("/search.html", form, ct);
        response.EnsureSuccessStatusCode();
        using var doc = await new HtmlParser().ParseDocumentAsync(await response.Content.ReadAsStringAsync(ct), ct);
        if (doc.QuerySelector(".errorpage") != null || doc.Title?.Contains("错误") == true)
            throw new InvalidDataException("站点暂未提供搜索结果。");
        if (doc.Title?.Contains("验证") == true)
        {
            var home = await Browse("/", ct);
            return new(home.Where(b => (b.Title + b.Author).Contains(query, StringComparison.OrdinalIgnoreCase)).ToArray(),
                "官网全站搜索需要验证，以下为在线首页书目的匹配结果。");
        }
        return new(Cards(doc));
    }

    private static Book[] Cards(IDocument doc)
    {
        var books = new Dictionary<string, Book>();
        foreach (var a in doc.QuerySelectorAll("a[href]"))
        {
            var id = Regex.Match(a.GetAttribute("href")!, @"^/novel/(\d+)\.html$");
            var img = a.QuerySelector("img[alt]");
            if (!id.Success || img == null) continue;
            var cover = img.GetAttribute("data-src") ?? img.GetAttribute("src");
            var title = img.GetAttribute("alt");
            if (string.IsNullOrWhiteSpace(cover) || string.IsNullOrWhiteSpace(title)) continue;
            string key = id.Groups[1].Value;
            books.TryAdd(key, new(key, title, a.ParentElement?.QuerySelector(".module-slide-author .gray, .book-author")?.TextContent.Trim() ?? "",
                "", a.QuerySelector(".book-intro")?.TextContent.Trim() ?? "", new Uri(new Uri("https://www.bilinovel.com/"), cover).AbsoluteUri, []) { Score = a.QuerySelector(".corner em")?.TextContent.Trim() ?? "" });
        }
        return books.Values.ToArray();
    }

    public async Task<Book> Detail(string id, CancellationToken ct)
    {
        if (!id.All(char.IsAsciiDigit)) throw new InvalidDataException("无效书号");
        using var detail = await Page($"/novel/{id}.html", ct);
        string Meta(string name) => detail.QuerySelector($"meta[property='og:{name}']")?.GetAttribute("content")?.Trim() ?? "";
        using var catalog = await Page($"/novel/{id}/catalog", ct);
        var chapters = catalog.QuerySelectorAll(".jsChapter a[href]").Select(a =>
            new Chapter(a.GetAttribute("href")!, a.TextContent.Trim())).Where(c => Regex.IsMatch(c.Id, $@"^/novel/{id}/\d+\.html$")).ToArray();
        if (chapters.Length == 0 || Meta("title") == "") throw new InvalidDataException("站点未返回本书目录。");
        return new(id, Meta("title"), Meta("novel:author"), Meta("novel:category"), Meta("description"), Meta("image"), chapters)
        {
            Tags = detail.QuerySelectorAll(".tag-small.red a").Take(3).Select(e => e.TextContent.Trim()).ToArray(),
            Score = detail.QuerySelector(".score-num")?.TextContent.Trim() ?? "",
            Info = string.Concat(detail.QuerySelectorAll("p.book-meta.book-layout-inline").Take(2).Select(e => e.TextContent.Trim())),
            Latest = Meta("novel:latest_chapter_name"), Updated = Meta("novel:update_time")
        };
    }

    public async Task<string> Read(string path, CancellationToken ct)
    {
        var parts = new List<string>();
        var chapter = path[..^".html".Length];
        var page = path;
        var seen = new HashSet<string>();
        while (seen.Add(page))
        {
            using var doc = await Page(page, ct);
            var paragraphs = doc.QuerySelectorAll("#acontent p").Select(p => p.TextContent.Trim()).Where(t => t.Length > 0);
            string body = string.Join("\n\n", paragraphs);
            if (body.Length == 0) throw new InvalidDataException("本章暂无可显示的文字。");
            parts.Add(body.Replace("（內容加載失敗！請刷新或更換瀏覽器）", "（官网仅返回本段试读）"));
            var navigation = doc.Scripts.FirstOrDefault(s => s.TextContent.Contains("url_next"))?.TextContent ?? "";
            var next = Regex.Match(navigation, "url_next\\s*:\\s*['\"](?<path>[^'\"]+)['\"]").Groups["path"].Value;
            if (!Regex.IsMatch(next, "^" + Regex.Escape(chapter) + @"_\d+\.html$")) break;
            page = next;
        }
        return string.Join("\n\n", parts);
    }
    public void Dispose() => _http.Dispose();
}
