using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] private float stunDuration = 1.5f;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponentInParent<EnemyManager>() != null) return;

        MobileShoot player = collision.gameObject.GetComponentInParent<MobileShoot>();
        if (player != null)
        {
            player.applyStun(stunDuration);
        }

        Destroy(gameObject);
    }
}