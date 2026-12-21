using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using System;
using UnityEngine;

public class FirebaseManager : MonoBehaviour
{
    public static FirebaseManager Instance { get; set; }

    public bool isReady { get; set; }
    public FirebaseAuth auth { get; set; }
    public FirebaseFirestore dataBase { get; set; }

    private string error;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private async void Start()
    {
        try
        {
            //Intento inicar el servicio
            DependencyStatus status = await FirebaseApp.CheckAndFixDependenciesAsync();

            if (status != DependencyStatus.Available)
            {
                error = status.ToString();
                Debug.LogError("No se ha iniciado el servicio de Firebase: \n" + error);
                return;
            }

            auth = FirebaseAuth.DefaultInstance;
            dataBase = FirebaseFirestore.DefaultInstance;
            isReady = true;
        }
        catch (Exception e)
        {
            error = e.Message;
            Debug.LogError(error);
        }
    }
}
