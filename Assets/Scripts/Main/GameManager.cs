using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int test;
    public int Quest;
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
        Quest = 0;
        Stage = 0;
        test = 2;
    }

    public void QuestShow()
    {
        Debug.Log(Quest + "-" + Stage);
    }




}
