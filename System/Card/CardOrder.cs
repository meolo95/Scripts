using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using static Unity.Burst.Intrinsics.X86.Avx;

public class CardOrder : MonoBehaviour
{
    [SerializeField] Renderer[] render;

    [SerializeField] SortingGroup sortingGroup;

    public void SetRender(int order)
    {

        for (int i = 0; i < render.Length; i++)
        {
            render[i].sortingOrder = order + i;
        }

        sortingGroup.sortingOrder = order;

        SetTestSubMesh(order + render.Length - 1);
    }

    [SerializeField] TextMeshPro description;

    public void SetTestSubMesh(int order)
    {

        foreach (var sub in description.GetComponentsInChildren<TMP_SubMesh>())
        {
            var subRenderer = sub.GetComponent<Renderer>();
            if (subRenderer != null)
                subRenderer.sortingOrder = order;
        }
    }
}



