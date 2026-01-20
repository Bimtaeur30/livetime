using System;
using TMPro;
using UnityEngine;

public class NameField : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;

    public event Action<bool> OnValidationChanged;

    private void Awake()
    {
        inputField.onValueChanged.AddListener(Validate);
    }

    private void Validate(string value)
    {
        bool isValid = !string.IsNullOrWhiteSpace(value);
        OnValidationChanged?.Invoke(isValid);
    }
}
