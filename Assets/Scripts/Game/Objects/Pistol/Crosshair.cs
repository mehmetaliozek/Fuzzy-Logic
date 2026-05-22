using DG.Tweening;
using UnityEngine;
using Zenject;

public class Crosshair : MonoBehaviour
{
    [Inject]
    private IAttackInput AttackInput { get; set; }

    [field: SerializeField]
    private RectTransform CrosshairTransform { get; set; }


    private void OnEnable()
    {
        AttackInput.OnAttack += OnAttack;
    }

    private void OnDisable()
    {
        AttackInput.OnAttack -= OnAttack;
    }

    private void OnAttack()
    {
        if (CrosshairTransform.localScale != Vector3.one) return;
        CrosshairTransform.DOPunchScale(Vector3.one * 0.1f, 0.2f, 1, 0.5f).SetEase(Ease.Linear).OnComplete(() =>
        {
            CrosshairTransform.localScale = Vector3.one;
        });
    }
}