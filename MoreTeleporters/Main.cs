using MelonLoader;
using MelonLoader.Logging;
using Starlight.Expansion;
using Starlight.Enums;
using Starlight.Storage;
using Starlight.Utils;

namespace MoreTeleporters;

[StarlightLoadExpansion]
public sealed class Main : StarlightExpansionV01
{
    internal static readonly MelonLogger.Instance Log = new(BuildInfo.Name, ColorARGB.FromArgb(143, 29, 112));

    protected override StarlightPackageInfo info => new()
    {
        ID           = BuildInfo.ID,
        Name         = BuildInfo.Name,
        Author       = BuildInfo.Author,
        CoAuthors    = BuildInfo.CoAuthors,
        Contributors = BuildInfo.Contributors,
        Description  = BuildInfo.Description,
        SourceCode   = BuildInfo.SourceCode,
        Version      = BuildInfo.Version,
        Nexus        = BuildInfo.Nexus,
        Discord      = BuildInfo.Discord,
        UsePrism     = BuildInfo.UsePrism,

        LoadTime               = ExpansionLoadTime.Startup,
        UnloadTime             = ExpansionUnloadTime.Never,
        MultiplayerRequirement = MultiplayerRequirement.ServerAndClient
    };

    public override void OnInitialize() => LanguageEUtil.AddLanguages(EmbeddedResourceEUtil.LoadString("translations.csv"));

    public override void OnPrismCreateAdditions() => Teleporters.Create();

    public override void OnSceneWasLoaded(int buildIndex, string sceneName)
    {
        if (sceneName == "SystemCore")
            StartupCheck.Initialize();
    }
}