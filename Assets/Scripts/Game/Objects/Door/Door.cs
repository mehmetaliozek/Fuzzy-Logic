using UnityEngine;

public class Door : MonoBehaviour
{
    [field: SerializeField]
    private AudioSource AudioSource { get; set; }

    [field: SerializeField]
    private Rigidbody Rigidbody { get; set; }

    private void Update()
    {
        float angularSpeed = Rigidbody.angularVelocity.magnitude;

        if (angularSpeed > 0.1f)
        {

            if (!AudioSource.isPlaying)
            {
                AudioSource.Play();
            }

            float speedRatio = Mathf.Clamp01(angularSpeed / 2);

            AudioSource.volume = speedRatio;
            AudioSource.pitch = 1.0f + (speedRatio * 0.5f);
        }
        else
        {
            if (AudioSource.isPlaying)
            {
                AudioSource.Stop();
            }
        }
    }
}
