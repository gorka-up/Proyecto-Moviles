using System.Collections;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] private float enemyHealth = 1000f;
    [SerializeField] private float bulletDamage = 100f;
    [SerializeField] private GameObject enemyBullet;
    [SerializeField] private Transform jugador;
    [SerializeField] private float shootForce = 20f;
    [SerializeField] private float fireRate = 5f;
    [SerializeField] float currentHealth;

    private Renderer enemyRenderer;
    private float timer;
    public EnemyHealthUI ui;

    private void Awake()
    {
        currentHealth = enemyHealth;
        ui.UpdateHealthbar(enemyHealth, currentHealth);
        enemyRenderer = GetComponentInChildren<Renderer>();
    }

    private void Update()
    {
        if (jugador == null) return;

        Vector3 targetPos = jugador.position + Vector3.up;
        transform.LookAt(targetPos);

        timer += Time.deltaTime;
        if (timer >= fireRate)
        {
            timer = 0f;
            Shoot(targetPos);
        }
    }

    private void Shoot(Vector3 targetPos)
    {
        if (enemyBullet == null) return;

        Vector3 spawnPos = transform.position + transform.forward * 0.5f;
        Vector3 dir = (targetPos - spawnPos).normalized;

        GameObject bullet = Instantiate(enemyBullet, spawnPos, Quaternion.LookRotation(dir));
        if (bullet.TryGetComponent(out Rigidbody bulletRb))
        {
            bulletRb.AddForce(dir * shootForce, ForceMode.Impulse);
        }

        Destroy(bullet, 3f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Bullet"))
        {
            currentHealth = enemyHealth -= bulletDamage;
            ui.UpdateHealthbar(enemyHealth, currentHealth);
            StartCoroutine(DamageFlash());

            if (enemyHealth <= 0f)
            {
                Destroy(gameObject);
            }
        }
    }

    private IEnumerator DamageFlash()
    {
        if (enemyRenderer != null)
        {
            enemyRenderer.material.color = Color.red;
            yield return new WaitForSeconds(0.5f);
            enemyRenderer.material.color = Color.gray;
        }
    }
}