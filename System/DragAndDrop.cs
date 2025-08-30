using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DragAndDrop : MonoBehaviour
{

    void Start()
    {
        
    }

    void Update()
    {
        Drag();
    }

    void Drag()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.TryGetComponent<CardStructure>(out CardStructure cardStructure))
                {
                    Trs mousePos = new Trs(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector3.one, Quaternion.identity);
                    cardStructure.obj.move.MoveNow(mousePos);
                }
            }
        }
    }
}
