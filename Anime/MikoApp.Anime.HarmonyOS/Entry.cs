using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Miko.HarmonyOS;

namespace MikoApp.Anime.HarmonyOS;

public static class Entry
{
    [UnmanagedCallersOnly(EntryPoint = "openharmony_initialize", CallConvs = [typeof(CallConvCdecl)])]
    public static nint Initialize() => MikoHarmonyApp.Initialize(() => global::MikoApp.Anime.App.CreateContext(builder =>
    {
        builder.UseHarmonyOSVideo();
    }));
}
