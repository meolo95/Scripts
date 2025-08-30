using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UICells : MonoBehaviour
{
    public Pair<int, int> xy;

    public void Set(bool check, Pair<int, int>[] xy = null)
    {
        if (xy != null)
        {
            foreach (var  pair in xy)
            {
                if (this.xy.Key == pair.Key && this.xy.Value == pair.Value)
                {
                    gameObject.SetActive(true);
                }
            }
        }
        else
        {
            gameObject.SetActive(check);
        }
    }
}
