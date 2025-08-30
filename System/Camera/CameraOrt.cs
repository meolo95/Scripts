using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraOrt : MonoBehaviour
{
    public static CameraOrt Instance;

    public RectTransform canvasRect;

    private void Awake()
    {
        Debug.Log(this.gameObject.name);
        Debug.Log("CameraOrt");
        if (Instance == null)
        {

            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public float Resolution(float input)
    {
        float output = input * Screen.width / canvasRect.sizeDelta.x;

        return output;
    }

    public float InverseResolution(float input)
    {
        float output = input * canvasRect.sizeDelta.x / Screen.width;
        return output;
    }


    public Vector2 ResolutionConverter(Vector2 input)
    {
        Vector2 output = input;

        float convertX = Screen.width / canvasRect.sizeDelta.x;
        float convertY = Screen.height / canvasRect.sizeDelta.y;

        output.x *= convertX;
        output.y *= convertY;

        return output;
    }

    public Vector3 ResolutionConverter(Vector3 input)
    {
        Vector3 output = input;

        float convertX = Screen.width / canvasRect.sizeDelta.x;
        float convertY = Screen.height / canvasRect.sizeDelta.y;

        output.x *= convertX;
        output.y *= convertY;

        //Debug.Log(output);

        return output;
    }
}
