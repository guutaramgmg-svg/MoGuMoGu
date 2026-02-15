using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallGenerator : MonoBehaviour
{
    // Ballを生成
    // ・BallのPrefabを用意
    // ・Instantiateしてやる

    [SerializeField] GameObject ballPrefab = default;

    [SerializeField] Sprite[] ballSprites = default;


    [SerializeField] Sprite bombSprites = default;
    SaveManager saveManager;


    //partnerをボール0にセットする。
    public void SetPartnerSprite(Item item)
    {
        ballSprites[0] = item.MyItemImage;

    }



    public IEnumerator Spawns(int count, int bomb, Item item)
    {


        for (int i = 0; i < count; i++)
        {
            Vector2 pos = new Vector2(Random.Range(-0.2f, 0.2f), 8f);
            GameObject ball = Instantiate(ballPrefab, pos, Quaternion.identity);


            int ballID;

            if (item.MyItemNo == 0)
            {
                ballID = Random.Range(1, ballSprites.Length);
            }
            else
            {
                ballID = Random.Range(0, ballSprites.Length);
            }



            if (Random.Range(0, 100) < 3)
            {
                ballID = -1;
                ball.GetComponent<SpriteRenderer>().sprite = bombSprites;

            }
            else
            {
                ball.GetComponent<SpriteRenderer>().sprite = ballSprites[ballID];
            }

            ball.GetComponent<Ball>().id = ballID;
            yield return new WaitForSeconds(0.04f);
        }
    }
}
