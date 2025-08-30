using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu (fileName = "EaseList", menuName = "Scriptable Object/EaseList")]
public class EaseList : ScriptableObject
{

    public NewEase[] easeList;
}
