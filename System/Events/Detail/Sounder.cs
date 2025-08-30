using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System.Linq;

[System.Serializable]
[CreateAssetMenu(fileName = "Sounder", menuName = "Events/Sounder")]
public class Sounder : BasicEvent
{

    [Tooltip("Name, IsBGM")]
    [SerializeField] Pair<string, bool>[] sounds;

    [SerializeField] bool bgmBack;

    public override bool Activate()
    {
        if (bgmBack)
        {
            AudioManager.Instance.BgmBack();
        }
        else
        {
            if (sounds.Length == 0)
            {
                AudioManager.Instance.BgmPause();
            }
            else
            {
                foreach (var sound in sounds)
                {
                    if (sound.Value)
                    {

                        AudioManager.Instance.BgmKeeping(sound.Key);
                    }
                    else
                    {
                        AudioManager.Instance.Play(sound.Key);
                    }
                }
            }

            
        }
        


        return true;
    }
}
