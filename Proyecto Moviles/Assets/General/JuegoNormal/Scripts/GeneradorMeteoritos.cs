using UnityEngine;

public class GeneradorMeteoritos : MonoBehaviour
{
    public Camera camara;
    public Meteorito meteorito;
    public ScoreAndSpeed progreso;
    public Potenciador[] potenciadores;

    [Tooltip("Espera entre 5 segundos y este valor antes de usar la siguiente fila.")]
    [Min(5)] public float intervaloPotenciadores = 6f;
    [HideInInspector] public float TiempoCongelacion;

    private float espera = 0.45f;
    private float esperaPotenciador = 2f;

    public void Congelar(float segundos)
    {
        TiempoCongelacion = segundos;
        bool congelar = segundos > 0f;
        Meteorito[] rocas = FindObjectsByType<Meteorito>(FindObjectsSortMode.None);

        foreach (Meteorito roca in rocas)
        {
            roca.Congelar(congelar);
        }
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        if (TiempoCongelacion > 0f)
        {
            TiempoCongelacion -= Time.deltaTime;
            if (TiempoCongelacion <= 0f)
            {
                Congelar(0f);
            }
            return;
        }

        espera -= Time.deltaTime;
        esperaPotenciador -= Time.deltaTime;

        if (espera <= 0f)
        {
            CrearFila();
        }
    }

    private void CrearFila()
    {
        float dificultad = progreso.Dificultad;
        espera = Mathf.Lerp(0.9f, 0.5f, dificultad);
        float velocidad = Mathf.Lerp(3.8f, 8.5f, dificultad);

        float alto = camara.orthographicSize * 2f;
        float ancho = alto * camara.aspect;
        float recorrido = alto + 1.2f;
        int carriles = Mathf.FloorToInt(ancho / 1.25f);
        if (carriles < 2) carriles = 2;

        // Un carril siempre lleva roca y otro queda libre.
        int obligatorio = Random.Range(0, carriles);
        int libre = obligatorio + Random.Range(1, carriles);
        if (libre >= carriles)
        {
            libre -= carriles;
        }

        if (esperaPotenciador <= 0f && potenciadores.Length > 0)
        {
            int tipo = Random.Range(0, potenciadores.Length);
            float centro = (libre + 0.5f) / carriles;
            Vector3 inicio = PosicionArriba(centro);
            Potenciador premio = Instantiate(potenciadores[tipo], inicio, Quaternion.identity);
            premio.Lanzar(velocidad, recorrido);
            esperaPotenciador = Random.Range(5f, intervaloPotenciadores);
        }

        for (int i = 0; i < carriles; i++)
        {
            if (i == libre) continue;

            if (i == obligatorio || Random.value <= dificultad)
            {
                float centro = (i + Random.Range(0.39f, 0.61f)) / carriles;
                Vector3 inicio = PosicionArriba(centro);
                Meteorito roca = Instantiate(meteorito, inicio, Quaternion.identity);
                roca.Lanzar(velocidad, recorrido);
            }
        }
    }

    private Vector3 PosicionArriba(float x)
    {
        // En la cámara, 0 es el borde izquierdo y 1 el derecho.
        Vector3 punto = camara.ViewportToWorldPoint(new Vector3(x, 1f, 0f));
        punto.y += 0.6f;
        punto.z = 0f;
        return punto;
    }
}
