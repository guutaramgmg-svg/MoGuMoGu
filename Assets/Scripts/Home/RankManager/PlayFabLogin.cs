using System.Text;
using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;
using UnityEngine.UI;


/// <summary>
/// PlayFabのログイン処理を行うクラス
/// </summary>
public class PlayFabLogin : MonoBehaviour
{
    //    public RankManager rankmanager;

    public static PlayFabLogin instance;

    //    const string STATISTICS_NAME = "Quest1";
    string STATISTICS_NAME = "Quest1";


    //アカウントを作成するか
    private bool _shouldCreateAccount;
    //ログイン時に使うID
    private string _customID;
    public int test;
    public GameObject rowPrefab;
    //    public GameObject rankData = default;
    public Transform rowsParent = default;
    public GameObject Rank;
    public Text RankDataQuestText;
    SaveManager saveManager;
    public string Tokumei = "匿名太郎";

    //=================================================================================
    //ログイン処理
    //=================================================================================
    private void Awake()
    {
        saveManager = SaveManager.instance;
        Login();
        //        Debug.Log(rowsParent);
        //        rowsParent = transform.Find("Canvas/PanelParent/Menu/Home/RankManager/RankData/RanksField"); 

        test = 1000;

        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }

        //      rankmanager.RankSet();
        Rank = GameObject.Find("RankData");
        rowsParent = Rank.transform.Find("RanksField");

    }

    public void Start()
    {
        //        Login();
        // GetLeaderboard();

    }

    public void Quest_1()
    {
        GetLeaderboard(1);
    }

    public void Quest_2()
    {
        GetLeaderboard(2);
    }



    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Quest_1();


        }
        if (Input.GetKeyDown(KeyCode.W))
        {
            Quest_2();

        }

        if (Input.GetKeyDown(KeyCode.A))
        {
            SubmitScore(1,5000);

        }


        if (Input.GetKeyDown(KeyCode.S))
        {
            Rank = GameObject.Find("RankData");
            rowsParent = Rank.transform.Find("RanksField");
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            GetLeaderboard(2);

            //            GetLeaderboard();
            // RequestLeaderBoard();        }
        }
    }


    #region ログイン
    //ログイン実行
    private void Login()
    {
        _customID = LoadCustomID();
        var request = new LoginWithCustomIDRequest { CustomId = _customID, CreateAccount = _shouldCreateAccount };
        PlayFabClientAPI.LoginWithCustomID(request, OnLoginSuccess, OnLoginFailure);
    }

    //ログイン成功
    private void OnLoginSuccess(LoginResult result)
    {
        //アカウントを作成しようとしたのに、IDが既に使われていて、出来なかった場合
        if (_shouldCreateAccount && !result.NewlyCreated)
        {
            Debug.LogWarning($"CustomId : {_customID} は既に使われています。");
            Login();//ログインしなおし
            return;
        }

        //アカウント作成時にIDを保存
        if (result.NewlyCreated)
        {
            SetPlayerDisplayName(Tokumei);
            saveManager.SetOptionName(Tokumei);
            SaveCustomID();
        }
        Debug.Log($"PlayFabのログインに成功\nPlayFabId : {result.PlayFabId}, CustomId : {_customID}\nアカウントを作成したか : {result.NewlyCreated}");
    }

    //ログイン失敗
    private void OnLoginFailure(PlayFabError error)
    {
        Debug.LogError($"PlayFabのログインに失敗\n{error.GenerateErrorReport()}");
    }

    //=================================================================================
    //カスタムIDの取得
    //=================================================================================

    //IDを保存する時のKEY
    private static readonly string CUSTOM_ID_SAVE_KEY = "CUSTOM_ID_SAVE_KEY";

    //IDを取得
    private string LoadCustomID()
    {
        //IDを取得
        string id = PlayerPrefs.GetString(CUSTOM_ID_SAVE_KEY);

        //保存されていなければ新規生成
        _shouldCreateAccount = string.IsNullOrEmpty(id);
        return _shouldCreateAccount ? GenerateCustomID() : id;
    }

    //IDの保存
    private void SaveCustomID()
    {
        PlayerPrefs.SetString(CUSTOM_ID_SAVE_KEY, _customID);
    }

    //=================================================================================
    //カスタムIDの生成
    //=================================================================================

    //IDに使用する文字
    private static readonly string ID_CHARACTERS = "0123456789abcdefghijklmnopqrstuvwxyz";

    //IDを生成する
    private string GenerateCustomID()
    {
        int idLength = 32;//IDの長さ
        StringBuilder stringBuilder = new StringBuilder(idLength);
        var random = new System.Random();

        //ランダムにIDを生成
        for (int i = 0; i < idLength; i++)
        {
            stringBuilder.Append(ID_CHARACTERS[random.Next(ID_CHARACTERS.Length)]);
        }

        return stringBuilder.ToString();
    }

    #endregion ログイン


    //送信処理
    public void SubmitScore(int quest, int playerScore)
    {
        switch (quest)
        {
            case 1:
                STATISTICS_NAME = "Quest1";
                break;
            case 2:
                STATISTICS_NAME = "Quest2";
                break;
        }

        PlayFabClientAPI.UpdatePlayerStatistics(
            new UpdatePlayerStatisticsRequest
            {
                Statistics = new List<StatisticUpdate>()
                {
                    new StatisticUpdate
                    {
                        StatisticName = STATISTICS_NAME,
                        Value = playerScore
                    }
                }
            },
            result =>
            {
                Debug.Log("スコア送信 " + STATISTICS_NAME + "__playerScore: " + playerScore);
            },
            error =>
            {
                Debug.Log(error.GenerateErrorReport());
            }
            );
    }

    void OnError(PlayFabError error)
    {
        Debug.Log("失敗");
    }

    //Playerネームを設定
    public void SetPlayerDisplayName(string displayName)
    {
        Debug.Log(displayName);

        PlayFabClientAPI.UpdateUserTitleDisplayName(
            new UpdateUserTitleDisplayNameRequest
            {
                DisplayName = displayName
            },
            result =>
            {
                Debug.Log("名前変更できました");
            },
            error =>
            {
                Debug.LogError(error.GenerateErrorReport());
            }
        );
    }

    #region 保留

    /// <summary>
    /// ランキング(リーダーボード)を取得
    /// </summary>
    public void GetLeaderboard(int quest)
    {
        Rank = GameObject.Find("RankData");
        rowsParent = Rank.transform.Find("RanksField");
        RankDataQuestText = GameObject.Find("RankDataQuestText").GetComponent<Text>();

        switch (quest)
        {
            case 1:
                STATISTICS_NAME = "Quest1";
                break;
            case 2:
                STATISTICS_NAME = "Quest2";
                break;
        }

        RankDataQuestText.text = STATISTICS_NAME;

        //GetLeaderboardRequestのインスタンスを生成
        var request = new GetLeaderboardRequest
        {
            StatisticName = STATISTICS_NAME, //ランキング名(統計情報名)
            StartPosition = 0,                 //何位以降のランキングを取得するか
            MaxResultsCount = 10                  //ランキングデータを何件取得するか(最大100)
        };

        //ランキング(リーダーボード)を取得
        Debug.Log($"ランキング(リーダーボード)の取得開始");
        PlayFabClientAPI.GetLeaderboard(request, OnGetLeaderboardSuccess, OnGetLeaderboardFailure);
    }

    //ランキング(リーダーボード)の取得成功
    public void OnGetLeaderboardSuccess(GetLeaderboardResult result)
    {
        Debug.Log($"ランキング(リーダーボード)の取得に成功しました");

        foreach (Transform item in rowsParent)
        {
            Destroy(item.gameObject);
        }


        //result.Leaderboardに各順位の情報(PlayerLeaderboardEntry)が入っている
        //_rankingText.text = "";
        foreach (var entry in result.Leaderboard)
        {
            GameObject newGo = Instantiate(rowPrefab, rowsParent);
            Text[] texts = newGo.GetComponentsInChildren<Text>();
            texts[0].text = (entry.Position + 1).ToString();
            texts[1].text = entry.DisplayName;
            texts[2].text = entry.StatValue.ToString();

            //_rankingText.text += $"\n順位 : {entry.Position}, スコア : {entry.StatValue}, 名前 : {entry.DisplayName}, ID : {entry.PlayFabId}";
            Debug.Log(entry.Position);
        }
    }

    //ランキング(リーダーボード)の取得失敗
    private void OnGetLeaderboardFailure(PlayFabError error)
    {
        Debug.LogError($"ランキング(リーダーボード)の取得に失敗しました\n{error.GenerateErrorReport()}");
    }

    #endregion 保留

}

