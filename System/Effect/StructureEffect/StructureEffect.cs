using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StructureEffect : MonoBehaviour
{
    public void SetActive(bool check)
    {
        ActionQueueManager.Instance.EnqueueVoidAction(() => gameObject.SetActive(check));
    }

}
