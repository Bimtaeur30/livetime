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
        context.AudioMusicSource.clip = clip;
        context.AudioMusicSource.Play();
    }

    public void Stop(EventContext context)
    {
        context.AudioMusicSource.Stop();
    }
}
