using CesiumForUnity;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GPSGameManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CesiumGeoreference georeference;
    [SerializeField] private CesiumGlobeAnchor player;
    [SerializeField] private Transform tileParent;
    [SerializeField] private GameObject tilePrefab;
    [SerializeField] private TMP_Text countdownText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text warningText;

    [Header("Settings")]
    [SerializeField] private float height = 550f;
    [SerializeField] private float tileSize = 20f;
    [SerializeField] private float roundTime = 3600;

    private Dictionary<string, GameObject> tileList = new Dictionary<string, GameObject>();

    private bool position;
    private float timer;

    //iniciamos los servicios de ubiacion y pedimos permiso sapra la misma
    private IEnumerator Start()
    {
        warningText.gameObject.SetActive(true);

        //Pedimos permiso de ubicacion
        if (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.FineLocation))
        {
            UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.FineLocation);

            float timeout = 0f;
            while (!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.FineLocation) && timeout < 20f)
            {
                timeout += Time.deltaTime;
                yield return null;
            }
        }

        if (!Input.location.isEnabledByUser)
        {
            warningText.text = "ACTIVAR LA UBICACION";
            yield break;
        }

        //Iniciamos el gps
        Input.location.Start(5f, 2f);
        warningText.text = "Conecting...";

        int segundos = 0;
        while (Input.location.status == LocationServiceStatus.Initializing && segundos < 30)
        {
            segundos++;
            yield return new WaitForSeconds(1f);
        }

        if (Input.location.status != LocationServiceStatus.Running)
        {
            warningText.text = "ERROR AL CONECTAR SERVICIO GPS";
            Debug.LogError("ERROR: EL SERVICIO GPS NO SE HA EJECUTADO");
            yield break;
        }

        double oldLat = 0;
        double oldLong = 0;

        warningText.gameObject.SetActive(false);

        //Empezamos a leer posicion y empezamos el juego
        while (true)
        {
            LocationInfo data = Input.location.lastData;
            if (data.latitude != oldLat || data.longitude != oldLong)
            {
                oldLat = data.latitude;
                oldLong = data.longitude;
                MovePlayer(data.latitude, data.longitude);
            }
            yield return new WaitForSeconds(1f);
        }
    }

    //mostramos la puntuacion y el tiempo retsante
    private void Update()
    {
        scoreText.text = "SCORE: " + tileList.Count;

        if (!position)
        {
            return;
        }

        timer += Time.deltaTime;

        float timeLeft = roundTime - timer;
        int min = (int)(timeLeft / 60);
        int seg = (int)(timeLeft % 60);

        countdownText.text = $"{min:00}:{seg:00}";

        //cuando se llegua al limite de tiempo se reinicia
        if (timer >= roundTime)
        {
            timer = 0;
            SaveScore();
            DeleteTiles();
        }
    }

    private void MovePlayer(double newLat, double newLong)
    {
        //centramos el mapa en el player la primera vez que registramos posicioon
        if (!position)
        {
            georeference.SetOriginLongitudeLatitudeHeight(newLong, newLat, height);
            position = true;
        }

        player.longitudeLatitudeHeight = new double3(newLong, newLat, height);

        //creo tiles alrededir del player
        Vector3 pos = player.transform.position;

        int fila = Mathf.FloorToInt(pos.z / tileSize);
        int columna = Mathf.FloorToInt(pos.x / tileSize);

        for (int f = fila - 1; f <= fila + 1; f++)
        {
            for (int c = columna - 1; c <= columna + 1; c++)
            {
                CreateTile(f, c);
            }
        }
    }

    private void CreateTile(int fila, int columna)
    {
        string id = fila + "_" + columna;

        if (tileList.ContainsKey(id))
        {
            return;
        }

        //colocamos la casilla en el centro
        float x = (columna + 0.5f) * tileSize;
        float z = (fila + 0.5f) * tileSize;
        float y = player.transform.position.y - 0.5f;

        GameObject tile = Instantiate(tilePrefab, new Vector3(x, y, z), Quaternion.identity, tileParent);

        tileList[id] = tile;
    }

    private void DeleteTiles()
    {
        foreach (GameObject casilla in tileList.Values)
        {
            Destroy(casilla);
        }
        tileList.Clear();
    }

    private async void SaveScore()
    {
        int score = tileList.Count;

        if (score == 0 || !GoogleAuthManager.Instance.isSignedIn)
        {
            return;
        }

        try
        {
            await FirestoreManager.Instance.SaveScoreAsync("GPS", score);
        }
        catch (System.Exception e)
        {
            Debug.LogError("ERROR AL SUBIR LA PUNTUACIÓN GPS: " + e.Message);
        }
    }

    public void Return()
    {
        SaveScore();
        Input.location.Stop();
        SceneManager.LoadScene("MenuPrincipal");
    }
}
