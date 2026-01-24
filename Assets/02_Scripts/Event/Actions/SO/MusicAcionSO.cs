using UnityEngine;

[CreateAssetMenu(menuName = "Event/Action/Music")]
public class MusicActionSO : EventActionSO
{
    [SerializeField] private AudioClip audioClip;
    public override IEventAction CreateAction()
    {
        return new MusicEventAction(audioClip);
    }
}
