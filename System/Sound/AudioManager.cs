using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

[System.Serializable]
public class Sound
{
    public string name;
    public float volume;
    public AudioClip clip;
}

public enum PlayType { Once, Loop}
public enum SoundType { SFX, BGM}

public enum BGM { Battle, Map, Defeat, Main}


public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SetUp();
        }
        else
        {
            Destroy(gameObject);
        }


        //Play("MainTheme", PlayType.Loop);
    }
    public AudioList[] audioLists;

    public AudioList sfxList;
    public AudioList bgmList;

    public GameObject node;
    public int number;

    public Queue<AudioNode> nodes = new Queue<AudioNode>();

    List<AudioNode> OnNodes = new List<AudioNode> ();


    public AudioMixer mixer;

    public Slider masterSlider;
    public Slider sfxSlider;
    public Slider bgmSlider;

    public AudioMixerGroup sfxGroup;
    public AudioMixerGroup bgmGroup;

    public void AudioControl(int input)
    {
        float sound;
        switch (input)
        {
            case 0:
                sound = masterSlider.value;

                if (sound == 0)
                {
                    mixer.SetFloat("Master", -80f);
                }
                else
                {
                    mixer.SetFloat("Master", sound);
                }
                break;

            case 1:
                sound = sfxSlider.value;

                if (sound == 0)
                {
                    mixer.SetFloat("SFX", -80f);
                }
                else
                {
                    mixer.SetFloat("SFX", sound);
                }
                break;
            case 2:
                sound = bgmSlider.value;

                if (sound == 0)
                {
                    mixer.SetFloat("BGM", -80f);
                }
                else
                {
                    mixer.SetFloat("BGM", sound);
                }
                break;
        }
    }

    void SetVolume()
    {
        float savedMaster = PlayerPrefs.GetFloat("MasterVolume", 0.8f); // 기본값은 80%
        masterSlider.value = savedMaster;
        MasterControl(savedMaster);

        float savedSFX = PlayerPrefs.GetFloat("SFXVolume", 0.8f);
        sfxSlider.value = savedSFX;
        SFXControl(savedSFX);

        float savedBGM = PlayerPrefs.GetFloat("BGMVolume", 0.8f);
        bgmSlider.value = savedBGM;
        BGMControl(savedBGM);
    }

    public void MasterControl(float input)
    {
        float dB = Mathf.Log10(Mathf.Clamp(input, 0.0001f, 1f)) * 20f;
        mixer.SetFloat("Master", dB);
        PlayerPrefs.SetFloat("MasterVolume", input);
    }
    public void SFXControl(float input)
    {
        float dB = Mathf.Log10(Mathf.Clamp(input, 0.0001f, 1f)) * 20f;
        mixer.SetFloat("SFX", dB);
        PlayerPrefs.SetFloat("SFXVolume", input);
    }
    public void BGMControl(float input)
    {
        float dB = Mathf.Log10(Mathf.Clamp(input, 0.0001f, 1f)) * 20f;
        mixer.SetFloat("BGM", dB);
        PlayerPrefs.SetFloat("BGMVolume", input);
    }



    public void SetUp()
    {
        for (int i = 0; i < number; i++)
        {
            GameObject go = Instantiate(node);
            DontDestroyOnLoad(go);
            go.SetActive(false);
            AudioNode anode = go.GetComponent<AudioNode>();
            nodes.Enqueue(anode);
        }


        masterSlider.onValueChanged.AddListener(MasterControl);
        sfxSlider.onValueChanged.AddListener(SFXControl);
        bgmSlider.onValueChanged.AddListener(BGMControl);

        SetVolume();
    }

    public Sound Pop(string name)
    {
        foreach (var list in audioLists)
        {
            if (list.PopSound(name) != null)
            {
                return list.PopSound(name);
            }
        }
        return null;
    }



    public AudioNode Play(string name, PlayType type = PlayType.Once, bool fade = false, SoundType sType = SoundType.SFX)
    {

        AudioNode temp;

        if (nodes.Count > 0)
        {
            temp = nodes.Dequeue();
        }
        else
        {
            // 큐가 비었으면 새 오디오 노드 생성
            GameObject go = Instantiate(node);
            temp = go.GetComponent<AudioNode>();
        }

        OnNodes.Add(temp);
        if (sType == SoundType.SFX)
        {
            temp.SetUp(Pop(name), sfxGroup);
        }
        else
        {
            temp.SetUp(Pop(name), bgmGroup);
        }
        temp.Play(type, fade);

        return temp;
    }

    public void Stop(string name, bool fade = false)
    {
        for (int i = OnNodes.Count - 1; i >= 0; i--)
        {
            AudioNode node = OnNodes[i];
            if (node.name == name)
            {
                node.Stop(fade);
            }
        }
    }


    public void Push(AudioNode anode)
    {
        anode.gameObject.SetActive(false);
        OnNodes.Remove(anode);
        nodes.Enqueue(anode);
    }


    AudioNode bgmNode;
    AudioNode AlterNode;



    public void PlayTheme(int stageNumber, int stageType)
    {
        int temp = stageNumber;

        if (stageNumber == 2)
        {
            temp += 1;
        }

        if (stageNumber == 1)
        {
            temp += stageType;
        }
        
        SceneBackground("BattleTheme" + temp.ToString());
        
    }

    public void PlayMap(int stageNumber, int stageType)
    {
        int temp = stageNumber;

        if (stageNumber == 2)
        {
            temp += 1;
        }

        if (stageNumber == 1)
        {
            temp += stageType;
        }

        SceneBackground("MapTheme" + temp.ToString());
    }


    public void SceneBackground(string name)
    {
        isBgmStop = false;

        bgmNode?.Stop(true);

        AlterNode?.Stop(true);

        bgmNode = Play(name, PlayType.Loop, true, SoundType.BGM);
    }

    bool isBgmStop;

    public void BgmKeeping(string name)
    {
        bgmNode?.Stop(true);

        AlterNode?.Stop(true);

        AlterNode = Play(name, PlayType.Loop, true, SoundType.BGM);
        isBgmStop = true;
    }

    public void BgmBack()
    {
        AlterNode?.Stop();

        if (isBgmStop)
        {
            bgmNode.ResumeFromPause(true);
            isBgmStop=false;
        }

    }

    public void BgmPause()
    {
        bgmNode.Pause(true);
        isBgmStop = true;
    }
    
    
}
