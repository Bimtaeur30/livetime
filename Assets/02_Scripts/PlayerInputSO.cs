using System;
using System.Runtime.InteropServices;
using UnityEditor.ShaderGraph;
using UnityEngine;
using UnityEngine.InputSystem;
[CreateAssetMenu(fileName = "PlayerInputSO", menuName = "Scriptable Objects/PlayerInputSO")]
public class PlayerInputSO : ScriptableObject, Controls.IEventPlayerActions
{
    #region DefaultSetting
    private Controls controls;
    private void OnEnable()
    {
        if (controls == null)
        {
            controls = new Controls();
            controls.EventPlayer.SetCallbacks(this);
        }
        controls.EventPlayer.Enable();
    }
    private void OnDisable()
    {
        controls.EventPlayer.Disable();
    }
    #endregion

    public event Action OnSpaceKeyPressed;
    public event Action<float> OnMouseScrolled; // 0 초과면 위, 0 미만이면 아래
    public void OnSpaceKey(InputAction.CallbackContext context)
    {
        if (context.performed)
            OnSpaceKeyPressed?.Invoke();
    }

    public void OnMouseScroll(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        Vector2 scroll = context.ReadValue<Vector2>();
        OnMouseScrolled?.Invoke(scroll.y);
    }

}
