using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;



public class StageSelect: MonoBehaviour
{
    QuestManager qm;
    PanelChanger pc;

    GameObject HomeManager;
    GameObject PanelParent;

    public Text Stage_1_Score;
    public Text Stage_2_Score;
    public Text Stage_3_Score;
    
    private void Start()
    {
        HomeManager = GameObject.Find("HomeManager");
        qm = HomeManager.GetComponent<QuestManager>();

        PanelParent = GameObject.Find("PanelParent");
        pc = PanelParent.GetComponent<PanelChanger>();

    }

    public void On_Quest1_Button()
    {
        qm.Quest = 1;
        pc.OnStageButton();
        int one = SaveManager.instance.GetScore(SaveManager.QUEST.Q1_1);
        int two = SaveManager.instance.GetScore(SaveManager.QUEST.Q1_2);
        int three = SaveManager.instance.GetScore(SaveManager.QUEST.Q1_3);
        StageButtonOnText(one, two, three);
    }

    public void On_Quest2_Button()
    {
        qm.Quest = 2;
        pc.OnStageButton();
        int one = SaveManager.instance.GetScore(SaveManager.QUEST.Q2_1);
        int two = SaveManager.instance.GetScore(SaveManager.QUEST.Q2_2);
        int three = SaveManager.instance.GetScore(SaveManager.QUEST.Q2_3);
        StageButtonOnText(one, two, three);

    }

    public void On_Quest3_Button()
    {
        qm.Quest = 3;
        pc.OnStageButton();
        int one = SaveManager.instance.GetScore(SaveManager.QUEST.Q3_1);
        int two = SaveManager.instance.GetScore(SaveManager.QUEST.Q3_2);
        int three = SaveManager.instance.GetScore(SaveManager.QUEST.Q3_3);
        StageButtonOnText(one, two, three);
    }

    public void StageButtonOnText(int one,int two,int three)
    {
        Stage_1_Score.text = qm.Quest + "-1 scoreÅF" + one;
        Stage_2_Score.text = qm.Quest + "-2 scoreÅF" + two;
        Stage_3_Score.text = qm.Quest + "-3 scoreÅF" + three;
    }


    public void On_Stage1_Button()
    {
        qm.Stage = 1;
        qm.Show();
        qm.ShowDetail();
    }

    public void On_Stage2_Button()
    {
        qm.Stage = 2;
        qm.Show();
        qm.ShowDetail();
    }

    public void On_Stage3_Button()
    {
        qm.Stage = 3;
        qm.Show();
        qm.ShowDetail();
    }


}
