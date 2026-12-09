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
            BarHeight = 60,
            BarBackground = Color.White,
            BarColor = Color.FromHex("#999aa8"),
            BarColorSelected = Color.FromHex("#8247f5"),
            ButtonFontSize = 12,
            ButtonIconSize = 25
        },
        Segment = new()
        {
            ButtonColor = Color.FromHex("#93969b"),
            ButtonCheckedColor = Color.FromHex("#8247f5"),
            IndicatorColor = Color.FromHex("#8247f5"),
            ButtonFontSize = 16,
            ButtonMinHeight = 46,
            ButtonMinWidth = 54,
            ButtonPaddingX = 12
        },
        Toggle = new()
        {
            TrackWidth = 42,
            TrackHeight = 24,
            TrackBackgroundOn = Color.FromHex("#8247f5"),
            HandleWidth = 20,
            HandleHeight = 20,
            HandleTravel = 18,
            HandleSpacing = 2,
            HandleBackground = Color.White,
            HandleBackgroundChecked = Color.White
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
            FontSize = 18,
            TextAlign = TextAlign.Center
        },
        Toolbar = new() { MinHeight = 56, Background = Color.FromHex("#8247f5"), Color = Color.White }
    };
}
