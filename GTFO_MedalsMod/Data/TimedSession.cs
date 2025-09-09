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
    public bool IsValid => CheckIsValid();

    private bool CheckIsValid()
    {
        if (!_isRunValid)
            return false;

        if (!IsFinished)
            return true;
        
        var valid = true;
        
        if (!Plugin.Config.AllowCheckpointUsage && CheckpointUsed)
        {
            SetInvalid("Checkpoint was used.");
            valid = false;
        }

        if (!Plugin.Config.AllowBoosterUsage && AnyBoostersActive())
        {
            SetInvalid("Boosters were used.");
            valid = false;
        }

        if (!Plugin.Config.AllowLateJoining && WasLateJoin)
        {
            SetInvalid("Late join.");
            valid = false;
        }
        
        if (LocalStartTime >= LocalEndTime)
        {
            SetInvalid("Local start time is later than end time?!???");
            valid = false;
        }

        if (!WasMasterConsistent)
        {
            SetInvalid("Master was not consistent (Host migration).");
            valid = false;
        }

        return valid;
    }

    private bool AnyBoostersActive()
    {
        var players = SNet.Lobby?.Players;

        if (players == null)
            return false;

        foreach (var player in players)
        {
            if (BoosterImplantManager.HasAnyBoosters(player))
                return true;
        }

        return false;
    }

    private bool _isRunValid = true;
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
        if (Plugin.IsCConsoleLoaded)
        {
            SetInvalid("CConsole loaded.");
        }
#endif
    }

    internal void StartRun(string levelName)
    {
        if (LevelName != levelName)
        {
            SetInvalid($"Started level is not the same as the one passed in the constructor ({LevelName} != {levelName}).");
        }
        
        LocalStartTime = DateTime.UtcNow;

        Plugin.L.LogInfo($"Started a run on {LevelName}.");
    }
    
    public void EndRun(string levelName, bool debugForceSetTime = false)
    {
        LocalEndTime = DateTime.UtcNow;

        _wasMasterOnEnd = SNet.IsMaster;
        
        if (LevelName != levelName)
        {
            SetInvalid($"Started level is not the same as ended one ({LevelName} != {levelName}).");
        }

        if (IsFinished && !debugForceSetTime)
            return;
        
        FinalTime = new Time(LocalStartTime, LocalEndTime);

        if (WasLateJoin)
        {
            FinalTime += LateJoinTime;
        }
        
        Plugin.L.LogInfo($"Finished running {LevelName}: {FinalTime}");
    }
    
    public void OnCheckpointUsed()
    {
        CheckpointUsageCount++;
    }
    
    public void SetInvalid(string reason)
    {
        _isRunValid = false;
        Plugin.L.LogInfo($"{nameof(TimedSession)}: Run was set invalid. (Reason: {reason})");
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
            SetInvalid("Received null time from master.");
            return;
        }
        
        if (SNet.IsMaster)
        {
            Plugin.L.LogError($"Received time from master even though we are the master?? This should not happen. Time: {time}");
            SetInvalid("Received time from master even though we are the master.");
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