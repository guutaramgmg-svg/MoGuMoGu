using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillScrollBar : MonoBehaviour
{

    public Image skillScrollBar;

    public float skillPoint;
    /*
    void Update()
    {
        skillScrollBar.fillAmount = skillPoint / 214f;
    }
    */

    public void Up(int point)
    {
        if(skillPoint <= 214f) {
            skillPoint = skillPoint + point;
            skillScrollBar.fillAmount = skillPoint / 214f;
        }
    }

    public void Down(int point)
    {
        if (skillPoint >= 0)
        {
            skillPoint = skillPoint - point;
            skillScrollBar.fillAmount = skillPoint / 214f;
        }


    }

    public bool MaxCheck()
    {

        if(skillPoint <= 214f)
        {
            return true;
        }
        return false;

    }

    public void Zero()
    {
        skillPoint = 0;
        skillScrollBar.fillAmount = skillPoint / 214f;

    }

}
