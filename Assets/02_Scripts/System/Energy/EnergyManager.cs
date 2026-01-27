using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class EnergyManager : MonoSingleton<EnergyManager>
{
    [SerializeField] private int maxEnergy = 100;
    public event Action<int> OnEnergyChanged;
    public event Action<int> InitEnergyValue;
    public event Action OnEnergyDepleted;

    private int _energy;
    public int Energy
    {
        get => _energy;
        set
        {
            _energy = Mathf.Clamp(value, 0, maxEnergy);
            OnEnergyChanged?.Invoke(Energy);

            if (_energy == 0)
            {
                OnEnergyDepleted?.Invoke();
            }
        }
    }
    protected override void Awake()
    {
        InitEnergy();
    }

    private void InitEnergy() // 에너지 초기화
    {
        Energy = maxEnergy;
        InitEnergyValue?.Invoke(Energy);
    }

    public void ConsumeEnergy(int amount) // 에너지 소비
    {
        Energy -= amount;
    }

    public void RestoreEnergy(int amount) // 에너지 회복
    {
        Energy += amount;
    }
}
