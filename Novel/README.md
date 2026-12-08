# Novel

Novel 是使用 Miko.Ionic 与 `Miko.Components.Reader.BookReader`开发的中文轻小说阅读器。共享 Razor 项目由 Android、Desktop、iOS、HarmonyOS 和 Simulator 启动项目复用。

## 运行

```sh
dotnet run --project Novel/MikoApp.Novel.Desktop
dotnet run --project Novel/MikoApp.Novel.Simulator
```

默认打开离线发现页。点击封面可以浏览作品简介和目录，将作品加入书架，或进入阅读器。阅读时左右滑动翻页，点击正文中央可打开目录、进度、外观与排版设置。书架的历史阅读页记录最近读到的章节。

在 **我的 → 系统设置 → 演示模式** 切换数据来源。离线首页收录八部作品，其中七部附有试读。六个发现分区和七类榜单使用内置书目与封面。鲜花榜、点击榜、推荐榜可切换周榜和月榜，新书榜可切换最新和推荐，每份榜单包含九条记录。关闭演示模式后，发现、榜单、搜索、详情、目录和章节使用官网游客接口。官网搜索要求验证时，应用会提示并匹配实时首页书目。可见正文长度和访客访问频率由站点决定。桌面端可通过系统代理或 `HTTPS_PROXY` 访问官网。

书架、章节进度、按日累计的阅读页停留时长、昵称和书评按模式保存在本机。圈子发帖、配图、回复、章评和反馈保存在本机。阅读设置支持浅色、深色与字号调整。在线账户、云书架及服务端社交写入尚未接入。可设置 `NOVEL_DATA_DIR` 覆盖默认的本地用户数据目录。

## 验证

```sh
dotnet run --project Novel/MikoApp.Novel.Verification
```

验证工具使用临时用户目录和原生离屏渲染，通过指针事件操作页面。截图默认生成到 `artifacts/novel/verification/`。Showcase 使用发现页和阅读页的截图。传入 `-- --live` 可抽查实际官网书目、榜单、搜索、目录和章节接口。
