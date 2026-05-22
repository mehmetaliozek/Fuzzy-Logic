using UnityEngine;

public class Ammo : MonoBehaviour
{
    private int ammoAmount = 10;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Player player))
        {
            player.GetComponentInChildren<Pistol>().AddAmmo(ammoAmount);
            Debug.Log($"Player picked up {ammoAmount} ammo.");
            Destroy(gameObject);
        }
    }
}