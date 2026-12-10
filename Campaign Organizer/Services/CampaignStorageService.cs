using System.Text.Json;
using Campaign_Organizer.Models;

namespace Campaign_Organizer.Services;

public class CampaignStorageService
{
    private readonly string _filePath;
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public CampaignStorageService(IWebHostEnvironment env)
    {
        var dataDir = Path.Combine(env.ContentRootPath, "Data");
        Directory.CreateDirectory(dataDir);
        _filePath = Path.Combine(dataDir, "tyranny-of-dragons.json");
    }

    public async Task<CampaignState> LoadAsync()
    {
        if (!File.Exists(_filePath))
        {
            var initial = CreateDefaultGreenestCampaign();
            await SaveAsync(initial);
            return initial;
        }

        await using var stream = File.OpenRead(_filePath);
        var loaded = await JsonSerializer.DeserializeAsync<CampaignState>(stream, JsonOptions);
        return loaded ?? CreateDefaultGreenestCampaign();
    }

    public async Task SaveAsync(CampaignState state)
    {
        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, state, JsonOptions);
    }

    private static CampaignState CreateDefaultGreenestCampaign() => new()
    {
        Chapters =
        [
            new ChapterPlan
            {
                Title = "Chapter 1: Greenest in Flames",
                LevelTarget = "Level 2 -> Level 2/3 (trim one 1-8 level-up)",
                Summary = "Party crests the hill outside Greenest to find the town burning under a dragon attack and robed raiders.",
                Beats =
                [
                    new StoryBeat
                    {
                        Title = "Bridge: Cresting the Hill into Greenest",
                        SensoryCue = "Smoke plumes, distant screams, crackling blue lightning, figures in dark purple cloaks moving through the streets.",
                        StealthOrSneakNotes = "Use cover along tree lines and alleys; reward group Stealth checks with advance warning of patrols.",
                        CombatOrDirectNotes = "Keep early skirmishes manageable for Level 2s; let them rescue stragglers or clear a small blocking group.",
                        QuickNumbers = "Group Stealth DC 12-13; Perception DC 12 to spot dragon-claw motifs before knowing who they are."
                    },
                    new StoryBeat
                    {
                        Title = "Mini-Quest: Reaching the Keep in Town Center",
                        SensoryCue = " raiders herding townsfolk toward the keep while monstrous creatures harry the perimeter.",
                        StealthOrSneakNotes = "Slip between houses, distract guards, or guide civilians quietly along side streets.",
                        CombatOrDirectNotes = "Watch action economy with 5 players; stagger reinforcements rather than dumping everyone at once.",
                        QuickNumbers = "Track HP/AC on scratchpad or side card; check Passive Perception before ambushes."
                    }
                ]
            }
        ],
        NpcsAndFactions =
        [
            new NpcSecret
            {
                NameOrGroup = "Purple-Cloaked Raiders",
                PartyCurrentlyKnows = "Coordinated attackers wearing purple robes and dragon-claw emblems; motives unknown.",
                DmTrueIdentity = "Cult of the Dragon operatives working alongside dragon allies.",
                RevealedToParty = false
            }
        ]
    };
}
