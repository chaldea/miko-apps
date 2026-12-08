namespace MikoApp.Novel;

internal static class Community
{
    public static string Format(bool bold, bool italic, bool underline, bool large) =>
        "post-body" + (bold ? " post-bold" : "") + (italic ? " post-italic" : "") + (underline ? " post-underlined" : "") + (large ? " post-large" : "");
    public static readonly string[] Sections = ["NACG交流", "小说孵化基地", "分享＆求书", "生活杂谈"];
    public static readonly Post[] Samples = [
        new("我……好像找到工作了？","说起来也到了这个时候了，当年的朋友们差不多也到了马上大学毕业的时间。最近又翻开了学生时代最喜欢的那本书。","生活杂谈",new DateTime(2026,10,28,9,33,0)){Id="work", Author="蔚蓝小珂"},
        new("最近收藏的，看完了想收点书","最近读完了几本校园恋爱小说，想再找找同类型的作品。大家的书架上有哪些值得推荐？","分享＆求书",new DateTime(2026,10,27,21,50,0)){Id="reading",Author="思墨鸽鸽",Image="res://Assets/circle-reading.jpg"},
        new("一起聊聊本季的轻改动画","哪些改编还原了你最喜欢的片段？","NACG交流",new DateTime(2026,10,26,10,0,0)){Id="anime",Author="星空极冰"},
        new("短篇的第一章","想听听大家对于故事开场的建议。","小说孵化基地",new DateTime(2026,10,25,10,0,0)){Id="story",Author="星空极冰"}
    ];
    public static IEnumerable<Post> Feed(Library library) => library.Demo ? library.User.Posts.Concat(Samples) : [];
}
