using UnityEngine;
public class ControlNave : MonoBehaviour
{

    [SerializeField] float sensibilidad = 0.01f; //Sensibilidad de movimiento
    [SerializeField] float Xmin = -4f; //Rango del eje X por el que la nave se moverá
    [SerializeField] float Xmax = 4f;

    //Variables para probar el juego con ratón
    private Vector3 ultPos; 
    private bool estaArrastrando; 
    // Update is called once per frame
    void Update()
    {
        if(Input.touchCount > 0) //Comprueba si se está tocando la pantalla
        {
            Touch toque = Input.GetTouch(0); //Guarda el primer toque
            if(toque.phase == TouchPhase.Moved) //Si se ha movido 
            {
                MoverPorX(toque.deltaPosition.x * sensibilidad); //Calcula la distancia movida y aplica la sensibilidad llamando a MoverPorX para desplazar la nave
            }
            return; //Impide pasar a la lógica de ratón
        }

        if(Input.GetMouseButtonDown(0)) //Detecta si el ratón ha pinchado sobre la nave
        {
            estaArrastrando = true; 
            ultPos = Input.mousePosition; //Guardamos la posición donde el ratón está y confirmamos que está arrastrando
        }
        else if(Input.GetMouseButton(0) && estaArrastrando) //Si el ratón se mueve
        {
            float Xdelta = Input.mousePosition.x - ultPos.x; //Calcula la x recorrida
            ultPos = Input.mousePosition; //La última posición ahora es la actual
            MoverPorX(Xdelta *  sensibilidad); //Se aplica sensibilidad a la x recorrida y se mueve la nave
        }
        else if(Input.GetMouseButtonUp(0))
        {
            estaArrastrando = false; //Cuando dejamos de clicar, no arrastra
        }
    }

    public void MoverPorX(float Xdelta) //Movimiento de la nave
    {
        Vector3 pos = transform.position;   //Pos actual guardada
        pos.x = Mathf.Clamp(Xdelta, Xmin, Xmax); //Adapta la x recorrida al rango definido y mueve la nave
        transform.position = pos;  //Guarda la nueva posición
    }
}
