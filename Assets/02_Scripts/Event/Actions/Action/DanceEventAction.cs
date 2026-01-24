using UnityEngine;

public class DanceEventAction : IEventAction
{
    private readonly int danceHash;
    private readonly int idleHash = Animator.StringToHash("IDLE");

    public DanceEventAction(int danceHash)
    {
        this.danceHash = danceHash;
    }
    public void Play(EventContext context)
    {
        context.Animator.Play(danceHash);//aaa
        Debug.Log("play");
    }
    public void Stop(EventContext context)
    {
        context.Animator.Play(idleHash);
        Debug.Log("stop");

    }
}
