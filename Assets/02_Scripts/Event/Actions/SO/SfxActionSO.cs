using UnityEngine;

[CreateAssetMenu(menuName = "Event/Action/Sfx")]
public class SfxActionSO : EventActionSO
{
    [SerializeField] private AudioClip audioClip;
    public override IEventAction CreateAction()
    {
        return new SfxEventAction(audioClip);
    }
}
