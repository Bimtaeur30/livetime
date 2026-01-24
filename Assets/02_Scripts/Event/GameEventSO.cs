using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Event/Game Event")]
public class GameEventSO : ScriptableObject
{
    public List<EventActionSO> actions;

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
