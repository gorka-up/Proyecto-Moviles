using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GestorMenu : MonoBehaviour
{
    [Header("Canvas")]
    [SerializeField] private GameObject loginCanvas;
    [SerializeField] private GameObject menuCanvas;
    [SerializeField] private GameObject scoreCanvas;

    [Header("LoginCanvas")]
    [SerializeField] private Button googleButton;
    [SerializeField] private Button anonimusButton;

    [Header("Menu_Canvas")]
    [SerializeField] private TMP_Text gmailTMP;
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private Button saveNameButton;

    [Header("ScoreCanvas")]
    [SerializeField] private TMP_Text scoreTMP;


    private void Start()
    {
        GoogleAuthManager.Instance.onSessionChanged += OnLogin;

        OnLogin();
    }

    private void OnDestroy()
    {
        if (GoogleAuthManager.Instance != null)
        {
            GoogleAuthManager.Instance.onSessionChanged -= OnLogin;
        }
    }

    private void Update()
    {
        bool ready = FirebaseManager.Instance.isReady;
        googleButton.interactable = ready;
        anonimusButton.interactable = ready;
    }


    private async void OnLogin()
    {
        if (GoogleAuthManager.Instance.isSignedIn)
        {
            ActiveMenuCanvas();
        }
        else
        {
            ActiveLoginCanvas();
        }

        if (!GoogleAuthManager.Instance.isSignedIn)
        {
            return;
        }


        bool anonimo = GoogleAuthManager.Instance.user.IsAnonymous;

        if (GoogleAuthManager.Instance.user.IsAnonymous)
        {
            nameInputField.interactable = false;
            saveNameButton.interactable = false;
            gmailTMP.text = "User";
            return;
        }

        nameInputField.interactable = true;
        saveNameButton.interactable = true;

        gmailTMP.text = GoogleAuthManager.Instance.user.Email;

        try
        {
            await FirestoreManager.Instance.LoadNameAsync();

            nameInputField.text = FirestoreManager.Instance.playerName;
        }
        catch (Exception e)
        {
            Debug.LogError("ERROR AL SACAR EL NOMBRE: " + e.Message);
        }
    }

    public async void SaveName()
    {
        try
        {
            await FirestoreManager.Instance.SaveNameAsync(nameInputField.text);
            if (this == null) return;
            nameInputField.text = FirestoreManager.Instance.playerName;
            Debug.Log("Nombre guardado");
        }
        catch (Exception e)
        {
            Debug.LogError("Error al guardar el nombre: " + e.Message);
        }
    }

    public void ActiveScoreCanvas()
    {
        menuCanvas.SetActive(false);
        scoreCanvas.SetActive(true);
        loginCanvas.SetActive(false);
        ShowScores("Spaceship");
    }

    public void ActiveMenuCanvas()
    {
        menuCanvas.SetActive(true);
        loginCanvas.SetActive(false);
        scoreCanvas.SetActive(false);
    }

    public void ActiveLoginCanvas()
    {
        menuCanvas.SetActive(false);
        loginCanvas.SetActive(true);
        scoreCanvas.SetActive(false);
    }

    public void Return()
    {
        scoreCanvas.SetActive(false);
        menuCanvas.SetActive(true);
    }

    public async void ShowScores(string game)
    {
        try
        {
            List<string> scores = await FirestoreManager.Instance.GetRankingAsync(game);

            if (this == null)
            {
                return;
            }

            if (scores.Count == 0)
            {
                scoreTMP.text = "NO HAY DATOS TODAVIA";
            }
            else
            {
                scoreTMP.text = string.Join("\n", scores);
            }
               
        }
        catch (Exception e)
        {
            if (this != null)
            {
                scoreTMP.text = "ERROR AL CARGAR: " + e.Message;
            }
        }
    }

    public void ScoreSpaceship()
    {
        ShowScores("Spaceship");
    }
    public void ScoreGPS()
    {
        ShowScores("GPS");
    }
    public void ScoreAR()
    {
        ShowScores("AR");
    }

    public void SignInGoogle()
    {
        GoogleAuthManager.Instance.SignInWithGoogle();
    }
    public void SignInAnonimus()
    {
        GoogleAuthManager.Instance.SignInAnonymously();
    }
    public void SignOut()
    {
        GoogleAuthManager.Instance.SignOut();
    }

    public void ARGame()
    {
        SceneManager.LoadScene("Minijuego_AR");
    }
    public void GPSGame()
    {
        SceneManager.LoadScene("Minijuego_GPS");
    }
    public void SpaceshipGame()
    {
        SceneManager.LoadScene("Minijuego_Normal");
    }
}