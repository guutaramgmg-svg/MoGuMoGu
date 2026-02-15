using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class QAManager : MonoBehaviour
{
    [SerializeField] Text ChanceScoreText = default;



    public int QaPura(int qa)
    {
        int sum = Random.Range(2, qa);
        int tmp1 = Random.Range(1,sum);
        int tmp2 = sum - tmp1;

        ChanceScoreText.text = tmp2 + "<size=100><color=#8ffce8> Å{ </color></size>" + tmp1;

        return sum;
    }

    public int QaMaina(int qa)
    {
        int sum = Random.Range(2, qa);
        int tmp1 = Random.Range(1, sum);
        int tmp2 = sum + tmp1;

        ChanceScoreText.text = tmp2 + "<size=100><color=#8F98FC> - </color></size>" + tmp1;

        return sum;
    }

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


        ChanceScoreText.text = (int)tmp2 + "<size=100><color=#8F98FC> Å~ </color></size>" + tmp1;

        return sum;

    }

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

        ChanceScoreText.text = tmp2 + "<size=100><color=#8F98FC> ÅÄ </color></size>" + tmp1;

        return sum;
    }

    /*
    public int QaWari(int qa)
    {
        int tmp = Random.Range(0, qa * 2);
        int tmp2 = qa % tmp;

        ChanceScoreText.text = tmp + "Å~" + tmp2;

        int sum = tmp * tmp2;

        return sum;

    }
*/







}
