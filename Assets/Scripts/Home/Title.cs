using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Title : MonoBehaviour
{

    private void Start()
    {
        SoundManager.instance.PlayBGM(SoundManager.BGM.Title);
    } 

    public void OnStartButton()
    {
        //Main‚É‘JˆÚ
        Debug.Log("Main‚Ö‘JˆÚ");
        SceneManager.LoadScene("Main");
    }
    
}