using System;

namespace MedalsMod.GameObj;

internal sealed class ActionLocalizationUpdate : ILocalizationUpdateReceiver
{
    private Action _action;
    
    public ActionLocalizationUpdate(Action onUpdate)
    {
        _action = onUpdate;
    }
    
    public void UpdateLocalization()
    {
        _action?.Invoke();
    }
}