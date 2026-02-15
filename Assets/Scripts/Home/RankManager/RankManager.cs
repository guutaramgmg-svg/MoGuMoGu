//using PlayFab;
//using PlayFab.ClientModels;



using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RankManager : MonoBehaviour
{
    PlayFabLogin playFabLogin;


    void Start()
    {
        playFabLogin = PlayFabLogin.instance;

    }

    public void Quest_1()
    {
        playFabLogin.GetLeaderboard(1);
    }

    public void Quest_2()
    {
        playFabLogin.GetLeaderboard(2);
    }

}
