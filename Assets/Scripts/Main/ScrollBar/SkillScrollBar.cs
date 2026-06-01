using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillScrollBar : MonoBehaviour
{
    // スキルゲージのImage
    public Image skillScrollBar;

    // 現在のスキルポイント
    public float skillPoint;

    /// <summary>
    /// スキルポイント増加
    /// </summary>
    /// <param name="point"></param>
    public void Up(int point)
    {
        if(skillPoint <= 214f) {
            skillPoint = skillPoint + point;
            skillScrollBar.fillAmount = skillPoint / 214f;
        }
    }

    /// <summary>
    /// スキルポイント減少
    /// </summary>
    /// <param name="point"></param>
    public void Down(int point)
    {
        if (skillPoint >= 0)
        {
            skillPoint = skillPoint - point;
            skillScrollBar.fillAmount = skillPoint / 214f;
        }

    }
    
    /// <summary>
    /// 最大値に達しているか確認 
    /// </summary>
    /// <returns></returns>
    public bool MaxCheck()
    {

        if(skillPoint <= 214f)
        {
            return true;
        }
        return false;

    }

    /// <summary>
    /// スキルゲージゼロにする
    /// </summary>
    public void Zero()
    {
        skillPoint = 0;
        skillScrollBar.fillAmount = skillPoint / 214f;

    }

}
