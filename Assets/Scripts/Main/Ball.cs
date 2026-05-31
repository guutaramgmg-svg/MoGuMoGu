using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ボール情報を管理するクラス
/// </summary>
public class Ball : MonoBehaviour
{
    // ボールID
    // 通常ボール 0以上
    // ボムボール: -1
    public int id;

    // 爆発エフェクトプレハブ
    [SerializeField] GameObject explosionPrefab = default;

    /// <summary>
    /// ボールを削除し、爆発エフェクトを生成する
    /// </summary>
    public void Explosion()
    {
        // ボールを削除
        Destroy(gameObject);

        // 爆発エフェクトを生成
        GameObject explosion = Instantiate(explosionPrefab, transform.position, transform.rotation);

        // 1秒後にエフェクトを削除
        Destroy(explosion, 1.0f);
    }

    /// <summary>
    /// ボムボールかどうかを判定する
    /// </summary>
    /// <returns>true: ボムボール / false: 通常ボール</returns>
    public bool IsBomb()
    {
        return id == -1;
    }
}
