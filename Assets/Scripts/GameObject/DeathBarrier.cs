using UnityEngine;

public class DeathBarrier : MonoBehaviour
{
    /// <summary>
    /// Handle the player entering the death barrier
    /// </summary>
    /// <param name="obj">The collider that triggered the barrier</param>
    void OnTriggerEnter2D(Collider2D obj)
    {
        if (obj.CompareTag("Player"))
        {
            GameManager.Instance.PlayerDeath();
        }
        else if (obj.attachedRigidbody != null && obj.attachedRigidbody.bodyType == RigidbodyType2D.Dynamic)
        {
            Destroy(obj.gameObject);
        }
    }
}