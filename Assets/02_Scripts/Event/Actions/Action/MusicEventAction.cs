using UnityEngine;

public class MusicEventAction : IEventAction
{
    private AudioClip clip;
    public MusicEventAction(AudioClip clip)
    {
        this.clip = clip;
    }

    public void Play(EventContext context)
    {
        context.AudioSource.clip = clip;
        context.AudioSource.Play();
    }

    public void Stop(EventContext context)
    {
        context.AudioSource.Stop();
    }
}
