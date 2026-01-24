using UnityEngine;

[CreateAssetMenu(menuName = "Event/Action/Dance")]
public class DanceActionSO : EventActionSO
{
    [SerializeField] private AnimParamSO paramSO;
    public override IEventAction CreateAction()
    {
        return new DanceEventAction(paramSO.ParamHash);
    }
}
