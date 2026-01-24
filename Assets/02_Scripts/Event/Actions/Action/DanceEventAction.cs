using System.Collections;
using UnityEngine;
using System;
using System.Collections.Generic;

public class DanceEventAction : IEventAction
{
    private readonly int danceHash;
    private readonly int idleHash = Animator.StringToHash("IDLE");

    private Coroutine energyCoroutine;

    public DanceEventAction(int danceHash)
    {
        this.danceHash = danceHash;
    }
    public void Play(EventContext context)
    {
        context.Animator.Play(danceHash);//aaa
        energyCoroutine = context.CoroutineRunner.StartCoroutine(ConsumeEnergy());
        Debug.Log("play");
    }
    public void Stop(EventContext context)
    {
        context.Animator.Play(idleHash);
        if (energyCoroutine != null)
        {
            context.CoroutineRunner.StopCoroutine(energyCoroutine);
            energyCoroutine = null;
        }

        Debug.Log("stop");
    }

    IEnumerator ConsumeEnergy()
    {
        while (true)
        {
            EnergyManager.Instance.ConsumeEnergy(5);
            yield return new WaitForSeconds(1f);

            Debug.Log("Energy Consumed");
        }
    }
}
