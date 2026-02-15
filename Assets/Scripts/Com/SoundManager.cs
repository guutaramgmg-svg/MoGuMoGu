using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    // 音を鳴らす
    // ・AudioSource : スピーカー
    // ・AudioClip : CD/カセット

    // BGM
    [SerializeField] AudioSource audioSourceBGM = default;
    [SerializeField] AudioClip[] audioClips = default;

    //SE
    [SerializeField] AudioSource audioSourceSE = default;
    [SerializeField] AudioClip[] seClips = default;

    public enum BGM
    {
        Title,
        Main
    }

    public enum SE
    {
        Touch, //Ballに触れた時の音
        Destroy,//Ballが消える時の音
    }


    // シングルトンにしてやる
    //・ゲーム内にただ１つだけのもの

    public static SoundManager instance;
    
    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        PlayBGM(BGM.Main);
    }

    public void PlayBGM(BGM bgm)
    {
        audioSourceBGM.clip = audioClips[(int)bgm];
        audioSourceBGM.Play();
    }

    public void PlaySE(SE se)
    {
        audioSourceSE.PlayOneShot(seClips[(int)se]);
  　}
}
