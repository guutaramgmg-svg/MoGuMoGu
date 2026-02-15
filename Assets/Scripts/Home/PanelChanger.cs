using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PanelChanger : MonoBehaviour
{
//    public GameObject StageSelectManager;
    public GameObject Menu;
    public GameObject Detail;
    public GameObject SlotGrid;
    public GameObject Error;

//    public GameObject Ranking;


    enum Panel
    {
        HOME,
        QUEST,
        EDIT,
        GATYA,
        OPTION,
        STAGE,
    }

//    Panel currentPanel;

    private void Awake()
    {
        Init();
    }

    void Init()
    {
        //HOME
        Detail.SetActive(false);
        Error.SetActive(false);

        transform.localPosition = new Vector2(0, 0);
        SlotGrid.GetComponent<SlotGrid>().ItemDetailOFF();
    }


    public void ConstData()
    {
        Menu.SetActive(true);
        Error.SetActive(false);
        SlotGrid.GetComponent<SlotGrid>().NormalMode();
        SlotGrid.GetComponent<SlotGrid>().ItemDetailOFF();

    }

    public void OnHomeButton()
    {
        Show(Panel.HOME);
    }

    public void OnQuestButton()
    {
        Show(Panel.QUEST);
    }
    public void OnEditButton()
    {
        Show(Panel.EDIT);
    }
    public void OnGatyaButton()
    {
        Show(Panel.GATYA);
    }

    public void OnOptionButton()
    {
        Show(Panel.OPTION);
    }
    public void OnStageButton()
    {

        Show(Panel.STAGE);
    }

    void Show(Panel panel)
    {
        Detail.SetActive(false);

        switch (panel)
        {
            case Panel.HOME:
                transform.localPosition = new Vector2(0, 0);
                ConstData();
                break;
            case Panel.QUEST:
                transform.localPosition = new Vector2(-1000, 0);
                ConstData();
                break;
            case Panel.EDIT:
                transform.localPosition = new Vector2(-2000, 0);
                ConstData();
                break;
            case Panel.GATYA:
                transform.localPosition = new Vector2(-3000, 0);
                ConstData();
                break;
            case Panel.OPTION:
                transform.localPosition = new Vector2(-4000, 0);
                ConstData();
                break;
            case Panel.STAGE:
                transform.localPosition = new Vector2(1000, 0);
                ConstData();
                break;
        }
    }
}
