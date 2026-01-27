using System;
using UnityEngine;

[System.Serializable]
public class EventContext
{
    public Animator Animator;
    public Transform EffectRoot;
    public AudioSource AudioMusicSource;
    public AudioSource AudioSfxSource;
    public ICoroutineRunner CoroutineRunner;
}
