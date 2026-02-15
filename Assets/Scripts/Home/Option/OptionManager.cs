using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class OptionManager : MonoBehaviour
{
    public GameObject nameInput = default;
    public GameObject ditailFiled = default;

    public InputField inputField;
    public Text nameText;

    //エラー素材
    public GameObject ErrorObj;
    public Text ErrorText;


    SaveManager saveManager;
    PlayFabLogin playFabLogin;




    void Start()
    {
        saveManager = SaveManager.instance;
        playFabLogin = PlayFabLogin.instance;

        ditailFiled.SetActive(true);
    }

    //オプション画面リセット
    public void OnOption()
    {
        nameText.text = saveManager.GetOptionName();
        nameInput.SetActive(false);
        ditailFiled.SetActive(true);

    }
    //更新ボタン
    public void EndInputText()
    {
        //入力チェック

        //入力フォームが2文字以下なので、エラーを表示
        if (inputField.text.Length <= 2)
        {
            ErrorObj.SetActive(true);
            inputField.text = "";
            ErrorText.text = "名前は3文字以上で登録して下さい";
            return;
        }

        if (inputField.text.Length > 20)
        {
            ErrorObj.SetActive(true);
            inputField.text = "";
            ErrorText.text = "名前は20文字以下で登録して下さい";
            return;
        }



        //SetScores(gameManager.Quest, gameManager.Stage, score);
        nameText.text = inputField.text;
        Debug.Log(inputField.text);
        nameInput.SetActive(false);
        ditailFiled.SetActive(true);

        //ローカルの名前を保存
        saveManager.SetOptionName(inputField.text.ToString());
        //グローバルの名前を保存
        playFabLogin.SetPlayerDisplayName(inputField.text.ToString());

        inputField.text = "";
    }

    //エラーリセット
    public void ErrorReset()
    {
        ErrorObj.SetActive(false);

    }

    //編集ボタン
    public void OnOptionButton()
    {

//        nameText.text = saveManager.GetEditName();
        nameInput.SetActive(true);
        ditailFiled.SetActive(false);



    }

}
