using UnityEngine;

public abstract class EventActionSO : ScriptableObject
{
    public abstract IEventAction CreateAction();
}
