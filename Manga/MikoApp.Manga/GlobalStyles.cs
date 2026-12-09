using Miko.Common;
using Miko.Styling;

namespace MikoApp.Manga;

internal static class GlobalStyles
{
    public static StyleSheet Create()
    {
        var sheet = new StyleSheet();
        var purple = Color.FromHex("#8247f5");
        var muted = Color.FromHex("#786f83");
        var ink = Color.FromHex("#231c2a");
        var surface = Color.FromHex("#f5f5f5");
        sheet.Add(new CssObject
        {
            [".manga-app"] = new() { Color = ink, FontSize = Length.Px(15) },
            [".ion-content, .ion-content .background-content, .ion-content .inner-scroll"] = new() { BackgroundColor = Color.White },
            [".ion-content .inner-scroll"] = new() { OverscrollEffect = OverscrollEffect.Stretch },
            [".ion-header .ion-toolbar, .ion-header .ion-toolbar .toolbar-background"] = new() { BackgroundColor = purple, Color = Color.White },
            [".ion-header .ion-toolbar .ion-title, .ion-header .ion-toolbar .ion-button, .ion-header .ion-toolbar .ion-icon, .ion-header .ion-back-button"] = new() { Color = Color.White },
            [".ion-header .home-toolbar, .ion-header .home-toolbar .toolbar-background"] = new() { BackgroundColor = Color.FromHex("#26232c") },
            [".header-spacer"] = new() { Width = Length.Px(52) },
            [".wrap"] = new() { Width = Length.Percent(100), MaxWidth = Length.Px(720), MarginLeft = Length.Auto, MarginRight = Length.Auto, Padding = new Padding(12), BoxSizing = BoxSizing.BorderBox },
            [".home"] = new() { Padding = new Padding(0,0,12) },
            [".section, .panel"] = new() { BackgroundColor = Color.White, Padding = new Padding(16, 0), MarginBottom = Length.Px(8) },
            ["h2"] = new() { FontSize = Length.Px(18), FontWeight = FontWeight.SemiBold, Margin = new Margin(0, 0, 9) },
            [".muted, .notice"] = new() { Color = muted, FontSize = Length.Px(12), Padding = new Padding(4, 0) },
            [".notice"] = new() { Padding = new Padding(12), TextAlign = TextAlign.Center },
            [".grow, .comic-tile"] = new() { FlexGrow = 1, FlexBasis = Length.Px(0), MinWidth = Length.Px(0) },
            [".quick, .quick-link, .tile-row, .comic-row, .section-head, .detail-hero, .actions, .search-head, .filters"] =
                new() { Display = Display.Flex, FlexDirection = FlexDirection.Row, AlignItems = AlignItems.Center, Gap = Length.Px(9) },
            [".quick"] = new() { Padding = new Padding(0, 10), Gap = Length.Px(14) },
            [".quick-link"] = new() { Gap = Length.Px(4), FontSize = Length.Px(13), Color = Color.White },
            [".hero-shell"] = new() { Position = Position.Relative, Padding = new Padding(18, 16, 0), BackgroundColor = Color.FromHex("#292432") },
            [".hero-haze, .detail-haze"] = new() { Position = Position.Absolute, Top = Length.Px(0), Left = Length.Px(0), Right = Length.Px(0), Bottom = Length.Px(0), Overflow = Overflow.Hidden, Opacity = .72f },
            [".hero-backdrop"] = new() { Width = Length.Percent(100), Height = Length.Percent(100) },
            [".hero-frost, .detail-frost"] = new() { Position = Position.Absolute, Top = Length.Px(0), Left = Length.Px(0), Right = Length.Px(0), Bottom = Length.Px(0), BackgroundColor = new Color(28, 23, 38, 80), BackdropFilter = new List<BackdropEffect> { new BackdropEffect.Blur(22) } },
            [".hero"] = new() { Position = Position.Relative, Width = Length.Percent(100), AspectRatio = new AspectRatio(1.66f, 1), BackgroundColor = Color.Transparent, BorderRadius = 6, Overflow = Overflow.Hidden },
            [".hero-art"] = new() { Width = Length.Percent(100), Height = Length.Percent(100) },
            [".hero-label"] = new() { Position = Position.Absolute, Bottom = Length.Px(10), Left = Length.Px(10), BackgroundColor = new Color(24, 18, 29, 165), Color = Color.White, Padding = new Padding(4, 8), BorderRadius = 5, FontSize = Length.Px(13) },
            [".hero-pagination"] = new() { Display = Display.Flex, FlexDirection = FlexDirection.Row, JustifyContent = JustifyContent.Center, Padding = new Padding(2, 0) },
            [".hero-selector"] = new() { Padding = new Padding(8, 5) },
            [".hero-dot"] = new() { Width = Length.Px(7), Height = Length.Px(4), BackgroundColor = new Color(255,255,255,105), BorderRadius = 3 },
            [".hero-dot.current"] = new() { Width = Length.Px(14), BackgroundColor = Color.White },
            [".home .section"] = new() { Padding = new Padding(15, 16, 10) },
            [".section h2, .panel h2"] = new() { BorderLeft = new BorderSide(4, BorderStyle.Solid, purple), PaddingLeft = Length.Px(9), FontSize = Length.Px(17), FontWeight = FontWeight.Medium },
            [".feature-banner"] = new() { MarginBottom = Length.Px(10) },
            [".feature-art"] = new() { Width = Length.Percent(100), AspectRatio = new AspectRatio(2.08f, 1), BorderRadius = 8, Overflow = Overflow.Hidden, BackgroundColor = surface },
            [".more .button-native"] = new() { BackgroundColor = surface, Color = ink, BorderRadius = 24 },
            [".tile-row"] = new() { AlignItems = AlignItems.FlexStart, Gap = Length.Px(8), MarginBottom = Length.Px(10) },
            [".comic-cover"] = new() { Width = Length.Percent(100), AspectRatio = new AspectRatio(3, 4), BorderRadius = 8, Overflow = Overflow.Hidden, BackgroundColor = surface },
            [".landscape-cover"] = new() { AspectRatio = new AspectRatio(1.35f, 1) },
            [".tile-title, .tile-subtitle"] = new() { WhiteSpace = WhiteSpace.Nowrap, TextOverflow = TextOverflow.Ellipsis, Overflow = Overflow.Hidden },
            [".tile-title"] = new() { FontSize = Length.Px(14), FontWeight = FontWeight.Medium, MarginTop = Length.Px(5), Height = Length.Px(19), Overflow = Overflow.Hidden },
            [".tile-subtitle"] = new() { Height = Length.Px(19), Padding = new Padding(2,0), Color = Color.FromHex("#89898e"), Overflow = Overflow.Hidden },
            [".filters"] = new() { FlexWrap = FlexWrap.Wrap, Gap = Length.Px(5), Padding = new Padding(0, 7), BackgroundColor = Color.White, BorderBottom = new BorderSide(1, BorderStyle.Solid, surface) },
            [".filter"] = new() { Padding = new Padding(11, 8, 8), Color = ink, FontSize = Length.Px(13), BorderBottom = new BorderSide(2, BorderStyle.Solid, Color.Transparent) },
            [".selected"] = new() { Color = purple, BorderBottom = new BorderSide(2, BorderStyle.Solid, purple), FontWeight = FontWeight.Medium },
            [".comic-row"] = new() { BackgroundColor = Color.White, Padding = new Padding(8, 3), BorderBottom = new BorderSide(1, BorderStyle.Solid, surface) },
            [".row-cover"] = new() { Width = Length.Px(56), Height = Length.Px(75), BorderRadius = 4, Overflow = Overflow.Hidden },
            [".rank-number"] = new() { FontSize = Length.Px(23), FontWeight = FontWeight.SemiBold, Color = Color.FromHex("#af98cb"), Padding = new Padding(4, 8) },
            [".detail-hero, .profile-banner, .vip-banner, .rewards-hero"] = new() { BackgroundColor = purple, Color = Color.White, BorderRadius = 10, Padding = new Padding(16), MarginBottom = Length.Px(10) },
            [".detail-wrap"] = new() { PaddingTop = Length.Px(0) },
            [".detail-hero"] = new() { Position = Position.Relative, BackgroundColor = Color.FromHex("#49404f"), Gap = Length.Px(16), BorderRadius = 0, Padding = new Padding(26, 16, 13), MarginBottom = Length.Px(0), Overflow = Overflow.Hidden },
            [".detail-cover, .detail-copy"] = new() { Position = Position.Relative },
            [".read-action"] = new() { FlexGrow = 1 },
            [".read-action .button-native"] = new() { BackgroundColor = Color.FromHex("#ff292e"), BorderRadius = 24 },
            [".chapter-grid"] = new() { Display = Display.Flex, FlexDirection = FlexDirection.Row, FlexWrap = FlexWrap.Wrap, Gap = Length.Px(5) },
            [".chapter-button"] = new() { Width = Length.Percent(23), Margin = new Margin(0) },
            [".chapter-button .button-native"] = new() { BackgroundColor = surface, Color = ink, BorderRadius = 3 },
            [".search-head"] = new() { BackgroundColor = purple, Padding = new Padding(2, 8), PaddingTop = Length.SafeAreaInsetTop + Length.Px(2), Gap = Length.Px(0) },
            [".search-head .ion-button .button-native, .shelf-bar .ion-button .button-native, .profile-edit .button-native, .profile-edit .ion-icon"] = new() { Color = Color.White },
            [".search-head .searchbar-input"] = new() { BackgroundColor = Color.White, BorderRadius = 9 },
            [".search-terms"] = new() { Display = Display.Flex, FlexDirection = FlexDirection.Row, FlexWrap = FlexWrap.Wrap, Gap = Length.Px(5) },
            [".search-term"] = new() { BackgroundColor = surface, Padding = new Padding(8, 10), BorderRadius = 7, FontSize = Length.Px(13) },
            [".shelf-bar"] = new() { Display = Display.Flex, FlexDirection = FlexDirection.Row, AlignItems = AlignItems.Center, JustifyContent = JustifyContent.SpaceBetween, BackgroundColor = purple, Padding = new Padding(0, 10), PaddingTop = Length.SafeAreaInsetTop },
            [".shelf-bar .ion-segment"] = new() { Width = Length.Percent(63) },
            [".shelf-bar .ion-segment-button, .shelf-bar .ion-button"] = new() { Color = Color.White },
            [".shelf-bar .segment-button-indicator-background"] = new() { BackgroundColor = Color.White },
            [".empty-art"] = new() { Width = Length.Px(88), Height = Length.Px(88) },
            [".edit-row"] = new() { Display = Display.Flex, FlexDirection = FlexDirection.Row, AlignItems = AlignItems.Center, Gap = Length.Px(8), BorderBottom = new BorderSide(1, BorderStyle.Solid, surface), Padding = new Padding(8, 0) },
            [".detail-cover"] = new() { Width = Length.Px(102), Height = Length.Px(142), BorderRadius = 5, Overflow = Overflow.Hidden, BackgroundColor = surface },
            [".detail-tag"] = new() { Color = Color.FromHex("#dbc5ff"), Padding = new Padding(6, 0) },
            [".summary"] = new() { Color = Color.FromHex("#564e5c"), FontSize = Length.Px(14) },
            [".actions"] = new() { JustifyContent = JustifyContent.Center, MarginBottom = Length.Px(8), FlexWrap = FlexWrap.Wrap },
            [".section-head"] = new() { JustifyContent = JustifyContent.SpaceBetween },
            [".empty"] = new() { AlignItems = AlignItems.Center, Gap = Length.Px(12), Padding = new Padding(100, 0, 0), Color = muted },
            [".empty .ion-icon"] = new() { Width = Length.Px(42), Height = Length.Px(42), Color = purple },
            [".profile-banner"] = new() { Position = Position.Relative, BackgroundColor = Color.FromHex("#251d37"), AlignItems = AlignItems.Center, Padding = new Padding(58, 10, 35), PaddingTop = Length.SafeAreaInsetTop + Length.Px(55), Gap = Length.Px(7), BorderRadius = 0, Overflow = Overflow.Hidden },
            [".profile-banner .profile-identity"] = new() { Position = Position.Relative, Width = Length.Percent(100), AlignItems = AlignItems.Center, Gap = Length.Px(7) },
            [".profile-banner h2, .profile-mode"] = new() { TextAlign = TextAlign.Center },
            [".profile-banner .avatar, .profile-banner h2, .profile-banner .profile-mode"] = new() { Position = Position.Relative },
            [".profile-edit"] = new() { Position = Position.Absolute, Top = Length.SafeAreaInsetTop + Length.Px(4), Right = Length.Px(8), Color = Color.White },
            [".profile-content"] = new() { BackgroundColor = surface, PaddingTop = Length.Px(6) },
            [".profile-content .actions, .profile-content .ion-list"] = new() { BackgroundColor = Color.White, BorderRadius = 6 },
            [".reward-story"] = new() { Position = Position.Relative, MarginBottom = Length.Px(12), BorderRadius = 8, Overflow = Overflow.Hidden },
            [".reward-caption"] = new() { Position = Position.Absolute, Bottom = Length.Px(0), Left = Length.Px(0), Right = Length.Px(0), Color = Color.White, BackgroundColor = new Color(25,21,23,180), Padding = new Padding(9, 10) },
            [".avatar"] = new() { Width = Length.Px(58), Height = Length.Px(58), BorderRadius = 29 },
            [".vip-banner"] = new() { BackgroundColor = Color.FromHex("#6b37d3"), Padding = new Padding(25) },
            [".rewards-hero"] = new() { BackgroundColor = Color.FromHex("#ffcc4c"), Color = Color.FromHex("#51331e"), Padding = new Padding(21) },
            [".points"] = new() { FontSize = Length.Px(35), FontWeight = FontWeight.Bold }
        });
        return sheet;
    }
}
