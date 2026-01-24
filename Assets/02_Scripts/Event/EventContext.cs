using System;
using UnityEngine;

[System.Serializable]
public class EventContext
{
    public Animator Animator;
    public Transform EffectRoot;
    public AudioSource AudioSource;
    public ICoroutineRunner CoroutineRunner;
}
