using UnityEngine;

public class Medkit : MonoBehaviour
{
    private float healAmount = 50f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Player player))
        {
            player.Heal(healAmount);
            Debug.Log("Player healed by " + healAmount);
            Destroy(gameObject);
        }
    }
}