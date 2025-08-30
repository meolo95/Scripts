using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapWarning : MonoBehaviour
{
    //[Header("위험도 n당 생성할 눈/그림자 개수 비율")]
    private int dangerPerEye = 3;
    private int dangerPerShadow = 6;
    private int dangerPerCloud = 6;


    [Header("눈과 그림자 오브젝트들")]
    [SerializeField] private UIBasic[] eyes;
    [SerializeField] private UIBasic[] shadows;
    [SerializeField] private UIBasic[] clouds;


    int[] eyeLevels = {3, 6, 9, 12, 15, 18, 21, 24, 24, 24, 24};

    int[] shadowLevels = {6, 12, 18, 24};

    int[] cloudLevels = { 6, 12, 18, 24 };

    public void ApplyDanger(int danger)
    {
        ApplyByLevel(eyes, eyeLevels, danger);
        ApplyByLevel(shadows, shadowLevels, danger);
        ApplyByLevel(clouds, cloudLevels, danger);
    }

    private void ApplyByLevel(UIBasic[] objects, int[] levels, int danger)
    {
        for (int i = 0; i < objects.Length; i++)
        {
            if (i < levels.Length && danger >= levels[i])
            {
                objects[i].Open(0f, 0f, 0.5f);
            }
            else
            {
                objects[i].Close(0.5f);
            }
        }
    }
}
