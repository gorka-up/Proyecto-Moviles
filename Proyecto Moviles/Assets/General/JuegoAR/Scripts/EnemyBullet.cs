using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] private float stunDuration = 1.5f;

    private void OnCollisionEnter(Collision collision)
    {
        // En XR, el collider puede estar en un hijo (como la cámara o el cuerpo),
        // así que GetComponentInParent es muy práctico
        MobileShoot player = collision.gameObject.GetComponentInParent<MobileShoot>();
        if (player != null)
        {
            player.applyStun(stunDuration);
        }

        Destroy(gameObject);
    }
}