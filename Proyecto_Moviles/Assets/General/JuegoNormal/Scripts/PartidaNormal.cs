using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Screen = UnityEngine.Device.Screen;

public class PartidaNormal : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public ControlNave nave;
    public ScoreAndSpeed progreso;
    public GeneradorMeteoritos generador;

    public RectTransform zonaSegura;
    public GameObject hud;
    public TMP_Text recordHud;
    public TMP_Text contadorEscudo;
    public TMP_Text contadorDoble;
    public TMP_Text contadorCongelacion;

    public GameObject panel;
    public GridLayoutGroup ventana;
    public GameObject continuar;
    public TMP_Text titulo;
    public TMP_Text resultado;
    public TMP_Text mejorMarca;

    private const string ClaveRecord = "JuegoNormal.RecordMetros";
    private int record;
    private bool arrastrando;
    private int dedo;
    private Rect area;
    private Vector2 resolucion;
    private Vector2 espacioVentana;

    private void Awake()
    {
        Time.timeScale = 1f;
        record = PlayerPrefs.GetInt(ClaveRecord, 0);
        recordHud.text = record + " m";
    }

    public void OnPointerDown(PointerEventData toque)
    {
        if (panel.activeSelf || arrastrando) return;
        if (toque.button != PointerEventData.InputButton.Left) return;

        arrastrando = true;
        dedo = toque.pointerId;
        nave.MoverHacia(toque.position);
    }

    public void OnDrag(PointerEventData toque)
    {
        if (arrastrando && toque.pointerId == dedo)
        {
            nave.MoverHacia(toque.position);
        }
    }

    public void OnPointerUp(PointerEventData toque)
    {
        if (toque.pointerId == dedo)
        {
            arrastrando = false;
        }
    }

    public void Recoger(Potenciador premio)
    {
        if (premio.tipo == Potenciador.Tipo.Escudo)
        {
            nave.ActivarEscudo(premio.duracion);
        }
        else if (premio.tipo == Potenciador.Tipo.DoblePuntuacion)
        {
            progreso.ActivarDoble(premio.duracion);
        }
        else if (premio.tipo == Potenciador.Tipo.Congelacion)
        {
            generador.Congelar(premio.duracion);
        }

        Destroy(premio.gameObject);
    }

    private void LateUpdate()
    {
        MostrarTiempo(contadorEscudo, nave.TiempoEscudo);
        MostrarTiempo(contadorDoble, progreso.TiempoDoble);
        MostrarTiempo(contadorCongelacion, generador.TiempoCongelacion);
    }

    private void MostrarTiempo(TMP_Text contador, float segundos)
    {
        bool activo = segundos > 0f;
        contador.gameObject.SetActive(activo);
        if (activo)
        {
            int quedan = Mathf.CeilToInt(segundos);
            contador.SetText("{0} s", quedan);
        }
    }

    public void Terminar()
    {
        if (panel.activeSelf) return;

        int puntos = progreso.GetScore();
        if (puntos > record)
        {
            record = puntos;
            PlayerPrefs.SetInt(ClaveRecord, record);
            PlayerPrefs.Save();
        }

        titulo.text = "FIN DE PARTIDA";
        MostrarPanel(false);
        SavePoints(puntos);
    }

    public void Pausar()
    {
        if (panel.activeSelf) return;
        titulo.text = "PAUSA";
        MostrarPanel(true);
    }

    private void MostrarPanel(bool puedeContinuar)
    {
        Time.timeScale = 0f;
        arrastrando = false;

        resultado.text = progreso.GetScore() + " m";
        mejorMarca.text = "RÉCORD   " + record + " m";
        continuar.SetActive(puedeContinuar);
        hud.SetActive(false);
        panel.SetActive(true);
        AjustarVentana();
    }

    public void Continuar()
    {
        panel.SetActive(false);
        hud.SetActive(true);
        Time.timeScale = 1f;
    }

    public void Reiniciar()
    {
        SceneManager.LoadScene(gameObject.scene.name);
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }

    private void OnApplicationPause(bool pausa)
    {
        if (pausa) Pausar();
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    private void Update()
    {
        Vector2 pantalla = new Vector2(Screen.width, Screen.height);
        Rect segura = Screen.safeArea;
        if (pantalla.x <= 0 || pantalla.y <= 0) return;
        if (segura.width <= 0 || segura.height <= 0) return;

        // Evita que la cámara frontal o los bordes tapen los botones.
        if (area != segura || resolucion != pantalla)
        {
            area = segura;
            resolucion = pantalla;
            zonaSegura.anchorMin = area.min / pantalla;
            zonaSegura.anchorMax = area.max / pantalla;
        }

        if (panel.activeSelf && espacioVentana != zonaSegura.rect.size)
        {
            AjustarVentana();
        }
    }

    private void AjustarVentana()
    {
        espacioVentana = zonaSegura.rect.size;
        if (espacioVentana.x > espacioVentana.y)
        {
            ventana.constraintCount = 2;
        }
        else
        {
            ventana.constraintCount = 1;
        }

        RectTransform marco = ventana.GetComponent<RectTransform>();
        LayoutRebuilder.ForceRebuildLayoutImmediate(marco);
        float escalaX = espacioVentana.x / marco.rect.width;
        float escalaY = espacioVentana.y / marco.rect.height;
        float escala = Mathf.Min(escalaX, escalaY) * 0.86f;
        marco.localScale = Vector3.one * escala;
    }

    private async void SavePoints(int puntos)
    {
        if (GoogleAuthManager.Instance == null || !GoogleAuthManager.Instance.isSignedIn)
        {
            return;
        }

        try
        {
            bool record = await FirestoreManager.Instance.SaveScoreAsync("Spaceship", puntos);
        }
        catch (Exception e)
        {
            Debug.LogError("ERROR GUARDAR PUNTUACION SPACESHIP: " + e.Message);
        }
    }
}
