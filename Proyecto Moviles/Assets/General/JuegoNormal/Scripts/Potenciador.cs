using UnityEngine;

public class Potenciador : MonoBehaviour
{
    public enum Tipo { Escudo, DoblePuntuacion, Congelacion }

    public Tipo tipo;
    [Min(1)] public float duracion = 10f;

    public void Lanzar(float velocidad, float recorrido)
    {
        Rigidbody2D cuerpo = GetComponent<Rigidbody2D>();
        cuerpo.linearVelocity = Vector2.down * velocidad;

        float tiempoDeCaida = recorrido / velocidad;
        Destroy(gameObject, tiempoDeCaida);
    }
}
