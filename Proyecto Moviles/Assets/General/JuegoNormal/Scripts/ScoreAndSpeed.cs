using UnityEngine;
using TMPro; 

public class ScoreAndSpeed : MonoBehaviour
{
    [SerializeField] private Renderer backgroundRenderer;
    [SerializeField] private TMP_Text scoreText; 
    [Header("Configuración de Velocidad y Distancia")]
    [SerializeField] private float baseSpeed = 5f;          // 5 metros por segundo al empezar
    [SerializeField] private float speedStep = 1.5f;        // Cuánto sube la velocidad cada 1000m
    [SerializeField] private float maxSpeed = 25f;
    [SerializeField] private float metersPerMilestone = 1000f;
    [SerializeField] private float scrollVisualFactor = 0.05f; // Ajusta la velocidad visual del UV
    [SerializeField] private float scoreMultiplier = 10f;
    private float totalDistance;
    private float currentSpeed;
    private Vector2 textureOffset;

    private void Awake()
    {
        if (backgroundRenderer == null)
        {
            backgroundRenderer = GetComponent<Renderer>();
        }
        currentSpeed = baseSpeed;
    }

    private void Update()
    {
        // 1. Calcular el nivel de velocidad según los tramos de 1000m alcanzados
        int milestonesReached = Mathf.FloorToInt(totalDistance / metersPerMilestone);
        currentSpeed = baseSpeed + (milestonesReached * speedStep);
        currentSpeed = Mathf.Min(currentSpeed, maxSpeed);
        // 2. Avanzar la distancia (score) en función del tiempo
        float deltaDistance = currentSpeed * Time.deltaTime;
        totalDistance += deltaDistance;

        // 3. Mover la textura del fondo sincronizada con la velocidad actual
        if (backgroundRenderer != null)
        {
            textureOffset.y += currentSpeed * scrollVisualFactor * Time.deltaTime;
            // Evita que el número crezca infinitamente tras mucho tiempo jugando
            textureOffset.y %= 1f;
            backgroundRenderer.material.mainTextureOffset = textureOffset;
        }

        // 4. Actualizar el texto en pantalla (mostrando metros enteros)
        if (scoreText != null)
        {
            int scoreToDisplay = Mathf.FloorToInt(totalDistance * scoreMultiplier);
            scoreText.text = scoreToDisplay.ToString() + " m";
        }
    }

    // Método útil si luego quieres reiniciar la partida o consultar el score
    public int GetScore() => Mathf.FloorToInt(totalDistance);
}
//Mathf.FloorToInt es una función que redondea floats para convertirlos a enteros, pues el score sube por enteros y la cantidad de veces llegadas a 1000 m también 