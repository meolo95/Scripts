using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioNode : MonoBehaviour
{
    public AudioSource source;
    public new string name;
    Sound tempSound;

    public void SetUp(Sound sound, AudioMixerGroup group)
    {
        //source.pitch = 1.0f;
        tempSound = sound;
        source.clip = sound.clip;
        source.volume = sound.volume;
        source.outputAudioMixerGroup = group;
        name = sound.name;
    }

    public void Play(PlayType type = PlayType.Once, bool fade = false)
    {
        if (fade)
        {
            source.volume = 0;
            source.DOFade(tempSound.volume, 0.5f);
        }

        if (type == PlayType.Loop)
        {
            source.loop = true;
            gameObject.SetActive(true);
        }
        else
        {
            source.loop = false;
            gameObject.SetActive(true);
            StartCoroutine(Push(source.clip.length));
        }
    }

    IEnumerator Push(float time)
    {
        yield return new WaitForSecondsRealtime(time);
        Stop();
    }

    Sequence sequence;
    public void Stop(bool fade = false)
    {
        StopAllCoroutines();

        if (fade)
        {
            if (sequence != null)
            {
                if (sequence.IsPlaying())
                {
                    sequence.Kill();
                }
            }

            sequence = DOTween.Sequence();
            sequence.Append(source.DOFade(0f, 0.5f));
            sequence.AppendCallback(() => source.Stop());
            sequence.AppendCallback(() => AudioManager.Instance.Push(this));
        }
        else
        {
            source.Stop();
            AudioManager.Instance.Push(this);
        }
    }

    public void Pause(bool fade = false)
    {
        if (fade)
        {
            if (sequence != null)
            {
                if (sequence.IsPlaying())
                {
                    sequence.Kill();
                }
            }


            sequence = DOTween.Sequence();
            sequence.Append(source.DOFade(0f, 0.5f));
            sequence.AppendCallback(() => source.Pause());
        }
        else
        {
            source.Pause();
        }
    }

    public void ResumeFromPause(bool fade = false)
    {
        if (fade)
        {
            if (sequence != null)
            {
                if (sequence.IsPlaying())
                {
                    sequence.Kill();
                }
            }

            sequence = DOTween.Sequence();
            source.volume = 0; // 초기 볼륨 설정
            sequence.AppendCallback(() => source.Play());
            sequence.Append(source.DOFade(tempSound.volume, 0.5f)); // 페이드 인 효과
        }
        else
        {
            source.Play(); // 저장된 시간부터 재생
        }


    }
}
