using UnityEngine;

[CreateAssetMenu(menuName = "Event/Action/NonDance")]
public class NonDanceActionSO : EventActionSO
{
    [SerializeField] private AnimParamSO paramSO;
    public override IEventAction CreateAction()
    {
        return new NonDanceEventAction(paramSO.ParamHash);
    }
}
