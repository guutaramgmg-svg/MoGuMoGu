using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int test;
    
    // 現在のクエスト番号
    public int Quest;
    // 現在のステージ番号
    public int Stage;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    private void Start()
    {
        // 初期値設定
        Quest = 0;
        Stage = 0;
        test = 2;
    }

    // 現在のクエストとステージを表示
    public void QuestShow()
    {

        Debug.Log(Quest + "-" + Stage);
    }

}
