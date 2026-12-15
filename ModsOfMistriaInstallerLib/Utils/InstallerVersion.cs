using System.Reflection;

namespace Garethp.ModsOfMistriaInstallerLib.Utils;

// The running installer's release, read from the entry assembly's file version
// the same way the manifests' minimum-version check reads it. A host without
// one, such as a test runner, gets null rather than a made-up number.
public static class InstallerVersion
{
    public static string? Current()
    {
        var version = Assembly.GetEntryAssembly()
            ?.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version;
        return string.IsNullOrWhiteSpace(version) ? null : version;
    }

    // What users see (--version, banner, the in-game stamp): the informational
    // version, e.g. "0.18.0-mt.1" for this modified build. Version comparisons
    // (a mod's minInstallerVersion) keep using Current(), which stays numeric.
    public static string? Display()
    {
        var info = Assembly.GetEntryAssembly()
            ?.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        info = info?.Split('+')[0];
        return string.IsNullOrWhiteSpace(info) ? Current() : info;
    }
}
