using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;

public class NameConfirm : MonoBehaviour
{
    [SerializeField] private float animDuration = 1f;
    [SerializeField] private float labPosYUp, labPosYDown;
    [SerializeField] private RectTransform labelTrans;
    [SerializeField] private ParticleSystem confirmParticle;
    [SerializeField] private Button button;

    private StartScene startScene;
    private NameField nameField;
    private bool isLabelShow = false;

    private Sequence btnShakeSeq;
    private Sequence labelMoveSeq;
    private void Awake()
    {
        startScene = GetComponent<StartScene>();
        nameField = GetComponent<NameField>();
        nameField.OnValidationChanged += TryLabelMove;

        labelMoveSeq = DOTween.Sequence()
            .SetAutoKill(false)
            .Pause();

        btnShakeSeq = DOTween.Sequence()
            .Append(labelTrans.DOLocalRotate(new Vector3(0, 0, -10), 0.05f))
            .Append(labelTrans.DOLocalRotate(Vector3.zero, 0.05f))
            .SetAutoKill(false)
            .Pause();

        button.onClick.AddListener(LabelConfirmBtn);
    }


    private void TryLabelMove(bool value)
    {
        if (value == isLabelShow) return;

        labelMoveSeq.Kill();
        labelMoveSeq = DOTween.Sequence()
            .Append(labelTrans.DOAnchorPosY(value ? labPosYUp : labPosYDown, animDuration));

        isLabelShow = value;
    }

    private void LabelConfirmBtn()
    {
        btnShakeSeq.Restart();
        confirmParticle.Play();
        button.interactable = false;

        button.GetComponent<RectTransform>().DOAnchorPosY(labPosYDown, 1.5f).SetEase(Ease.InOutBack).OnComplete(() =>
        {
            Action action = () => startScene.EndStartScene();
            LoadingScreenManager.Instance.LoadingStart(3f, action);
        });
    }


}
