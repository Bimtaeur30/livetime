using UnityEngine;

public class EventPlayer : MonoBehaviour, ICoroutineRunner
{
    [SerializeField] private EventContext context;

    private GameEvent currentEvent;

    private void Awake()
    {
        context.CoroutineRunner = this;
    }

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
