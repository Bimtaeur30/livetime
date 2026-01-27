using System;
using UnityEngine;
using DG.Tweening;
using TMPro;
[RequireComponent(typeof(EventSelector))]
public class EventSelectorUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject EventSelectorBar;
    [SerializeField] private TextMeshProUGUI EvtNameTxt;
    [SerializeField] private RectTransform ScrollUpImage;
    [SerializeField] private RectTransform ScrollDownImage;
    [SerializeField] private Vector2 ScrollImageBigSize;
    [SerializeField] private Vector2 ScrollImageOrizineSize;

    private EventSelector eventSelector;

    private void Awake()
    {
        eventSelector = GetComponent<EventSelector>();
        eventSelector.OnPopupStateChanged += HandlePopupStateChanged;
        eventSelector.OnScrollUp += HandleScrollUp;
        eventSelector.OnScrollDown += HandleScrollDown;
        eventSelector.OnChangeSelectedEvent += HandleShowEvt;
    }

    private void HandleShowEvt(GameEventSO so)
    {
        EvtNameTxt.text = so.EventName;
    }

    private void HandlePopupStateChanged(bool obj)
    {
        if (obj)
        {
            EventSelectorBar.SetActive(true);
        }
        else
        {
            EventSelectorBar.SetActive(false);
        }
    }

    private void HandleScrollDown()
    {
        ScrollImageAnimation(ScrollDownImage);
    }

    private void HandleScrollUp()
    {
        ScrollImageAnimation(ScrollUpImage);
    }

    private void ScrollImageAnimation(RectTransform scrollImage)
    {
        scrollImage.DOKill();
        scrollImage.DOSizeDelta(ScrollImageBigSize, 0.1f).OnComplete(() =>
        {
            scrollImage.DOSizeDelta(ScrollImageOrizineSize, 0.1f);
        });
    }
}
