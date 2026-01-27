using UnityEngine;

public class NonDanceEventAction : IEventAction
{
    private readonly int danceHash;
    private readonly int idleHash = Animator.StringToHash("IDLE");

    public NonDanceEventAction(int danceHash)
    {
        this.danceHash = danceHash;
    }
    public void Play(EventContext context)
    {
        context.Animator.Play(danceHash);//aaa
    }
    public void Stop(EventContext context)
    {
        context.Animator.Play(idleHash);
    }
}
