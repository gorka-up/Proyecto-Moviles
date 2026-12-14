using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
public class Meteorito : MonoBehaviour
{
    public Sprite[] variantes;

    private Rigidbody2D cuerpo;
    private float velocidadCaida;
    private float giro;
    private float limiteY;

    public void Lanzar(float velocidad, float recorrido)
    {
        float tamano = Random.Range(0.75f, 1.06f);
        transform.localScale = Vector3.one * tamano;

        SpriteRenderer imagen = GetComponent<SpriteRenderer>();
        int dibujo = Random.Range(0, variantes.Length);
        imagen.sprite = variantes[dibujo];
        imagen.flipX = Random.value < 0.5f;

        cuerpo = GetComponent<Rigidbody2D>();
        velocidadCaida = velocidad;
        giro = Random.Range(-38f, 38f);
        limiteY = cuerpo.position.y - recorrido;
        Congelar(false);
    }

    public void Congelar(bool congelado)
    {
        if (congelado)
        {
            cuerpo.linearVelocity = Vector2.zero;
            cuerpo.angularVelocity = 0f;
        }
        else
        {
            cuerpo.linearVelocity = Vector2.down * velocidadCaida;
            cuerpo.angularVelocity = giro;
        }
    }

    private void Update()
    {
        if (cuerpo.position.y < limiteY)
        {
            Destroy(gameObject);
        }
    }
}
