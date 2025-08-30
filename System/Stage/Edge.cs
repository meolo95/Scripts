using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Edge : MonoBehaviour
{
    public Node A;
    public Node B;

    public GameObject highlightObject;

    // 하이라이트 비주얼은 여기서 처리
    public void SetHighlight(bool on)
    {
        highlightObject.SetActive(on);
    }
}
