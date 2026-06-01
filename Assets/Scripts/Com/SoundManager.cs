using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    // 音声
    // AudioSource : スピーカー
    // AudioClip   : CDや音声データ

    // BGM
    [SerializeField] AudioSource audioSourceBGM = default;
    [SerializeField] AudioClip[] audioClips = default;

    //SE (効果音)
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
        Destroy,//Ballを消した時の音
    }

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
        if(audioSourceBGM.clip == audioClips[(int)bgm])
        {
            return;
        }        
        audioSourceBGM.clip = audioClips[(int)bgm];
        audioSourceBGM.Play();
    }

    public void PlaySE(SE se)
    {
        audioSourceSE.PlayOneShot(seClips[(int)se]);
  }
}
