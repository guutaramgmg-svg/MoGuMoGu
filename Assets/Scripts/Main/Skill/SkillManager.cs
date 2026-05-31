using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    //�r��
    //[SerializeField] GameObject SKballPrefab = default;

    public int SkNo;
    public int bonus;
    public GameObject obj;
    public Transform tran;
    public GameSystem gameSystem;


 //   int[] SK01_RN01 = default;


    #region SK01
    public GameObject SK01_BG;

    #endregion SK01
    void Start()
    {
        SK01_BG.SetActive(false);
    }
    //�X�L�����J�n����
    public void SkillStart(int skillNo)
    {
//        SkNo = skillNo;
        Debug.Log("skill�X�^�[�g");
        StartCoroutine(SkillBegin(skillNo));
    }

    IEnumerator SkillBegin(int skillNo)
    {
        int bonusPoint = 0;

        yield return new WaitForSeconds(5);

        Instantiate(obj, tran);



        if (skillNo == 1)
        {
            SK01_BG.SetActive(true);
            //��������X�L���X�^�[�g
            int[] SK01 = new int[8];
            for (int i = 0; i < 8; i++)
            {
                SK01[i] = Random.Range(0, 20);

                Debug.Log(i + ":::::: " + SK01[i]);
            }

            yield return new WaitForSeconds(1);

 //           Vector2 pos = new Vector2(Random.Range(-0.2f, 0.2f), 8f);
//            GameObject SKball = Instantiate(SKballPrefab, pos, Quaternion.identity);

            


            yield return new WaitForSeconds(1);





            bonusPoint = 1;

        }



        yield return new WaitForSeconds(10);

        SkillEnd(bonusPoint, skillNo);
    }

    public void SkillEnd(int bonus,int skillNo)
    {
        gameSystem.SkillEnd(bonus);

        SK01_BG.SetActive(false);

       



    }
}
