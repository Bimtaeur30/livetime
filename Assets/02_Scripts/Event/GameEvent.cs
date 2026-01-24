using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GameEvent
{
    private List<IEventAction> actions = new();

    public void AddAction(IEventAction action)
    {
        actions.Add(action);
    }

    public void Play(EventContext context)
    {
        foreach(var action in actions)
            action.Play(context);
    }

    public void Stop(EventContext context)
    {
        foreach (var action in actions)
            action.Stop(context);
    }
}
