using UnityEngine;

public class EventPlayer : MonoBehaviour
{
    [SerializeField] private EventContext context;

    private GameEvent currentEvent;

    public void Play(GameEventSO eventSO)
    {
        Stop();

        currentEvent = eventSO.CreateEvent();
        currentEvent.Play(context);
    }

    public void Stop()
    {
        if (currentEvent == null)
            return;

        currentEvent.Stop(context);
        currentEvent = null;
    }
}
