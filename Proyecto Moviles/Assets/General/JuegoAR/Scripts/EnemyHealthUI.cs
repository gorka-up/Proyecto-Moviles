using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyHealthUI : MonoBehaviour
{
    public Image healthFill;
    public TextMeshPro healthText;

    void Start()
    {
        healthText = GetComponentInParent<TextMeshPro>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // Update is called once per frame
    public void UpdateHealthbar(float vidaMax, float vidaActual)
    {
        healthFill.fillAmount = vidaActual / vidaMax;
        healthText.text = $"{vidaActual}";
    }
}
