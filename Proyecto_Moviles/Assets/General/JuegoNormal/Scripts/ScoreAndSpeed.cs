using TMPro;
using UnityEngine;

public class ScoreAndSpeed : MonoBehaviour
{
    public Renderer backgroundRenderer;
    public Camera camara;
    public TMP_Text scoreText;

    [Header("Velocidad y distancia")]
    public float baseSpeed = 5f;
    public float speedStep = 1.5f;
    public float maxSpeed = 25f;
    [Min(1)] public float metersPerMilestone = 200f;
    public float scrollVisualFactor = 0.05f;
    public float scoreMultiplier = 5f;

    [HideInInspector] public float Dificultad;
    [HideInInspector] public float TiempoDoble;

    private float totalDistance;
    private float puntosExtra;
    private float velocidad;
    private Material fondo;
    private float aspecto;
    private Vector2 desplazamiento;

    private void Awake()
    {
        velocidad = baseSpeed;
        fondo = backgroundRenderer.material;
        AjustarFondo();
    }

    private void Update()
    {
        if (aspecto != camara.aspect)
        {
            AjustarFondo();
        }

        if (Time.timeScale == 0f) return;

        float avance = velocidad * Time.deltaTime;
        totalDistance += avance * scoreMultiplier;

        if (TiempoDoble > 0f)
        {
            float segundos = Mathf.Min(Time.deltaTime, TiempoDoble);
            puntosExtra += velocidad * segundos * scoreMultiplier;
            TiempoDoble -= segundos;
        }

        ActualizarVelocidad();
        MoverFondo(avance);
        scoreText.SetText("{0} m", GetScore());
    }

    public void ActivarDoble(float segundos)
    {
        TiempoDoble = segundos;
    }

    public int GetScore()
    {
        return Mathf.FloorToInt(totalDistance + puntosExtra);
    }

    private void ActualizarVelocidad()
    {
        // El x2 suma puntos, pero no adelanta el siguiente tramo de 200 m.
        int tramos = Mathf.FloorToInt(totalDistance / metersPerMilestone);
        velocidad = baseSpeed + tramos * speedStep;
        if (velocidad > maxSpeed) velocidad = maxSpeed;

        Dificultad = Mathf.InverseLerp(baseSpeed, maxSpeed, velocidad);
    }

    private void MoverFondo(float avance)
    {
        desplazamiento.y += avance * scrollVisualFactor;
        // Al llegar al final de la imagen, el fondo se repite.
        desplazamiento.y = desplazamiento.y % 1f;
        fondo.mainTextureOffset = desplazamiento;
    }

    private void AjustarFondo()
    {
        aspecto = camara.aspect;
        float alto = camara.orthographicSize * 2f;
        float ancho = alto * aspecto;
        backgroundRenderer.transform.localScale = new Vector3(ancho, alto, 1f);

        // Recorta la imagen sin estirarla al girar el móvil.
        float proporcion = aspecto * fondo.mainTexture.height / fondo.mainTexture.width;
        Vector2 recorte = Vector2.one;
        if (proporcion < 1f)
        {
            recorte.x = proporcion;
        }
        else
        {
            recorte.y = 1f / proporcion;
        }

        fondo.mainTextureScale = recorte;
        desplazamiento.x = (1f - recorte.x) / 2f;
        fondo.mainTextureOffset = desplazamiento;
    }

    private void OnDestroy()
    {
        Destroy(fondo);
    }
}
