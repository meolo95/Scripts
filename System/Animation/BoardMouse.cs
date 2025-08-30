using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.ParticleSystem;
using UnityEngine.EventSystems;

public class BoardMouse : MonoBehaviour
{
    void Update()
    {
        
    }

    private void OnMouseDown()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            VFXObjectPool.Instance.VFXPull("ClickDust", Utils.MousePosOnZero(), 2f);
        }
        
    }

}
