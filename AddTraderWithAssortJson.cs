using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Helpers.Server;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Routers;
using SPTarkov.Server.Core.Utils;
using System.Reflection;
using Path = System.IO.Path;
using Range = SemanticVersioning.Range;
using Version = SemanticVersioning.Version;

namespace AES_Trader;

// SPT 4.1: AbstractModMetadata became the IModMetadata interface.
public sealed class ModMetadata : IModMetadata
{
    public string ModGuid { get; init; } = "com.dono.aes";
    public string Name { get; init; } = "AES";
    public string Author { get; init; } = "Flowless";
    public List<string>? Contributors { get; init; } = ["Colobos9mm"];
    public Version Version { get; init; } = new("0.7.9");
    public Range SptVersion { get; init; } = new("~4.1.0");
    public List<string>? Incompatibilities { get; init; } = ["ReadJsonConfigExample"];
    public Dictionary<string, Range>? ModDependencies { get; init; } = new()
    {
        { "com.wtt.commonlib", new Range(">=3.0.0") }
    };
    public string? Url { get; init; } = "https://github.com/Dono1402/AES";
    public bool HasPrepatcher { get; init; } = false;
    public string License { get; init; } = "MIT";
}

/// <summary>
/// Registers the Anastasia, Evelyn and Svetlana traders, their assorts and their WTT-CommonLib quests.
/// Runs during Preload, right after WTT-CommonLib (which loads at OnLoadOrder.Preload).
/// </summary>
[Injectable(InjectionType.Singleton, TypePriority = OnLoadOrder.Preload + 10)]
public class AddTraderWithAssortJson(
    ISptLogger<AddTraderWithAssortJson> logger,
    ModHelper modHelper,
    ImageRouter imageRouter,
    TraderConfig traderConfig,
    RagfairConfig ragfairConfig,
    TimeUtil timeUtil,
    WTTServerCommonLib.WTTServerCommonLib wttCommon,
    AddCustomTraderHelper addCustomTraderHelper
)
    : IOnLoad
{
    private static readonly (string Base, string Assort, string Image, string FirstName, string Description)[] Traders =
    [
        ("db/anastasiaBase.json", "db/anastasiaAssort.json", "db/Anastasia.jpg", "Anastasia",
            "A Russian girl that provides the best weapons accessories in Tarkov. She don't care if you're BEAR or USEC."),
        ("db/evelynBase.json", "db/evelynAssort.json", "db/Evelyn.jpg", "Evelyn",
            "A trained American soldier who leads a small USEC group and seeks to join the High Command at the Military Base."),
        ("db/svetlanaBase.json", "db/svetlanaAssort.json", "db/Svetlana.jpg", "Svetlana",
            "A trained Bear that supervises the entrances and exits of one of the hundreds of Bear centers in Tarkov.")
    ];

    public async Task OnLoadAsync(CancellationToken cancellationToken)
    {
        try
        {
            var assembly = Assembly.GetExecutingAssembly();
            var pathToMod = modHelper.GetAbsolutePathToModFolder(assembly);

            foreach (var t in Traders)
            {
                var traderBase = modHelper.GetJsonDataFromFile<TraderBase>(pathToMod, t.Base);

                // Trader icon + stock refresh time (1-2 hours)
                imageRouter.AddRoute(traderBase.Avatar!.Replace(".jpg", ""), Path.Combine(pathToMod, t.Image));
                addCustomTraderHelper.SetTraderUpdateTime(traderConfig, traderBase, timeUtil.GetHoursAsSeconds(1), timeUtil.GetHoursAsSeconds(2));

                // Let the flea market see the trader's offers
                ragfairConfig.Traders.TryAdd(traderBase.Id, true);

                addCustomTraderHelper.AddTraderWithEmptyAssortToDb(traderBase);
                addCustomTraderHelper.AddTraderToLocales(traderBase, t.FirstName, t.Description);

                var assort = modHelper.GetJsonDataFromFile<TraderAssort>(pathToMod, t.Assort);
                addCustomTraderHelper.OverwriteTraderAssort(traderBase.Id, assort);
            }

            // Quests, quest assorts, quest locales and images from db/CustomQuests/<traderId>/
            await wttCommon.CustomQuestService.CreateCustomQuests(assembly);

            logger.Info("[AES] Loaded Anastasia, Evelyn and Svetlana with their quests.");
        }
        catch (Exception ex)
        {
            logger.Error($"[AES] Failed to load: {ex}");
        }
    }
}
