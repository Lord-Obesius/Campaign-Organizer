namespace Campaign_Organizer.Models;

public class CampaignState
{
    public string CampaignTitle { get; set; } = "Tyranny of Dragons (Lvl 2–15)";
    public string StartingLevelNote { get; set; } = "Starting at Level 2 (skipping Lvl 1->2 milestone at end of Ch. 1; review later milestones across 2-8).";
    public string NewPlayerReminder { get; set; } = "2 new players, 2 returning, 1 experienced: prompt Action / Bonus Action / Reaction and ask 'What do you want to try?' before calling rolls.";
    public List<ChapterPlan> Chapters { get; set; } = [];
    public List<NpcSecret> NpcsAndFactions { get; set; } = [];
}

public class ChapterPlan
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = "";
    public string LevelTarget { get; set; } = "Level 2";
    public string Summary { get; set; } = "";
    public List<StoryBeat> Beats { get; set; } = [];
}

public class StoryBeat
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = "";
    public string SensoryCue { get; set; } = "";
    public string StealthOrSneakNotes { get; set; } = "";
    public string CombatOrDirectNotes { get; set; } = "";
    public string QuickNumbers { get; set; } = "";
    public bool Completed { get; set; }
}

public class NpcSecret
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string NameOrGroup { get; set; } = "";
    public string PartyCurrentlyKnows { get; set; } = "";
    public string DmTrueIdentity { get; set; } = "";
    public bool RevealedToParty { get; set; }
}
