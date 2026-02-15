using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class QuestManager : MonoBehaviour
{

    public int Quest;
    public int Stage;
    public Text DetailText;
    //·‚µ‘Ö‚¦‚½‚¢‰æ‘œ
    public Sprite DetailImage;


    public GameObject Detail;
    public GameObject BackGrand;
    //·‚µ‘Ö‚¦‘ÎÛ
    public Image test;

    // private Sprite [] DtailImageList;
    //     GameObject 
    GameManager gameManager;


    private void Start()
    {
        gameManager = GameManager.instance;
        test = BackGrand.GetComponent<Image>();
        test.sprite = DetailImage;
        Quest = 0;
        Stage = 0;
        Show();
    }

    public void Show()
    {
//        Debug.Log("Stage::" + Quest);
//        Debug.Log("SubStage::" + Stage);
    }

    public void ShowDetail()
    {
        Detail.SetActive(true);
        
        gameManager.Quest = Quest;
        gameManager.Stage = Stage;
        
        DetailText.text = Quest + "-" + Stage + "‚É’§í‚µ‚Ü‚·‚©H";
//        backGrand.sprite = DetailImage;
     //   DetailImage.sprite = DtailImageList[0];

        //debug—p
        gameManager.QuestShow();
    }

    public void OnStartButton()
    {
        //Main‚É‘JˆÚ
        Debug.Log("Main‚Ö‘JˆÚ");
        SceneManager.LoadScene("Main");
    }

}
