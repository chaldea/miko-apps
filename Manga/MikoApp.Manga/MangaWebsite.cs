using System.Text.RegularExpressions;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;

namespace MikoApp.Manga;

internal sealed class MangaWebsite
{
    private static readonly Uri Origin = new("https://www.dm5.com/");
    private static readonly HttpClient Http = new() { Timeout = TimeSpan.FromSeconds(18) };
    private static readonly Regex ComicId = new("^manhua-[a-z0-9-]+$");
    private static readonly Regex ChapterId = new("^m[0-9]+$");

    public async Task<Comic[]> Browse(string page, CancellationToken ct)
    {
        var doc = await Document(page, ct);
        var list = new List<Comic>();
        foreach (var item in doc.QuerySelectorAll(".mh-card-wrap, .mh-item"))
        {
            var title = item.QuerySelector(".title a[href^='/manhua-']");
            var info = item.QuerySelector(".manga-info");
            var id = title?.GetAttribute("href")?.Trim('/') ?? "";
            if (!ComicId.IsMatch(id) || list.Any(c => c.Id == id)) continue;
            var image = Regex.Match(item.QuerySelector(".mh-cover")?.GetAttribute("style") ?? "", """url\(['"]?([^)'"]+)""").Groups[1].Value;
            list.Add(new Comic(id, title!.TextContent.Trim(), ImageUrl(image), ImageUrl(info?.GetAttribute("tc") ?? ""),
                info?.GetAttribute("au")?.Split('-')[0] ?? "", "", info?.GetAttribute("tt") ?? "",
                item.QuerySelector(".chapter a")?.TextContent.Trim() ?? ""));
        }
        return list.Take(36).ToArray();
    }

    public async Task<ComicDetail> Detail(string id, CancellationToken ct)
    {
        if (!ComicId.IsMatch(id)) throw new InvalidOperationException("无效的作品编号");
        var doc = await Document($"/{id}/", ct);
        var panel = doc.QuerySelector(".banner_detail_form") ?? throw new InvalidOperationException("作品暂不可用");
        var title = panel.QuerySelector(".title")?.ChildNodes.FirstOrDefault()?.TextContent.Trim() ?? id;
        var chapterList = doc.QuerySelectorAll(".view-win-list").SelectMany(
            list => list.QuerySelectorAll("a[href]").Reverse());
        var chapters = chapterList.Select(a => new Chapter(a.GetAttribute("href")!.Trim('/'),
            a.ChildNodes.FirstOrDefault()?.TextContent.Trim() ?? a.TextContent.Trim()))
            .Where(c => ChapterId.IsMatch(c.Id)).DistinctBy(c => c.Id).ToArray();
        var cover = ImageUrl(panel.QuerySelector(".cover img")?.GetAttribute("src") ?? "");
        return new(new Comic(id, title, cover, "", Text(panel, ".subtitle a"), Text(panel, ".tip a"),
            Text(panel, ".content"), chapters.LastOrDefault()?.Title ?? ""), chapters);
    }

    public async Task<(int Count, Func<int, CancellationToken, Task<byte[]>> Read)> Open(Chapter chapter, CancellationToken ct)
    {
        if (!ChapterId.IsMatch(chapter.Id)) throw new InvalidOperationException("无效的章节编号");
        var url = new Uri(Origin, chapter.Id + "/");
        var html = await Http.GetStringAsync(url, ct);
        string Number(string name) => Regex.Match(html, name + @"\s*=\s*(\d+)").Groups[1].Value;
        string Quoted(string name) => Regex.Match(html, name + """\s*=\s*"([^"]*)""").Groups[1].Value;
        if (!int.TryParse(Number("DM5_IMAGE_COUNT"), out var count) || count is < 1 or > 999
            || Quoted("isVip") == "True" || Quoted("DM5_ISNEED") == "True")
            throw new InvalidOperationException("此章节暂不可公开阅读");
        var cid = Number("DM5_CID");
        var mid = Number("DM5_MID");
        var date = Uri.EscapeDataString(Quoted("DM5_VIEWSIGN_DT"));
        var sign = Uri.EscapeDataString(Quoted("DM5_VIEWSIGN"));
        return (count, async (page, token) =>
        {
            var query = $"chapterfun.ashx?cid={cid}&page={page}&key=&language=1&gtk=6&_cid={cid}&_mid={mid}&_dt={date}&_sign={sign}";
            using var result = await Get(new Uri(url, query), url, token);
            var script = Decode(await result.Content.ReadAsStringAsync(token));
            var imageRoot = Regex.Match(script, """["'](https://[^"']+)["']""").Groups[1].Value;
            var imagePath = Regex.Match(script, """\[\s*["']([^"']+)["']""").Groups[1].Value;
            var imageQuery = Regex.Match(script, @"\?cid=\d+&key=\w+").Value;
            var image = ImageUrl(imageRoot + imagePath + imageQuery);
            if (image.Length == 0 || imagePath.Length == 0) throw new InvalidOperationException("页面图片暂不可用");
            using var response = await Get(new Uri(image), url, token);
            return await response.Content.ReadAsByteArrayAsync(token);
        });
    }

    private static string Decode(string source)
    {
        var packed = Regex.Match(source, """\('(.+)',(\d+),\d+,'([^']*)'\.split""");
        if (!packed.Success) return source;
        if (!int.TryParse(packed.Groups[2].Value, out var radix) || radix is < 2 or > 62) return "";
        var words = packed.Groups[3].Value.Split('|');
        const string alphabet = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
        string Token(int number) => (number >= radix ? Token(number / radix) : "") + alphabet[number % radix];
        var map = words.Select((word, index) => (word, key: Token(index)))
            .Where(x => x.word.Length > 0).ToDictionary(x => x.key, x => x.word);
        return Regex.Replace(packed.Groups[1].Value, @"\b\w+\b", match =>
            map.GetValueOrDefault(match.Value, match.Value)).Replace(@"\'", "'");
    }

    private static async Task<HttpResponseMessage> Get(Uri url, Uri referer, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Referrer = referer;
        var response = await Http.SendAsync(request, ct);
        if (response.IsSuccessStatusCode) return response;
        response.Dispose();
        throw new InvalidOperationException("服务器暂不可用，请稍后重试");
    }

    private static string ImageUrl(string source) =>
        Uri.TryCreate(source, UriKind.Absolute, out var url) && url.Scheme == "https"
        && url.Host.EndsWith(".cdndm5.com", StringComparison.OrdinalIgnoreCase) ? url.AbsoluteUri : "";

    private static string Text(IElement parent, string selector) => parent.QuerySelector(selector)?.TextContent.Trim() ?? "";
    private static async Task<IDocument> Document(string path, CancellationToken ct)
        => await new HtmlParser().ParseDocumentAsync(await Http.GetStringAsync(new Uri(Origin, path), ct), ct);
}
