using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class PointManager : MonoBehaviour
{
    public Text goldText;
    SaveManager saveManager;

    void Start()
    {
        saveManager = SaveManager.instance;
        goldText.text = saveManager.GetGold().ToString();
    }

    public void Show()
    {
        goldText.text = saveManager.GetGold().ToString();
    }
}