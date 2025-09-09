namespace MedalsMod.Data;

// We're using the default values if running Vanilla.
public class Config
{
    public bool AllowBoosterUsage { get; set; } = false;
    public bool AllowCheckpointUsage { get; set; } = false;
    public bool AllowLateJoining { get; set; } = false;
}