using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class QAManager : MonoBehaviour
{
    // 問題文を表示するテキスト
    [SerializeField] Text ChanceScoreText = default;
    
    /// <summary>
    /// 足し算問題
    /// </summary>
    /// <param name="qa">難易度</param>
    /// <returns></returns>
    public int QaPura(int qa)
    {
        int sum = Random.Range(2, qa);
        int tmp1 = Random.Range(1,sum);
        int tmp2 = sum - tmp1;

        ChanceScoreText.text = tmp2 + "<size=100><color=#8ffce8> + </color></size>" + tmp1;

        return sum;
    }

    /// <summary>
    /// 引き算問題
    /// </summary>
    /// <param name="qa">難易度</param>
    /// <returns></returns>
    public int QaMaina(int qa)
    {
        int sum = Random.Range(2, qa);
        int tmp1 = Random.Range(1, sum);
        int tmp2 = sum + tmp1;

        ChanceScoreText.text = tmp2 + "<size=100><color=#8F98FC> - </color></size>" + tmp1;

        return sum;
    }

    /// <summary>
    /// 掛け算問題
    /// </summary>
    /// <param name="qa">難易度</param>
    /// <returns></returns>
    public int QaKake(int qa)
    {
        int sum = Random.Range(2, qa);
        double tmp1;
        double tmp2;
        do
        {
            tmp1 = Random.Range(1, sum);
            tmp2 = sum / tmp1;
        } while ((tmp2 - (int)tmp2) != 0);


        ChanceScoreText.text = (int)tmp2 + "<size=100><color=#8F98FC> x </color></size>" + tmp1;

        return sum;

    }

    /// <summary>
    /// 割り算の場合
    /// </summary>
    /// <param name="qa">難易度</param>
    /// <returns></returns>
    public int QaWaru(int qa)
    {
        int sum = Random.Range(2, qa);
        double tmp1;
        double tmp2;
        
        do
        {
            tmp1 = Random.Range(1, sum);
            tmp2 = sum * tmp1;
        } while ((tmp2 - (int)tmp2) != 0);

        ChanceScoreText.text = tmp2 + "<size=100><color=#8F98FC> ÷ </color></size>" + tmp1;

        return sum;
    }

}
