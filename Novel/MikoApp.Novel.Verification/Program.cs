using Miko.Platform;
using MikoApp.Novel;
using MikoApp.Novel.Verification;

var output = args.FirstOrDefault(a => !a.StartsWith("--")) ?? "artifacts/novel/verification";
var profile = Directory.CreateTempSubdirectory("miko-novel-");
Environment.SetEnvironmentVariable("NOVEL_DATA_DIR", profile.FullName);
try
{
    using var app = new AppHarness(output, HostPlatform.Android);
    if (args.Contains("--live"))
    {
        var library = app.Service<Library>();
        library.SetDemo(false);
        using var timeout = new CancellationTokenSource(TimeSpan.FromMinutes(2));
        var ct = timeout.Token;
        var titles = await library.Browse("/", ct);
        var ranked = await library.Browse("/top/monthvisit/1.html", ct);
        var book = await library.Detail(titles[0].Id, ct);
        var search = await library.Search(book.Title, ct);
        AppHarness.Require(search.Books.Any(b => b.Id == book.Id), "Online search did not find the selected book");
        var source = library.Open(book);
        var doc = await source.GetDocumentAsync(ct);
        var text = await source.ReadAsync(doc.Entries.First(e => !e.Title.Contains("插图")), ct);
        AppHarness.Require(ranked.Length > 0 && text.SizeInBytes > 0, "Expected online book content");
        Console.WriteLine($"Online: {titles.Length} titles, {ranked.Length} ranking entries, {book.Title}, {doc.Entries.Count} chapters, {text.SizeInBytes} bytes of chapter content.");
        return;
    }
    app.Navigate("/");
    app.Capture("01-discover");
    var sections = app.Find("discovery-section");
    AppHarness.Require(sections.Count == 6, "Missing discovery shelves");
    for (int i = 1; i < sections.Count; i++) {
        app.ScrollTo(sections[i]);
        app.Capture($"discover-section-{i + 1}");
    }
    app.ScrollTo(app.Find("discover-bar").Single());
    app.ClickClass("hero-next");
    app.ClickClass("hero");
    app.ClickClass("bookmark");
    app.Capture("02-detail");
    app.ClickClass("read");
    app.Capture("03-reader");
    AppHarness.Require(app.Find("miko-reader-viewport").Count > 0, "Missing reader");
    app.ClickClass("miko-reader-viewport");
    app.Pump(45);
    app.ClickClass("miko-reader-settings");
    app.Capture("reader-settings");
    app.ClickClass("miko-reader-panel-close");
    app.ClickClass("miko-reader-contents");
    app.Capture("reader-contents");
    app.Click(app.Find("miko-reader-entry")[1]);
    AppHarness.Require(app.Service<Library>().User.History.Single().Index == 1, "Chapter selection was not saved");
    app.Navigate("/shelf");
    app.Capture("04-shelf");
    AppHarness.Require(app.Text.Contains("机物语"), "Bookmark missing");
    app.ClickText("ion-segment-button", "历史阅读");
    app.Capture("shelf-history");
    app.Navigate("/search");
    app.Capture("search-hot");
    app.Enter("ion-searchbar", "机物语");
    app.ClickClass("search-submit");
    AppHarness.Require(app.Find("book-row").Count == 1, "Search failed");
    app.Capture("05-search");
    app.Navigate("/book/2835");
    app.Capture("detail-fanbook");
    app.ClickClass("show-catalog");
    AppHarness.Require(app.Text.Contains("目录") && app.Find("detail-cover").Count == 0, "Contents did not open");
    app.ClickClass("show-catalog");
    AppHarness.Require(app.Find("detail-cover").Count == 1, "Book poster did not return");
    app.Navigate("/ranking");
    foreach (var group in new[]{"鲜花榜","点击榜","推荐榜","收藏榜","新书榜","最近更新","完本榜"}) {
        app.ClickText("rail-item",group);
        AppHarness.Require(app.Text.Contains(group) && app.Find("book-row").Count == 9, "Missing rank entries");
        app.Capture("rank-" + group);
    }
    app.ClickText("rail-item","鲜花榜");
    app.ClickText("chip","月");
    var month = app.Find("book-row").Select(AppHarness.AllText).ToArray();
    app.ClickText("chip","周");
    AppHarness.Require(!month.SequenceEqual(app.Find("book-row").Select(AppHarness.AllText)), "Ranking period did not change the data");
    app.Navigate("/circle");
    app.ClickClass("compose-fab");
    app.Capture("compose");
    app.Enter("ion-input","一起来聊聊轻小说");
    app.Enter("ion-textarea","刚刚读完这本轻小说，想和大家聊聊故事的结尾。");
    app.ClickText("chip","生活杂谈");
    app.ClickClass("publish");
    AppHarness.Require(app.Route.StartsWith("/post/"), "Post was not published");
    app.Enter("ion-input","我也读完了。");
    app.ClickText("ion-button","发送");
    AppHarness.Require(app.Service<Library>().User.Replies.Count == 1, "Reply was not saved");
    app.Navigate("/post/reading");
    app.Capture("post-detail");
    foreach (var route in new[]{"ranking", "circle", "profile", "account", "reviews", "stats", "messages", "activity/posts", "activity/chapters", "activity/interactions", "feedback","settings"})
    {
        app.Navigate("/" + route);
        app.Capture(route.Replace('/','-'));
        if (route == "account")
        {
            app.ClickText("ion-button","编辑资料");
            app.Capture("account-edit");
        }
    }
    app.ClickClass("demo-toggle");
    AppHarness.Require(!app.Service<Library>().Demo, "Mode switch failed");
    app.ClickClass("demo-toggle");
    AppHarness.Require(app.Service<Library>().Demo && app.Service<Library>().User.History.Count == 1, "Offline progress missing");
}
finally { profile.Delete(true); }
