using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Miko.HarmonyOS;

namespace MikoApp.FBox.HarmonyOS;

public static class Entry
{
    [UnmanagedCallersOnly(EntryPoint = "openharmony_initialize", CallConvs = [typeof(CallConvCdecl)])]
    public static nint Initialize() => MikoHarmonyApp.Initialize(() => global::MikoApp.FBox.App.CreateContext(builder =>
    {
        builder.UseHarmonyOSVideo();
    }));
}
