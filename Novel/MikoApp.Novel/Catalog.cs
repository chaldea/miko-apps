namespace MikoApp.Novel;

internal sealed record RankingGroup(string Name, string Path, string? AlternatePath = null)
{
    public static RankingGroup[] All { get; } = [
        new("鲜花榜", "/top/monthflower/1.html", "/top/weekflower/1.html"),
        new("点击榜", "/top/monthvisit/1.html", "/top/weekvisit/1.html"),
        new("推荐榜", "/top/monthvote/1.html", "/top/weekvote/1.html"),
        new("收藏榜", "/top/goodnum/1.html"),
        new("新书榜", "/top/newhot/1.html", "/top/postdate/1.html"),
        new("最近更新", "/top/lastupdate/1.html"),
        new("完本榜", "/topfull/postdate/1.html")
    ];
}
