# Manga

基于 Miko.Ionic 的原生漫画阅读器。支持浏览、筛选和搜索漫画，将作品加入书架，保存阅读进度和已下载章节。阅读页使用 Miko.Components 的 `ComicReader`，支持全屏与控制面板、横向与纵向阅读。

## 运行

```sh
dotnet run --project Manga/MikoApp.Manga.Desktop
dotnet run --project Manga/MikoApp.Manga.Simulator
```

共享项目 `MikoApp.Manga` 包含页面、资源和数据源。桌面、Android、iOS、HarmonyOS 与模拟器各用独立的启动项目。

首次启动使用演示模式。可从「我的 → 设置 → 演示模式」切换到动漫屋公开目录与可公开阅读的章节。演示模式内置书目、用户头像与资料、会员和积分信息，以及收藏、历史和下载数据；每本离线作品均可用三页共享素材试读。两种模式分别保存收藏、历史和下载。签到、资料和阅读设置保存在本机。

应用图标取自需求附带的漫画人 APK。演示书目、封面与试读页取自动漫屋公开站点。VIP、书单和福利展示使用演示内容，公开网页的排行榜分组与原应用存在差异。作品和品牌素材归各自权利人所有。
