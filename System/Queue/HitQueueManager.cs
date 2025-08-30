using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HitQueueManager : MonoBehaviour
{
    public static HitQueueManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }


}
