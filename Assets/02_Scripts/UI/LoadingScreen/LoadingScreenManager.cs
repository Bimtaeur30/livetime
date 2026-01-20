using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;

public class LoadingScreenManager : MonoSingleton<LoadingScreenManager>
{
    [SerializeField] private float fadeDuration = 1f;
    private CanvasGroup canvasGroup;

    Sequence sequence = DOTween.Sequence();

    protected override void Awake()
    {
        base.Awake();
        canvasGroup = GetComponent<CanvasGroup>();
    }
    public void LoadingStart(float time, Action action = null)
    {
        sequence.Kill();
        sequence = DOTween.Sequence();

        sequence.Append(canvasGroup.DOFade(1f, fadeDuration));
        if (action != null)
        {
            sequence.AppendCallback(() =>
            {
                action?.Invoke();
            });
        }
        sequence.AppendInterval(time);
        sequence.Append(canvasGroup.DOFade(0f, fadeDuration));
    }
}
