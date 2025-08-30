using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildModer : MonoBehaviour
{
    public static bool IsDemo
    {
#if DEMO_BUILD
        get { return true; }
#else
        get { return false; }
#endif
    }


}
