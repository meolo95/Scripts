using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuffListManager : MonoBehaviour
{
    public static BuffListManager Instance;

    private BuffList _buffList;
    public BuffList buffList => _buffList ??= AddressableManager.Instance.GetCached<BuffList>("BuffList");

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            DontDestroyOnLoad(gameObject);
        }
    }

    public Sprite BuffSprite(Buff buff)
    {
        foreach (var buffs in buffList.buffs)
        {
            if (buffs.buff == buff)
            {
                return buffs.sprite;
            }
        }

        return null;

    }

    public string BuffName(Buff buff)
    {
        foreach (var buffs in buffList.buffs)
        {
            if (buffs.buff == buff)
            {
                return buffs.description.header;
            }
        }

        return null;
    }

    public Buffs GetBuff(Buff buff)
    {
        foreach (var buffs in buffList.buffs)
        {
            if (buffs.buff == buff)
            {
                return buffs;
            }
        }

        return null;
    }
}
