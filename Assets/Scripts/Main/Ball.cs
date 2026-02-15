using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    public int id;
    [SerializeField] GameObject explosionPrefab = default;
    public void Explosion()
    {
        //爆破エフェクトを作成
        Destroy(gameObject);

        GameObject explosion = Instantiate(explosionPrefab, transform.position, transform.rotation);
        Destroy(explosion, 1.0f);
    }


    public bool IsBomb()
    {
        return id == -1;
    }
}
