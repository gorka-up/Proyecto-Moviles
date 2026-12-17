using Firebase.Auth;
using System;
using UnityEngine;

public class GoogleAuthManager : MonoBehaviour
{
    public static GoogleAuthManager Instance { get; private set; }

    private const string webClientId = "799372017613-77oep2b8hrl68i6fuh0eb6qjllcg6c21.apps.googleusercontent.com";

    public FirebaseUser user
    {
        get
        {
            if (FirebaseManager.Instance.isReady)
            {
                return FirebaseManager.Instance.auth.CurrentUser;
            }

            return null;
        }
    }

    public bool isSignedIn
    {
        get
        {
            if (user != null)
            {
                return true;
            }

            return false;

        }
    }

    public event Action onSessionChanged;
    private string lastUid;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Cada frame comprueba si ha cambiado la cuenta (entrar, salir o sesión recordada al abrir la app).
    private void Update()
    {
        string uid = user?.UserId;
        if (uid == lastUid) return;
        lastUid = uid;
        onSessionChanged?.Invoke();
    }

    //Inicio sessoin google
    public void SignInWithGoogle()
    {
        AarCall("startSignIn", true);
    }

    //inicio de sesion anonimo
    public async void SignInAnonymously()
    {
        try
        {
            await FirebaseManager.Instance.auth.SignInAnonymouslyAsync();
        }
        catch (Exception e)
        {
            Debug.LogError("ERROR: " + e.Message);
        }
    }

    //Cerrar sesion
    public void SignOut()
    {
        FirebaseManager.Instance.auth.SignOut();

        AarCall("clearCredentialState", false);
    }

    private void AarCall(string method, bool sendClientId)
    {
        try
        {
            using (var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = player.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var bridge = new AndroidJavaClass("com.euneiz.googlesignin.GoogleSignInBridge"))
            
            bridge.CallStatic("startSignIn", activity, webClientId);
        }
        catch (Exception e)
        {
            Debug.LogError("EEROR CON GOOGLE: " + e.Message);
        }
    }


    public async void OnGoogleSignInSuccess(string idToken)
    {
        try
        {
            Credential credential = GoogleAuthProvider.GetCredential(idToken, null);
            FirebaseUser user = await FirebaseManager.Instance.auth.SignInWithCredentialAsync(credential);

            Debug.Log("INICIANDO SESION CON: " + user.Email);
        }
        catch (Exception e)
        {
            Debug.LogError("ERROR AL INTENTAR INICIAR SESION GOOGLE: " + e.Message);
        }
    }

    //RESPUESTAS AAR
    public void OnGoogleSignInError(string message)
    {
        Debug.LogError("Error de Google: " + message);
    }

    public void OnGoogleSignInCancelled(string message)
    {
        Debug.Log("Inicio de sesión cancelado");
    }

    public void OnGoogleCredentialStateCleared(string message) { }
    public void OnGoogleCredentialStateClearError(string message)
    {
        Debug.LogWarning(message);
    }
}
