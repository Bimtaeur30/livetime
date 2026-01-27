using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class EventSelector : MonoBehaviour
{
    [Header("Events")]
    [SerializeField] private GameEventSO[] Inventory;
    [Header("")]
    [SerializeField] private PlayerInputSO playerInputSO;
    [SerializeField] private GameEventSO idleEvent;
    private bool isEventSelectorActive = false;

    public event Action OnScrollUp;
    public event Action OnScrollDown;
    public event Action<bool> OnPopupStateChanged;
    public event Action<GameEventSO> OnChangeSelectedEvent;
    private int currentSelectingEvt;

    private void Awake()
    {
        playerInputSO.OnSpaceKeyPressed += HandleSpaceKeyPressed;
        playerInputSO.OnMouseScrolled += HandleMouseScrolled;
    }

    private void HandleMouseScrolled(float obj)
    {
        if (isEventSelectorActive == false) return; // ¼±ÅÃÃ¢ ÆË¾÷ÁßÀÌ ¾Æ´Ò¶© ¹«½Ã
        int num = 0;
        if (obj > 0)
        {
            OnScrollUp?.Invoke();
            num = 1;
        }
        else if (obj < 0)
        {
            OnScrollDown?.Invoke();
            num = -1;
        }

        int SelectedEvtIdx = currentSelectingEvt + num;

        if (SelectedEvtIdx >= Inventory.Length)
            SelectedEvtIdx = 0;
        else if (SelectedEvtIdx < 0)
            SelectedEvtIdx = Inventory.Length - 1;

        currentSelectingEvt = SelectedEvtIdx;
        GameEventSO selectedEvtSO = Inventory[SelectedEvtIdx];
        OnChangeSelectedEvent?.Invoke(selectedEvtSO);
    }

    private void HandleSpaceKeyPressed()
    {
        if (isEventSelectorActive)
        {
            DeactivateEventSelector();
            isEventSelectorActive = false;
        }
        else
        {
            ActivateEventSelector();
            isEventSelectorActive = true;
        }
    }

    private void ActivateEventSelector()
    {
        EventPlayerManager.Instance.Play(idleEvent);
        OnPopupStateChanged?.Invoke(true);
    }

    private void DeactivateEventSelector()
    {
        EventPlayerManager.Instance.Play(Inventory[currentSelectingEvt]);
        OnPopupStateChanged?.Invoke(false);
    }
}
