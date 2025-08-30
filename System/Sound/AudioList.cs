using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu (fileName = "AudioList", menuName = "Scriptable Object/AudioList")]
public class AudioList : ScriptableObject
{
    public Sound[] sounds;

    public Sound PopSound(string name)
    {
        foreach (var sound in sounds)
        {
            if (sound.name == name)
            {
                return sound;
            }
        }

        return null;
    }
}
