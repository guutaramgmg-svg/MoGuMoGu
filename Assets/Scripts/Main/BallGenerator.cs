using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ボールの生成を管理するクラス
/// </summary>
public class BallGenerator : MonoBehaviour
{
    // ボールのプレハブ
    [SerializeField] GameObject ballPrefab = default;

    // 通常ボールの画像一覧
    [SerializeField] Sprite[] ballSprites = default;

    // ボムボールの画像
    [SerializeField] Sprite bombSprites = default;

    SaveManager saveManager;

    /// <summary>
    /// プレイヤーの装備画像をボールID0に設定する
    /// </summary>
    /// <param name="item">装備中のアイテム</param>
    public void SetPartnerSprite(Item item)
    {
        ballSprites[0] = item.MyItemImage;

    }

    /// <summary>
    /// 指定数のボールを生成する
    /// </summary>
    /// <param name="count">生成数</param>
    /// <param name="bomb">ボム出現率（未使用）</param>
    /// <param name="item">装備中のアイテム</param>
    /// <returns></returns>
    public IEnumerator Spawns(int count, int bomb, Item item)
    {


        for (int i = 0; i < count; i++)
        {
            // ランダムな位置にボール生成
            Vector2 pos = new Vector2(Random.Range(-0.2f, 0.2f), 8f);
            GameObject ball = Instantiate(ballPrefab, pos, Quaternion.identity);
            
            int ballID;

            // 装備なしの場合はID0を除外
            if (item.MyItemNo == 0)
            {
                ballID = Random.Range(1, ballSprites.Length);
            }
            else
            {
                ballID = Random.Range(0, ballSprites.Length);
            }

            // 一定確率でボムボール生成
            if (Random.Range(0, 100) < 3)
            {
                ballID = -1;
                ball.GetComponent<SpriteRenderer>().sprite = bombSprites;
            }
            else
            {
                ball.GetComponent<SpriteRenderer>().sprite = ballSprites[ballID];
            }

            // ボールID設定
            ball.GetComponent<Ball>().id = ballID;

            // 少し感覚を空けて生成
            yield return new WaitForSeconds(0.04f);
        }
    }
}
