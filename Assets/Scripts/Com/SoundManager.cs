using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    // ����炷
    // �EAudioSource : �X�s�[�J�[
    // �EAudioClip : CD/�J�Z�b�g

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
        Touch, //Ball�ɐG�ꂽ���̉�
        Destroy,//Ball�������鎞�̉�
    }


    // �V���O���g���ɂ��Ă��
    //�E�Q�[�����ɂ����P�����̂���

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
