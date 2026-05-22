using UnityEngine;
using Zenject;

public class MouseIntensityTracker : MonoBehaviour
{
    [Inject]
    private GameManager GameManager { get; set; }

    [Header("Ayarlar")]
    [Tooltip("Değerin 1.0'a ulaşması için gereken maksimum fare hızı. Bunu oyun hissiyatına göre artırıp azaltabilirsin.")]
    public float maxMouseSpeed = 50.0f;

    [Tooltip("Değerin ne kadar hızlı düşeceği (Sakinleşme hızı).")]
    public float decayRate = 5.0f;

    [Tooltip("Değerin ne kadar hızlı artacağı (Tepki hızı).")]
    public float riseSpeed = 10.0f;

    public float NormalizedIntensity { get; private set; }

    void Update()
    {
        float mouseDeltaX = Input.GetAxisRaw("Mouse X");
        float mouseDeltaY = Input.GetAxisRaw("Mouse Y");

        float currentMagnitude = new Vector2(mouseDeltaX, mouseDeltaY).magnitude;

        float targetIntensity = Mathf.Clamp01(currentMagnitude / Time.deltaTime / maxMouseSpeed);

        if (targetIntensity > NormalizedIntensity)
        {
            NormalizedIntensity = Mathf.Lerp(NormalizedIntensity, targetIntensity, Time.deltaTime * riseSpeed);
        }
        else
        {
            NormalizedIntensity = Mathf.Lerp(NormalizedIntensity, targetIntensity, Time.deltaTime * decayRate);
        }

        GameManager.Turn = NormalizedIntensity;
    }
}