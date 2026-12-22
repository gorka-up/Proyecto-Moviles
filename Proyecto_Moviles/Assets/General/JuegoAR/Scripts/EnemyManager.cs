using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
using TMPro;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] private float enemyHealth = 1000f;
    [SerializeField] private float bulletDamage = 100f;
    [SerializeField] private GameObject enemyBullet;
    [SerializeField] private Transform jugador;
    [SerializeField] private float shootForce = 20f;
    [SerializeField] private float fireRate = 5f;
    [SerializeField] float currentHealth;

    private static float score = 1000;

    private Renderer enemyRenderer;
    private float timer;
    public EnemyHealthUI ui;
    public TMPro.TextMeshProUGUI scoreText;
    private void Awake()
    {
        var obj = GameObject.Find("ScoreText");
        if (obj != null)
        {
            scoreText = obj.GetComponent<TextMeshProUGUI>();
        }
        currentHealth = enemyHealth;
        ui.UpdateHealthbar(enemyHealth, currentHealth);
        enemyRenderer = GetComponentInChildren<Renderer>();
        jugador = Camera.main.transform;
    }

    private void Update()
    {
        if (jugador == null) return;

        Vector3 targetPos = jugador.position + Vector3.up;
        transform.LookAt(targetPos);
        float tiempo = Time.deltaTime;
        timer += Time.deltaTime;

        if (timer >= fireRate)
        {
            timer = 0f;
            Shoot(targetPos);
        }

        score -= Time.deltaTime;

        int minutes = Mathf.FloorToInt(tiempo / 60);
        int seconds = Mathf.FloorToInt(tiempo % 60);
        scoreText.text = $"{minutes:00}:{seconds:00}";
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
                SaveScore();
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

    private async void SaveScore()
    {

        if (score == 0 || !GoogleAuthManager.Instance.isSignedIn)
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