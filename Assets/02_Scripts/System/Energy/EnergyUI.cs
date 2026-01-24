using UnityEngine;
using UnityEngine.UI;

public class EnergyUI : MonoBehaviour
{
    [SerializeField] Image barFill;
    private float maxValue;
    private void Awake()
    {
        EnergyManager.Instance.OnEnergyChanged += AdjustBarFillValue;
        EnergyManager.Instance.InitEnergyValue += Init;
    }
    private void Init(int value)
    {
        maxValue = value;
        barFill.fillAmount = 1f;
    }
    private void AdjustBarFillValue(int value)
    {
        barFill.fillAmount = (float)value / maxValue;
        Debug.Log("Energy UI Updated: " + barFill.fillAmount);
    }
}
