using System.Text;
using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;
using UnityEngine.UI;


/// <summary>
/// PlayFab�̃��O�C���������s���N���X
/// </summary>
public class PlayFabLogin : MonoBehaviour
{
    //    public RankManager rankmanager;

    public static PlayFabLogin instance;

    //    const string STATISTICS_NAME = "Quest1";
    string STATISTICS_NAME = "Quest1";


    //�A�J�E���g���쐬���邩
    private bool _shouldCreateAccount;
    //���O�C�����Ɏg��ID
    private string _customID;
    public int test;
    public GameObject rowPrefab;
    //    public GameObject rankData = default;
    public Transform rowsParent = default;
    public GameObject Rank;
    public Text RankDataQuestText;
    SaveManager saveManager;
    public string Tokumei = "�������Y";

    //=================================================================================
    //���O�C������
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


    #region ���O�C��
    //���O�C�����s
    private void Login()
    {
        _customID = LoadCustomID();
        var request = new LoginWithCustomIDRequest { CustomId = _customID, CreateAccount = _shouldCreateAccount };
        PlayFabClientAPI.LoginWithCustomID(request, OnLoginSuccess, OnLoginFailure);
    }

    //���O�C������
    private void OnLoginSuccess(LoginResult result)
    {
        //�A�J�E���g���쐬���悤�Ƃ����̂ɁAID�����Ɏg���Ă��āA�o���Ȃ������ꍇ
        if (_shouldCreateAccount && !result.NewlyCreated)
        {
            Debug.LogWarning($"CustomId : {_customID} �͊��Ɏg���Ă��܂��B");
            Login();//���O�C�����Ȃ���
            return;
        }

        //�A�J�E���g�쐬����ID��ۑ�
        if (result.NewlyCreated)
        {
            SetPlayerDisplayName(Tokumei);
            saveManager.SetOptionName(Tokumei);
            SaveCustomID();
        }
        Debug.Log($"PlayFab�̃��O�C���ɐ���\nPlayFabId : {result.PlayFabId}, CustomId : {_customID}\n�A�J�E���g���쐬������ : {result.NewlyCreated}");
    }

    //���O�C�����s
    private void OnLoginFailure(PlayFabError error)
    {
        Debug.LogError($"PlayFab�̃��O�C���Ɏ��s\n{error.GenerateErrorReport()}");
    }

    //=================================================================================
    //�J�X�^��ID�̎擾
    //=================================================================================

    //ID��ۑ����鎞��KEY
    private static readonly string CUSTOM_ID_SAVE_KEY = "CUSTOM_ID_SAVE_KEY";

    //ID���擾
    private string LoadCustomID()
    {
        //ID���擾
        string id = PlayerPrefs.GetString(CUSTOM_ID_SAVE_KEY);

        //�ۑ�����Ă��Ȃ���ΐV�K����
        _shouldCreateAccount = string.IsNullOrEmpty(id);
        return _shouldCreateAccount ? GenerateCustomID() : id;
    }

    //ID�̕ۑ�
    private void SaveCustomID()
    {
        PlayerPrefs.SetString(CUSTOM_ID_SAVE_KEY, _customID);
    }

    //=================================================================================
    //�J�X�^��ID�̐���
    //=================================================================================

    //ID�Ɏg�p���镶��
    private static readonly string ID_CHARACTERS = "0123456789abcdefghijklmnopqrstuvwxyz";

    //ID�𐶐�����
    private string GenerateCustomID()
    {
        int idLength = 32;//ID�̒���
        StringBuilder stringBuilder = new StringBuilder(idLength);
        var random = new System.Random();

        //�����_����ID�𐶐�
        for (int i = 0; i < idLength; i++)
        {
            stringBuilder.Append(ID_CHARACTERS[random.Next(ID_CHARACTERS.Length)]);
        }

        return stringBuilder.ToString();
    }

    #endregion ���O�C��


    //���M����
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
                Debug.Log("�X�R�A���M " + STATISTICS_NAME + "__playerScore: " + playerScore);
            },
            error =>
            {
                Debug.Log(error.GenerateErrorReport());
            }
            );
    }

    void OnError(PlayFabError error)
    {
        Debug.Log("���s");
    }

    //Player�l�[����ݒ�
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
                Debug.Log("���O�ύX�ł��܂���");
            },
            error =>
            {
                Debug.LogError(error.GenerateErrorReport());
            }
        );
    }

    #region �ۗ�

    /// <summary>
    /// �����L���O(���[�_�[�{�[�h)���擾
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

        //GetLeaderboardRequest�̃C���X�^���X�𐶐�
        var request = new GetLeaderboardRequest
        {
            StatisticName = STATISTICS_NAME, //�����L���O��(���v���)
            StartPosition = 0,                 //���ʈȍ~�̃����L���O���擾���邩
            MaxResultsCount = 10                  //�����L���O�f�[�^�������擾���邩(�ő�100)
        };

        //�����L���O(���[�_�[�{�[�h)���擾
        PlayFabClientAPI.GetLeaderboard(request, OnGetLeaderboardSuccess, OnGetLeaderboardFailure);
    }

    //�����L���O(���[�_�[�{�[�h)�̎擾����
    public void OnGetLeaderboardSuccess(GetLeaderboardResult result)
    {

        foreach (Transform item in rowsParent)
        {
            Destroy(item.gameObject);
        }


        //result.Leaderboard�Ɋe���ʂ̏��(PlayerLeaderboardEntry)�������Ă���
        //_rankingText.text = "";
        foreach (var entry in result.Leaderboard)
        {
            GameObject newGo = Instantiate(rowPrefab, rowsParent);
            Text[] texts = newGo.GetComponentsInChildren<Text>();
            texts[0].text = (entry.Position + 1).ToString();
            texts[1].text = entry.DisplayName;
            texts[2].text = entry.StatValue.ToString();

            //_rankingText.text += $"\n���� : {entry.Position}, �X�R�A : {entry.StatValue}, ���O : {entry.DisplayName}, ID : {entry.PlayFabId}";
            Debug.Log(entry.Position);
        }
    }

    //�����L���O(���[�_�[�{�[�h)�̎擾���s
    private void OnGetLeaderboardFailure(PlayFabError error)
    {
        //Debug.LogError($"�����L���O(���[�_�[�{�[�h)�̎擾�Ɏ��s���܂���\n{error.GenerateErrorReport()}");
    }

    #endregion �ۗ�

}

