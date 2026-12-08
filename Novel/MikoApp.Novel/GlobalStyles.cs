using Miko.Common;
using Miko.Styling;

namespace MikoApp.Novel;

internal static class GlobalStyles
{
    public static StyleSheet Create()
    {
        var sheet = new StyleSheet();
        var ink = Color.FromHex("#202128");
        var muted = Color.FromHex("#87878d");
        var orange = Color.FromHex("#fc672e");
        var pink = Color.FromHex("#ec4568");
        var surface = Color.FromHex("#f3f3f5");
        sheet.Add(new CssObject
        {
            [".novel-app"] = new() { Color = ink, FontSize = Length.Px(15) },
            [".ion-content, .ion-content .background-content, .ion-content .inner-scroll"] = new() { BackgroundColor = surface },
            [".ion-header, .ion-toolbar"] = new() { BoxShadow = new List<BoxShadow>() },
            [".header-spacer"] = new() { Width = Length.Px(56) },
            [".wrap"] = new() { Padding = new Padding(12), MaxWidth = Length.Px(720), MarginLeft = Length.Auto, MarginRight = Length.Auto },
            [".sheet, .shelf-card, .book-row, .menu-card, .counters"] = new() { BackgroundColor = Color.White, BorderRadius = 10, MarginBottom = Length.Px(10) },
            [".sheet"] = new() { Padding = new Padding(15) },
            ["h2"] = new() { FontSize = Length.Px(18), FontWeight = FontWeight.SemiBold, Margin = new Margin(0,0,9) },
            [".muted, .post-meta, .notice"] = new() { Color = muted, FontSize = Length.Px(12), Padding = new Padding(4,0) },
            [".accent, .filter"] = new() { FontSize = Length.Px(13), Color = orange },
            [".category"] = new() { Color = pink, FontSize = Length.Px(12), Padding = new Padding(2,4), BackgroundColor = Color.FromHex("#fff2f4") },
            [".grow, .spacer, .row-copy"] = new() { FlexGrow = 1, FlexBasis = Length.Px(0), MinWidth = Length.Px(0) },
            [".section-head, .discover-bar, .book-row, .shelf-card, .identity, .detail-actions, .search-head, .shelf-controls, .shelf-note, .menu-row, .info-row, .profile-hero, .counters, .chips, .calendar-row"] =
                new() { Display = Display.Flex, AlignItems = AlignItems.Center, Gap = Length.Px(9) },
            [".section-head, .info-row, .shelf-note, .detail-actions"] = new() { JustifyContent = JustifyContent.SpaceBetween },
            [".section-head h2"] = new() { Margin = new Margin(0), FontSize = Length.Px(19) },
            [".home"] = new() { Padding = new Padding(8) },
            [".hero-frame"] = new() { Position = Position.Relative },
            [".hero-next"] = new() { Position = Position.Absolute, Right = Length.Px(8), Bottom = Length.Px(8), BorderRadius = 14, Color = Color.White, BackgroundColor = new Color(30,30,35,120), Padding = new Padding(3,10) },
            [".profile-hero .ion-icon"] = new() { Color = Color.White },
            [".discover-bar"] = new() { Height = Length.Px(60), Padding = new Padding(0,5), Gap = Length.Px(4) },
            [".wordmark"] = new() { Width = Length.Px(112), Height = Length.Px(28) },
            [".channel"] = new() { BorderRadius = 5, Padding = new Padding(3,10), FontSize = Length.Px(12), Color = Color.White, BackgroundColor = pink },
            [".hero"] = new() { Position = Position.Relative, BorderRadius = 9, Overflow = Overflow.Hidden, MarginBottom = Length.Px(9) },
            [".hero-image"] = new() { Width = Length.Percent(100), Height = Length.Px(150) },
            [".hero-title"] = new() { Position = Position.Absolute, Bottom = Length.Px(10), Left = Length.Px(10), Color = Color.White, FontSize = Length.Px(14), BackgroundColor = new Color(40,32,38,165), Padding = new Padding(3,12), BorderRadius = 12 },
            [".discovery-section"] = new() { Padding = new Padding(13,8), BorderRadius = 8 },
            [".section-head"] = new() { Padding = new Padding(4,5,10) },
            [".cover-link, .jacket"] = new() { Position = Position.Relative },
            [".jacket"] = new() { BorderRadius = 5, Overflow = Overflow.Hidden },
            [".rating-ribbon"] = new() { Position = Position.Absolute, Top = Length.Px(0), Left = Length.Px(0), Color = Color.White, BackgroundColor = orange, FontSize = Length.Px(11), Padding = new Padding(1,5) },
            [".tag-row, .info-line"] = new() { Display = Display.Flex, Gap = Length.Px(4), AlignItems = AlignItems.Center },
            [".info-line"] = new() { JustifyContent = JustifyContent.SpaceBetween },
            [".score"] = new() { FontSize = Length.Px(12), Color = Color.FromHex("#2388be") },
            [".shelf-latest"] = new() { Height = Length.Px(17), MarginTop = Length.Px(4), FontSize = Length.Px(12), Color = muted, Overflow = Overflow.Hidden },
            [".tile"] = new() { Padding = new Padding(4,5,10), MinWidth = Length.Px(0) },
            [".cover"] = new() { Width = Length.Percent(100), Height = Length.Px(148), BorderRadius = 4 },
            [".caption"] = new() { FontSize = Length.Px(14), Height = Length.Px(38), Overflow = Overflow.Hidden, MarginTop = Length.Px(5) },
            [".ion-tab-bar"] = new() { Position = Position.Absolute, Width = Length.Percent(90), BoxSizing = BoxSizing.BorderBox, Bottom = Length.SafeAreaInsetBottom + Length.Px(8), Left = Length.Percent(5), BorderTop = new BorderSide(0,BorderStyle.None,Color.Transparent), BoxShadow = new List<BoxShadow> { new(0,3,16,0,new Color(24,27,35,36)) }, BorderRadius = 34, Overflow = Overflow.Hidden, Padding = new Padding(3,6), BackgroundColor = new Color(255,255,255,232), BackdropFilter = new List<BackdropEffect> { new BackdropEffect.Blur(16) } },
            [".tab-selected"] = new() { BackgroundColor = Color.FromHex("#e5eff9"), BorderRadius = 28 },
            [".wrap, .rank-results"] = new() { PaddingBottom = Length.Px(86) },
            [".rank-layout"] = new() { Display = Display.Flex, FlexDirection = FlexDirection.Row, FlexGrow = 1, MinHeight = Length.Px(0) },
            [".rank-rail"] = new() { Width = Length.Px(80), FlexShrink = 0, BackgroundColor = Color.FromHex("#f7f7f8") },
            [".rail-item"] = new() { Height = Length.Px(54), Display = Display.Flex, AlignItems = AlignItems.Center, JustifyContent = JustifyContent.Center, FontSize = Length.Px(13), Color = muted },
            [".rail-active"] = new() { Color = pink, BackgroundColor = Color.White, BorderLeft = new BorderSide(3,BorderStyle.Solid,pink) },
            [".rank-results"] = new() { Padding = new Padding(8,8,86), BackgroundColor = Color.FromHex("#fafafb") },
            [".book-row, .shelf-card"] = new() { Padding = new Padding(10), Gap = Length.Px(10) },
            [".cover-box"] = new() { Position = Position.Relative, FlexShrink = 0 },
            [".small-cover"] = new() { Width = Length.Px(80), Height = Length.Px(116), BorderRadius = 4 },
            [".rank-number"] = new() { Position = Position.Absolute, Top = Length.Px(0), Left = Length.Px(0), Color = Color.White, BackgroundColor = pink, Padding = new Padding(1,5), FontSize = Length.Px(11) },
            [".book-name, .post-title"] = new() { FontSize = Length.Px(16), FontWeight = FontWeight.SemiBold, MarginBottom = Length.Px(5) },
            [".book-name"] = new() { Height = Length.Px(22), Overflow = Overflow.Hidden },
            [".blurb, .excerpt"] = new() { FontSize = Length.Px(13), Color = Color.FromHex("#66666a"), Height = Length.Px(38), Overflow = Overflow.Hidden, MarginBottom = Length.Px(5) },
            [".chips"] = new() { FlexWrap = FlexWrap.Wrap, Padding = new Padding(6,0), Gap = Length.Px(8) },
            [".chip"] = new() { Padding = new Padding(6,12), BorderRadius = 18, FontSize = Length.Px(13), BackgroundColor = Color.White },
            [".sheet .chip"] = new() { BackgroundColor = surface },
            [".chip-active, .sheet .chip-active"] = new() { Color = Color.White, BackgroundColor = pink },
            [".search-head, .shelf-controls, .shelf-note"] = new() { BackgroundColor = Color.White, Padding = new Padding(5,10) },
            [".shelf-note"] = new() { Color = muted, FontSize = Length.Px(12), Padding = new Padding(8,16) },
            [".shelf-cover"] = new() { Width = Length.Px(82), Height = Length.Px(118), BorderRadius = 5 },
            [".poster-art"] = new() { Position = Position.Absolute, Width = Length.Percent(100), Height = Length.Percent(100), Top = Length.Px(0), Left = Length.Px(0) },
            [".poster-wash"] = new() { Position = Position.Absolute, Left = Length.Px(0), Right = Length.Px(0), Top = Length.Px(0), Bottom = Length.Px(0), BackgroundColor = new Color(255,255,255,211), BackdropFilter = new List<BackdropEffect> { new BackdropEffect.Blur(24) } },
            [".book-poster"] = new() { Position = Position.Relative, Overflow = Overflow.Hidden, BackgroundColor = Color.FromHex("#f2eef1"), Display = Display.Flex, FlexDirection = FlexDirection.Column, AlignItems = AlignItems.Center, Padding = new Padding(20,12), MarginBottom = Length.Px(10) },
            [".detail-cover"] = new() { Position = Position.Relative, Width = Length.Px(174), Height = Length.Px(246), BorderRadius = 6 },
            [".poster-caption"] = new() { Position = Position.Relative, TextAlign = TextAlign.Center, Padding = new Padding(20,6,0) },
            [".author-line"] = new() { Display = Display.Flex, AlignItems = AlignItems.Center, JustifyContent = JustifyContent.Center, Gap = Length.Px(5) },
            [".author-name"] = new() { Color = Color.White, BackgroundColor = pink, BorderRadius = 12, FontSize = Length.Px(13), Padding = new Padding(3,10) },
            [".detail-actions .read"] = new() { Color = Color.FromHex("#168ed5") },
            [".poster-caption h2"] = new() { FontSize = Length.Px(24) },
            [".detail-actions, .ion-footer"] = new() { BackgroundColor = Color.White },
            [".detail-actions"] = new() { Padding = new Padding(6,24) },
            [".action-tool"] = new() { Display = Display.Flex, FlexDirection = FlexDirection.Column, AlignItems = AlignItems.Center, FontSize = Length.Px(12), Gap = Length.Px(3) },
            [".action-tool .ion-icon"] = new() { FontSize = Length.Px(21) },
            [".profile"] = new() { Padding = new Padding(0,0,86) },
            [".profile-hero"] = new() { BackgroundColor = orange, Color = Color.White, Padding = new Padding(30,18,40), Gap = Length.Px(14), BorderRadius = 16 },
            [".avatar"] = new() { Width = Length.Px(72), Height = Length.Px(72), BorderRadius = 36 },
            [".mini-avatar"] = new() { Width = Length.Px(38), Height = Length.Px(38), BorderRadius = 19 },
            [".counters, .menu-card"] = new() { Margin = new Margin(0,16,14), Overflow = Overflow.Hidden },
            [".counters"] = new() { MarginTop = Length.Px(-20), Position = Position.Relative, Padding = new Padding(20,5), JustifyContent = JustifyContent.SpaceAround, TextAlign = TextAlign.Center, FontSize = Length.Px(13), Color = muted },
            [".counters h2"] = new() { FontSize = Length.Px(24), Color = ink },
            [".menu-row"] = new() { Padding = new Padding(16,14), BackgroundColor = Color.White, BorderBottom = new BorderSide(1,BorderStyle.Solid,surface), Gap = Length.Px(15) },
            [".menu-row .ion-icon"] = new() { Color = pink, FontSize = Length.Px(21) },
            [".menu-item, .info-row"] = new() { Padding = new Padding(14,5) },
            [".info-row"] = new() { BackgroundColor = surface, MarginTop = Length.Px(6), BorderRadius = 6, FontSize = Length.Px(14), Padding = new Padding(13) },
            [".identity"] = new() { MarginBottom = Length.Px(13) },
            [".post-bold, .post-bold .native-textarea"] = new() { FontWeight = FontWeight.Bold },
            [".post-italic, .post-italic .native-textarea"] = new() { FontStyle = FontStyle.Italic },
            [".post-underlined, .post-underlined .native-textarea"] = new() { TextDecoration = TextDecoration.Underline },
            [".post-large, .post-large .native-textarea"] = new() { FontSize = Length.Px(19) },
            [".add-image"] = new() { Width = Length.Px(96), Height = Length.Px(96), BorderRadius = 8, BackgroundColor = surface, Display = Display.Flex, FlexDirection = FlexDirection.Column, AlignItems = AlignItems.Center, JustifyContent = JustifyContent.Center, Gap = Length.Px(5), Color = muted },
            [".attachment"] = new() { Width = Length.Px(78), Height = Length.Px(78), BorderRadius = 6 },
            [".post-image"] = new() { Width = Length.Percent(100), Height = Length.Px(175), BorderRadius = 8 },
            [".post-meta"] = new() { TextAlign = TextAlign.Right },
            [".compose-fab"] = new() { Position = Position.Absolute, Right = Length.Px(18), Bottom = Length.Px(84), Width = Length.Px(56), Height = Length.Px(56), BorderRadius = 16, Display = Display.Flex, AlignItems = AlignItems.Center, JustifyContent = JustifyContent.Center, Color = Color.White, BackgroundColor = orange, FontSize = Length.Px(24) },
            [".calendar-row"] = new() { Gap = Length.Px(4), MarginBottom = Length.Px(4) },
            [".calendar-cell"] = new() { FlexGrow = 1, Height = Length.Px(22), BorderRadius = 4, BackgroundColor = surface },
            [".day-read"] = new() { BackgroundColor = Color.FromHex("#72bb91") },
            [".day-selected"] = new() { Border = new Border(2,BorderStyle.Solid,ink) }
        });
        return sheet;
    }
}
