using Firebase.Firestore;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class FirestoreManager : MonoBehaviour
{
    public static FirestoreManager Instance { get; set; }

    public string playerName { get; set; }

    private string defaultName = "User";

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    //Pedir nombre
    public async Task LoadNameAsync()
    {
        var playerData = FirebaseManager.Instance.dataBase.Collection("players").Document(GoogleAuthManager.Instance.user.UserId);
        DocumentSnapshot downloadInfo = await playerData.GetSnapshotAsync(Source.Server);

        if (downloadInfo.Exists && downloadInfo.ContainsField("name"))
        {
            playerName = downloadInfo.GetValue<string>("name");

        }
        else
        {
            playerName = defaultName;
        }
    }

    //Guardar nombre 
    public async Task SaveNameAsync(string name)
    {
        name = name.Trim();

        if (name == "")
        {
            name = defaultName;
        }
        if (name.Length > 30)
        {
            name = name.Substring(0, 30);
        }

        var data = new Dictionary<string, object>
        {
            { "name", name }
        };

        var playerData = FirebaseManager.Instance.dataBase.Collection("players").Document(GoogleAuthManager.Instance.user.UserId);
        await playerData.SetAsync(data, SetOptions.MergeAll);

        playerName = name;
    }

    //guarda la puntuacion si es tu bestscore
    public async Task<bool> SaveScoreAsync(string game, long score, bool lowerIsBetter = false)
    {
        var playerData = FirebaseManager.Instance.dataBase.Collection("ranking").Document(game).Collection("scores").Document(GoogleAuthManager.Instance.user.UserId);

        DocumentSnapshot downloadInfo = await playerData.GetSnapshotAsync(Source.Server);

        if (downloadInfo.Exists && downloadInfo.ContainsField("score"))
        {
            long oldScore = downloadInfo.GetValue<long>("score");

            if (score <= oldScore)
            {
                return false;
            }
        }

        var data = new Dictionary<string, object>
        {
            { "name", playerName },
            { "score", score }
        };

        await playerData.SetAsync(data, SetOptions.MergeAll);
        return true;
    }

    //Decuelve la data de scores ordenada
    public async Task<List<string>> GetRankingAsync(string game, bool lowerIsBetter = false)
    {
        CollectionReference scores = FirebaseManager.Instance.dataBase.Collection("ranking").Document(game).Collection("scores");

        Query query = scores.OrderByDescending("score");

        QuerySnapshot downloadInfo = await query.Limit(10).GetSnapshotAsync(Source.Server);

        var lines = new List<string>();
        int position = 1;

        foreach (DocumentSnapshot info in downloadInfo.Documents)
        {
            string name = info.GetValue<string>("name");
            long score = info.GetValue<long>("score");

            lines.Add($"{position} - {name} — {score}");

            position++;
        }
        return lines;
    }
}
