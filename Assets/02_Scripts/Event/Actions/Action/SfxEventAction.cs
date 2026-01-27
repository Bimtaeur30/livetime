using UnityEngine;

public class SfxEventAction : IEventAction
{
    private AudioClip clip;
    public SfxEventAction(AudioClip clip)
    {
        this.clip = clip;
    }
    public void Play(EventContext context)
    {
        context.AudioSfxSource.PlayOneShot(clip);
    }

    public void Stop(EventContext context)
    {
    }
}
