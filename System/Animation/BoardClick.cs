using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class BoardClick : MonoBehaviour
{
    public ClickAnimation[] anims;
    public ParticleAnimation[] particles;

    private void OnMouseDown()
    {
        if (!EventSystem.current.IsPointerOverGameObject())
        {
            foreach (var anim in anims)
            {
                anim.Animation();
            }

            foreach (var part in particles)
            {
                part.gameObject.SetActive(true);
            }
        }
    }
}
