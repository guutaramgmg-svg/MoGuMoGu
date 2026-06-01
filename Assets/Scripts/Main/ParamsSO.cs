using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class ParamsSO : ScriptableObject
{
    [Header("初期ボール数")]
    public int initBallCount;
    [Header("ボール削除時の得点")]
    public int scorePoint;
    [Header("ボールの配置間隔")]
    public float ballDistance;
    [Header("Bombの影響範囲")]
    [Range(1, 10)]
    public float bombRange;
    [Header("sillの範囲")]
    [Range(1, 10)]
    public float skillRange;
    [Header("Bomb出現率")]
    public int bombProbability;

    // Resourcesフォルダ内のParamsSOのパス
    public const string PATH = "ParamsSO";

    // ParamsSOのインスタンス
    private static ParamsSO _entity;
    public static ParamsSO Entity
    {
        get
        {
            // 初回アクセス時にロードする
            if (_entity == null)
            {
                _entity = Resources.Load<ParamsSO>(PATH);

                // ロードできなかった場合はエラーログを表示
                if (_entity == null)
                {
                    Debug.LogError(PATH + " not found");
                }
            }

            return _entity;
        }
    }
}