using DG.Tweening;
using System.Collections;
using UnityEngine;
using Zenject;

public class GameOver : MonoBehaviour, ISubcriber
{

    [Inject]
    private EventBus EventBus { get; set; }

    [field: SerializeField]
    private AudioSource AudioSource { get; set; }

    [field: SerializeField]
    private CanvasGroup CanvasGroup { get; set; }

    private void OnEnable()
    {
        EventBus.Subscribe(GameEvents.GameOver, OnGameOver, this);
    }

    private void OnDisable()
    {
        EventBus.Unsubscribe(GameEvents.GameOver, OnGameOver, this);
    }

    private void OnGameOver()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        DOTween.To(() => CanvasGroup.alpha, x => CanvasGroup.alpha = x, 1f, 2.5f).SetEase(Ease.Linear);
        StartCoroutine(PlayAudioAfterDelay());
    }

    private IEnumerator PlayAudioAfterDelay()
    {
        yield return new WaitForSeconds(0.5f);
        AudioSource.Play();
    }
}