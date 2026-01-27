using UnityEngine;

public class EventPlayerManager : MonoSingleton<EventPlayerManager>, ICoroutineRunner
{
    [SerializeField] private EventContext context;

    private GameEvent currentEvent;

    protected override void Awake()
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
