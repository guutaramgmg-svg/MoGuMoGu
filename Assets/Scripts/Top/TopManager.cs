using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TopManager : MonoBehaviour
{

    public void OnStartButton()
    {

        SceneManager.LoadScene("Home");

    }
}
