using UnityEngine;

public interface IEventAction
{
    void Play(EventContext context);
    void Stop(EventContext context);
}
