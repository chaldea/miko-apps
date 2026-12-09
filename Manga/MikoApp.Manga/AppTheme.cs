// The Chaldea licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Miko.Common;
using Miko.Ionic;

namespace MikoApp.Manga;

internal static class AppTheme
{
    public static IonicTheme Create() => new()
    {
        Palette = new()
        {
            Primary = Color.FromHex("#8247f5"),
            BackgroundColor = Color.White,
            TextColor = Color.FromHex("#292b30"),
            Medium = Color.FromHex("#797781")
        },
        Button = new()
        {
            SolidBackground = Color.FromHex("#8247f5"),
            SolidColor = Color.White,
            TextColor = Color.FromHex("#8247f5")
        },
        Tab = new()
        {
            BarHeight = 58,
            BarColor = Color.FromHex("#202127"),
            BarColorSelected = Color.FromHex("#8247f5"),
            ButtonFontSize = 11,
            ButtonIconSize = 24
        },
        Segment = new()
        {
            ButtonColor = Color.FromHex("#93969b"),
            ButtonCheckedColor = Color.FromHex("#8247f5"),
            IndicatorColor = Color.FromHex("#8247f5"),
            ButtonFontSize = 13,
            ButtonMinHeight = 40,
            ButtonMinWidth = 54,
            ButtonPaddingX = 12
        },
        Searchbar = new()
        {
            InputHeight = Length.Px(36),
            InputMinHeight = 36,
            InputFontSize = 13,
            InputBackground = Color.FromHex("#f4f4f5"),
            InputBorderRadius = 20,
            InputBoxShadow = []
        },
        Title = new()
        {
            FontSize = 15,
            TextAlign = TextAlign.Center
        },
        Toolbar = new() { MinHeight = 50, Background = Color.FromHex("#8247f5"), Color = Color.White }
    };
}
