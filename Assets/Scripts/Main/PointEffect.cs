using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PointEffect : MonoBehaviour
{
    // スコアに応じて表示内容を変更
    [SerializeField] Text text = default;
    public void Show(int score)
    {
        // スコアを文字列に変換して表示
        text.text = score.ToString();

        // 上へ移動する演出を開始
        StartCoroutine(MoveUp());
    }

    /// <summary>
    /// 上へ移動するコルーチン
    /// </summary>
    /// <returns></returns>
    IEnumerator MoveUp()
    {
        for (int i=0; i<20; i++)
        {
            yield return new WaitForSeconds(0.01f);
            transform.Translate(0, 0.1f, 0);
        }
        Destroy(gameObject, 0.2f);
    }

}
