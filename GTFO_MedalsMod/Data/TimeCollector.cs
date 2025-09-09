namespace MedalsMod.Data;

internal static class TimeCollector
{
    internal static TimedSession LastCompletedSession { get; private set; }
    private static TimedSession _currentSession;

    private static Time _previousBestTime;
    private static Medal _previousBestMedal;
    
    internal static string CurrentLevel => _currentSession?.LevelName;

    public static void Drop(string levelName, int sessionSeed)
    {
        _currentSession = new(levelName, sessionSeed);
    }
    
    public static void Start(string levelName)
    {
        _currentSession.StartRun(levelName);
        SavedMedals.TryGetHighestMedal(levelName, out _previousBestMedal, out _previousBestTime);
    }

    public static TimedSession FinishRun(string levelName, bool debugForceSetTime = false)
    {
        _currentSession.EndRun(levelName, debugForceSetTime);
        LastCompletedSession = _currentSession;
        
        return LastCompletedSession;
    }

    public static void SetInvalid(string reason)
    {
        _currentSession?.SetInvalid(reason);
    }

    public static void OnCheckpointReloaded()
    {
        _currentSession?.OnCheckpointUsed();
    }

    public static Time GetLastTime()
    {
        return LastCompletedSession?.FinalTime;
    }

    // If we get the time sent from the master the run has ended and we save.
    public static void ReceivedTimeFromMaster(Time time)
    {
        if (_currentSession == null)
            return;
        
        FinishRun(_currentSession.LevelName);
        _currentSession.ReceiveFromMasterAndEndRun(time);
        
        Plugin.L.LogMessage($"Received time from host ({time})");
        SavedMedals.AddRun(_currentSession);
        SavedMedals.Save();
    }
    
    // Gets called after ~6 seconds on the results screen
    // In case we did not get the time from the host, we save it here
    // TODO: Mark local times in saved data maybe?
    public static void TrySaveLocalTime()
    {
        if (LastCompletedSession == null)
            return;
        
        // We already saved the host time.
        if (LastCompletedSession.IsHostTime)
            return;
        
        Plugin.L.LogMessage($"Did not receive time from host in time, using local time instead. ({LastCompletedSession.FinalTime})");
        SavedMedals.AddRun(LastCompletedSession);
        SavedMedals.Save();
    }
    
    public static bool TryGetPreviousBest(out Medal medal, out Time time)
    {
        medal = _previousBestMedal;
        time = _previousBestTime;
        return time != null;
    }
    
    public static Medal GetMedalForLastRun() => GetMedalForRun(LastCompletedSession);
    
    public static Medal GetMedalForRun(TimedSession session)
    {
        if (session == null || !session.IsFinished)
            return Medal.None;
        
        var level = session.LevelName;
        if (string.IsNullOrWhiteSpace(level) || !MedalRegistry.AllMedals.TryGetValue(level, out var medalTimes))
        {
            return Medal.None;
        }

        return medalTimes.GetMedal(session.FinalTime);
    }

    public static Medal GetLastMedal()
    {
        var level = GetLastLevel();
        
        if (string.IsNullOrWhiteSpace(level) || !MedalRegistry.AllMedals.TryGetValue(level, out var medalTimes))
        {
            return Medal.None;
        }

        var time = GetLastTime();

        return medalTimes?.GetMedal(time) ?? Medal.None;
    }

    public static void UpdateLateJoin(Time alreadyPassed)
    {
        _currentSession.OnLateJoin(alreadyPassed);
        Plugin.L.LogDebug($"Updated Late Join with: {alreadyPassed.GetStringWithMilliseconds()}");
    }

    public static string GetLastLevel()
    {
        return LastCompletedSession?.LevelName;
    }
}
