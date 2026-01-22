using UnityEngine;

[CreateAssetMenu(fileName = "EventSO", menuName = "Scriptable Objects/EventSO")]
public class EventSO : ScriptableObject
{
    public string eventName;
    public string className;
    public int stateIndex;
    public AnimParamSO stateParam;
}
