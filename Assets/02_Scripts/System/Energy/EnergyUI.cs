using UnityEngine;
using UnityEngine.UI;

public class EnergyUI : MonoBehaviour
{
    [SerializeField] Image barFill;
    [SerializeField] float lerpSpeed = 5f;

    private float targetFill;
    private float maxValue;
    private void Awake()
    {
        EnergyManager.Instance.OnEnergyChanged += OnEnergyChanged;
        EnergyManager.Instance.InitEnergyValue += Init;
    }
    private void Init(int value)
    {
        maxValue = value;
        barFill.fillAmount = 1f;
    }
    private void OnEnergyChanged(int value)
    {
        targetFill = (float)value / maxValue;
        Debug.Log("Energy UI Updated: " + barFill.fillAmount);
    }

    private void Update()
    {
        barFill.fillAmount = Mathf.Lerp(barFill.fillAmount, targetFill, Time.deltaTime * lerpSpeed);
    }
}
