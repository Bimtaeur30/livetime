using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Event/Game Event")]
public class GameEventSO : ScriptableObject
{
    [field:SerializeField] public string EventName;
    [field:SerializeField] public List<EventActionSO> actions { get; private set; }

    public GameEvent CreateEvent()
    {
        var gameEvent = new GameEvent();

        foreach (var actionSO in actions)
        {
            gameEvent.AddAction(actionSO.CreateAction());
        }

        return gameEvent;
    }
}
