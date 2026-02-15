using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RankController : MonoBehaviour
{

    RankView view;
    public RankModel model;

    private void Awake()
    {
        view = GetComponent<RankView>();
    }

    public void Init()
    {
        view.SetRank();
    }

}
