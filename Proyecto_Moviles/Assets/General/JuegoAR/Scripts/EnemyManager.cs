using System.Collections;
using TMPro;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] private float enemyHealth = 1000f;
    [SerializeField] private float bulletDamage = 100f;
    [SerializeField] private GameObject enemyBullet;
    [SerializeField] private Transform jugador;
    [SerializeField] private float shootForce = 20f;
    [SerializeField] private float fireRate = 5f;
    [SerializeField] private float currentHealth;

    private float score = 1000f;
    private float elapsedTime;
    private bool isDead;

    private Renderer enemyRenderer;
    private Collider enemyCollider;
    private Color originalColor = Color.white;
    private float timer;

    public EnemyHealthUI ui;
    public TextMeshProUGUI scoreText;

    private void Awake()
    {
        var obj = GameObject.Find("ScoreText");
        if (obj != null)
        {
            scoreText = obj.GetComponent<TextMeshProUGUI>();
        }

        currentHealth = enemyHealth;
        if (ui != null)
        {
            ui.UpdateHealthbar(enemyHealth, currentHealth);
        }

        enemyCollider = GetComponent<Collider>();
        enemyRenderer = GetComponentInChildren<Renderer>();
        if (enemyRenderer != null)
        {
            originalColor = enemyRenderer.material.color;
        }

        if (jugador == null && Camera.main != null)
        {
            jugador = Camera.main.transform;
        }
    }

    private void OnDisable()
    {
        if (enemyRenderer != null)
        {
            enemyRenderer.material.color = originalColor;
        }
    }

    private void Update()
    {
        if (isDead) return;
        if (jugador == null && Camera.main != null)
        {
            jugador = Camera.main.transform;
        }
        if (jugador == null) return;

        Vector3 targetPos = jugador.position;
        transform.LookAt(targetPos);

        elapsedTime += Time.deltaTime;
        timer += Time.deltaTime;

        if (timer >= fireRate)
        {
            timer = 0f;
            Shoot(targetPos);
        }

        score = Mathf.Max(0f, score - Time.deltaTime);

        if (scoreText != null)
        {
            int minutes = Mathf.FloorToInt(elapsedTime / 60f);
            int seconds = Mathf.FloorToInt(elapsedTime % 60f);
            scoreText.text = $"{minutes:00}:{seconds:00}";
        }
    }

    private void Shoot(Vector3 targetPos)
    {
        if (enemyBullet == null) return;

        Vector3 dir = (targetPos - transform.position).normalized;
        float offset = enemyCollider != null ? enemyCollider.bounds.extents.magnitude + 0.1f : 0.6f;
        Vector3 spawnPos = transform.position + dir * offset;

        GameObject bullet = Instantiate(enemyBullet, spawnPos, Quaternion.LookRotation(dir));

        if (enemyCollider != null && bullet.TryGetComponent(out Collider bulletCol))
        {
            Physics.IgnoreCollision(bulletCol, enemyCollider);
        }

        if (bullet.TryGetComponent(out Rigidbody bulletRb))
        {
            bulletRb.AddForce(dir * shootForce, ForceMode.Impulse);
        }

        Destroy(bullet, 3f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isDead || !collision.gameObject.CompareTag("Bullet")) return;

        Destroy(collision.gameObject);

        currentHealth = Mathf.Max(0f, currentHealth - bulletDamage);
        if (ui != null)
        {
            ui.UpdateHealthbar(enemyHealth, currentHealth);
        }

        StopAllCoroutines();
        StartCoroutine(DamageFlash());

        if (currentHealth <= 0f)
        {
            isDead = true;
            SaveScore();
            Destroy(gameObject);
        }
    }

    private IEnumerator DamageFlash()
    {
        if (enemyRenderer != null)
        {
            enemyRenderer.material.color = Color.red;
            yield return new WaitForSeconds(0.5f);
            enemyRenderer.material.color = originalColor;
        }
    }

    private async void SaveScore()
    {
        if (score <= 0f ||
            GoogleAuthManager.Instance == null ||
            !GoogleAuthManager.Instance.isSignedIn ||
            FirestoreManager.Instance == null)
        {
            return;
        }

        try
        {
            await FirestoreManager.Instance.SaveScoreAsync("AR", (long)score);
        }
        catch (System.Exception e)
        {
            Debug.LogError("ERROR AL SUBIR LA PUNTUACIÓN AR: " + e.Message);
        }
    }
}