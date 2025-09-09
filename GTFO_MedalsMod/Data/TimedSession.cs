using System;
using BoosterImplants;
using Player;
using SNetwork;

namespace MedalsMod.Data;

internal class TimedSession
{
    public string LevelName { get; }
    public int SessionSeed { get; }
    public DateTime LocalStartTime { get; private set; }
    public DateTime LocalEndTime { get; private set; }
    
    public Time FinalTime { get; private set; }

    public bool IsFinished => FinalTime != null;
    public bool IsValid => (Plugin.Config.AllowCheckpointUsage || !CheckpointUsed)
                           && (Plugin.Config.AllowBoosterUsage || NoBoostersActive())
                           && LocalStartTime < LocalEndTime
                           && _isRunValidExtra
                           && WasMasterConsistent;

    private bool NoBoostersActive()
    {
        var players = SNet.Lobby?.Players;

        if (players == null)
            return true;

        foreach (var player in players)
        {
            if (BoosterImplantManager.HasAnyBoosters(player))
                return false;
        }

        return true;
    }

    private bool _isRunValidExtra = true;
    public bool CheckpointUsed => CheckpointUsageCount > 0;
    public int CheckpointUsageCount { get; private set; }
    public bool WasLateJoin => LateJoinTime != null;
    public Time LateJoinTime { get; private set; }

    public bool IsHostTime { get; private set; }
    
    private bool WasMasterConsistent => _wasMasterOnStart == _wasMasterOnEnd;
    private readonly bool _wasMasterOnStart;
    private bool _wasMasterOnEnd;
    
    public TimedSession(string levelName, int sessionSeed)
    {
        if (string.IsNullOrWhiteSpace(levelName))
            throw new ArgumentNullException(nameof(levelName));
        
        LevelName = levelName;
        SessionSeed = sessionSeed;
        
        _wasMasterOnStart = SNet.IsMaster;
        
        if (_wasMasterOnStart)
            IsHostTime = true;

#if !DEBUG
        _isRunValidExtra = !Plugin.IsCConsoleLoaded;
#endif
    }

    internal void StartRun(string levelName)
    {
        if (LevelName != levelName)
        {
            SetInvalid();
        }
        
        LocalStartTime = DateTime.UtcNow;

        Plugin.LogDebug($"Started a run on {LevelName}.");
    }
    
    public void EndRun(string levelName, bool debugForceSetTime = false)
    {
        LocalEndTime = DateTime.UtcNow;

        _wasMasterOnEnd = SNet.IsMaster;
        
        if (LevelName != levelName)
        {
            SetInvalid();
        }

        if (IsFinished && !debugForceSetTime)
            return;
        
        FinalTime = new Time(LocalStartTime, LocalEndTime);

        if (WasLateJoin)
        {
            FinalTime += LateJoinTime;
        }
        
        Plugin.LogDebug($"Finished running {LevelName}: {FinalTime}");
    }
    
    public void OnCheckpointUsed()
    {
        CheckpointUsageCount++;
    }
    
    public void SetInvalid()
    {
        _isRunValidExtra = false;
        Plugin.LogDebug($"{nameof(TimedSession)} Run set invalid.");
    }

    public void OnLateJoin(Time alreadyPassed)
    {
        LateJoinTime = alreadyPassed;
    }

    internal void ReceiveFromMasterAndEndRun(Time time)
    {
        if (time == null)
        {
            Plugin.L.LogError($"Received null time from master?? This should not happen.");
            SetInvalid();
            return;
        }
        
        if (SNet.IsMaster)
        {
            Plugin.L.LogError($"Received time from master even though we are the master?? This should not happen. Time: {time}");
            SetInvalid();
            return;
        }

        IsHostTime = true;

        if (!IsFinished)
        {
            EndRun(LevelName);
        }
        
        FinalTime = time;
    }
    
    public override string ToString()
    {
        if (!IsFinished || FinalTime == null)
            return $"{(DateTime.UtcNow - LocalStartTime).ToString("mm:ss")} (In Progress)";
        
        return FinalTime.ToString();
    }

    public static implicit operator Time(TimedSession timedSession)
    {
        return timedSession?.FinalTime;
    }
}