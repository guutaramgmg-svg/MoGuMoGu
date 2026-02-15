using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GatyaManager : MonoBehaviour
{

    public int num;
    public Text GatyaText;
    SaveManager saveManager;
    public int gold;
    public GameObject PontManager;
    public GameObject SlotGrid;

    void Start()
    {
        saveManager = SaveManager.instance;
        PontManager.GetComponent<PointManager>().Show();

    }

    public void OnGot()
    {
        saveManager.SetGold(200);
        PontManager.GetComponent<PointManager>().Show();

    }

    public void OnGatyaButton()
    {
        gold = saveManager.GetGold();

        if (gold < 200 ) {
            GatyaText.text = "お金足りないよ";
            return;
        }
        else
        {
            saveManager.SetGold(-200);
        }

        Debug.Log("ガチャる");

        num = Random.Range(0, 1000); // 0~99
        Debug.Log(num);

        if (num < 300)
        {
            Debug.Log("ハズレ");
            GatyaText.text = num + ":ハズレ";

            SlotGrid.GetComponent<SlotGrid>().GetGatyaItem(6);

        }
        if (num >= 300 && num < 700)
        {
            Debug.Log("ノーマル");
            GatyaText.text = num + ":ノーマル";

            SlotGrid.GetComponent<SlotGrid>().GetGatyaItem(7);

        }
        if (num >= 700 && num < 900)
        {
            Debug.Log("レア");
            GatyaText.text = num + ":レア";

            SlotGrid.GetComponent<SlotGrid>().GetGatyaItem(8);

        }
        if (num >= 900 && num < 990)
        {
            Debug.Log("激レア");
            GatyaText.text = num + ":激レア";

            SlotGrid.GetComponent<SlotGrid>().GetGatyaItem(9);

        }
        if (num >= 990)
        {
            Debug.Log("レジェンド");
            GatyaText.text = num + ":レジェンド";

            SlotGrid.GetComponent<SlotGrid>().GetGatyaItem(10);


        }
        PontManager.GetComponent<PointManager>().Show();
    }

}
