using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RankView : MonoBehaviour
{

    [SerializeField] Text RankText;
    [SerializeField] Text NameText;
    [SerializeField] Text ScoreText;



    public void SetRank()
    {
        RankText.text = "1";
        NameText.text = "モーティー";
        ScoreText.text = "1111";

    }

}
