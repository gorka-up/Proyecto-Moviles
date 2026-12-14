using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(PolygonCollider2D))]
public class ControlNave : MonoBehaviour
{
    public Camera targetCamera;
    [Min(1)] public float velocidad = 14f;
    public PartidaNormal partida;
    public GameObject escudo;

    [HideInInspector] public float TiempoEscudo;

    private Rigidbody2D cuerpo;
    private float destinoX;
    private float margenNave;

    private void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        destinoX = cuerpo.position.x;

        PolygonCollider2D forma = GetComponent<PolygonCollider2D>();
        margenNave = forma.bounds.extents.x + 0.09f;
    }

    public void MoverHacia(Vector2 toque)
    {
        Vector3 punto = targetCamera.ScreenToWorldPoint(toque);
        destinoX = punto.x;
    }

    private void FixedUpdate()
    {
        if (TiempoEscudo > 0f)
        {
            TiempoEscudo -= Time.fixedDeltaTime;
            if (TiempoEscudo <= 0f)
            {
                QuitarEscudo();
            }
        }

        // Deja espacio para que las alas no salgan de la pantalla.
        float mitadPantalla = targetCamera.orthographicSize * targetCamera.aspect;
        float limite = Mathf.Max(0f, mitadPantalla - margenNave);
        float centro = targetCamera.transform.position.x;
        destinoX = Mathf.Clamp(destinoX, centro - limite, centro + limite);

        Vector2 posicion = cuerpo.position;
        float paso = velocidad * Time.fixedDeltaTime;
        posicion.x = Mathf.MoveTowards(posicion.x, destinoX, paso);
        cuerpo.MovePosition(posicion);
    }

    public void ActivarEscudo(float segundos)
    {
        TiempoEscudo = segundos;
        escudo.SetActive(true);
    }

    private void QuitarEscudo()
    {
        TiempoEscudo = 0f;
        escudo.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (Time.timeScale == 0f) return;

        Potenciador premio = otro.GetComponent<Potenciador>();
        if (premio != null)
        {
            partida.Recoger(premio);
            return;
        }

        Meteorito roca = otro.GetComponent<Meteorito>();
        if (roca == null) return;

        if (TiempoEscudo > 0f)
        {
            QuitarEscudo();
            Destroy(roca.gameObject);
        }
        else
        {
            partida.Terminar();
        }
    }
}
