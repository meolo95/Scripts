using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
#endif

[CreateAssetMenu (fileName = "VFXList", menuName = "Scriptable Object/VFXList")]
public class VFXList : ScriptableObject
{
    public List<VFX> VFXs;

    public bool check;

    private void OnValidate()
    {
#if UNITY_EDITOR

        foreach (var vfx in VFXs)
        {
            if (vfx.obj != null)
            {
                vfx.Name = vfx.obj.name;

                vfx.number = 3;
            }

        }

        for (int i = VFXs.Count - 1; i >= 0; i--)
        {
            if (VFXs[i].obj == null)
            {
                VFXs.Remove(VFXs[i]);
            }
        }

        if(check)
        {
            List<GameObject> list = new List<GameObject>();
            foreach(var vfx in VFXs)
            {
                list.Add(vfx.obj);
            }
            Addressabler.AutoRegister(list, "UIEffects");
        }

        EditorUtility.SetDirty(this);
#endif

    }





    public GameObject GetVFX(string name)
    {
        foreach (var vfx in VFXs)
        {
            if (vfx.Name == name)
            {
                return vfx.obj;
            }

        }

        return null;
    }

}

[System.Serializable]
public class VFX
{
    public string Name;
    public GameObject obj;
    public int number;
}


