using UnityEngine;

public class PlayerStateController : MonoBehaviour
{
    [SerializeField] private GameEventSO energyDepletedEvent;
    private bool isDown = false;
    

    private void Awake()
    {
        EnergyManager.Instance.OnEnergyDepleted += HandleEnergyDepleted;
    }

    private void HandleEnergyDepleted()
    {
        if (!isDown)
        {
            isDown = true;
            EventPlayerManager.Instance.Play(energyDepletedEvent);
            Debug.Log("Player is down due to energy depletion.");
        }
    }
}
