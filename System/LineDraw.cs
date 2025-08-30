using DG.Tweening.Plugins.Core.PathCore;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class LineDraw : MonoBehaviour
{
    [SerializeField] LineRenderer lineRenderer;
    [SerializeField] Vector3 input;
    [SerializeField] Transform endLine;
    [SerializeField] SpriteRenderer endSprite;

    public Color redGray;
    public Color blueGray;
    public Color red;
    public Color blue;

    public Color greenGray;
    public Color green;


    public bool isRounded;
    public LineDraw(LineRenderer lineRenderer, Vector3 dir)
    {
        //this.lineRenderer = lineRenderer;
        input = dir;
    }


    public void DrawCurve(Vector3 start, Vector3 end, int endPoint = 50, float minusInput = 0f)
    {
        Vector3 coefficient = input - Vector3.up * minusInput;
        Vector3[] positions = new Vector3[51];
        start.z = -9;
        end.z = -9;
        positions[0] = start;
        float distance = Vector3.Distance(start, end);
        Vector3 controlPoint = Lerp(start, end, 0.1f) + coefficient * distance * 0.8f;

        for (int i = 1; i < 50; i++)
        {
            float t = i * 0.02f;
            positions[i] = CalculateBezierPoint(t, start, controlPoint, end);
        }
        positions[50] = end;

        //lineRenderer.positionCount = positions.Length;
        //lineRenderer.SetPositions(positions);
        lineRenderer.positionCount = endPoint;
        lineRenderer.SetPositions(positions.Take(endPoint).ToArray());

        Vector3 direction = (positions[50] - positions[45]).normalized;

        // Align endLine to direction
        if (!isRounded)
        {
            if (endLine != null)
            {
                endLine.gameObject.SetActive(true);
                endLine.position = positions[50];
                endLine.right = direction;  // Assuming endLine's forward vector should match the direction
            }
        }
    }

    public void DrawLeftCurve(Vector3 start, Vector3 end)
    {
        Vector3[] positions = new Vector3[2];
        start.z = -9;
        end.z = -9;
        positions[0] = start;
        positions[1] = end;
        float distance = Vector3.Distance(start, end);


        lineRenderer.positionCount = positions.Length;
        lineRenderer.SetPositions(positions);

        Vector3 direction = (positions[1] - positions[0]).normalized;

        // Align endLine to direction
        if (!isRounded)
        {
            if (endLine != null)
            {
                endLine.gameObject.SetActive(true);
                endLine.position = positions[1];
                endLine.right = direction;  // Assuming endLine's forward vector should match the direction
            }
        }
    }

    public void SetLayer(string layerName)
    {
        lineRenderer.sortingLayerName = layerName;
    }

    public void SetActive(bool check)
    {
        lineRenderer.enabled = check;
        if (!isRounded)
        {
            endLine.gameObject.SetActive(check);
        }
    }

    public void SetColor(bool check)
    {
        if (check)
        {
            SetRed();
        }
        else
        {
            lineRenderer.startColor = redGray;
            lineRenderer.endColor = Color.white;
            endSprite.color = Color.white;
        }

    }
    public void SetRed()
    {
        lineRenderer.startColor = redGray;
        lineRenderer.endColor = red;
        endSprite.color = red;
    }
    public void SetBlue()
    {
        lineRenderer.startColor = blueGray;
        lineRenderer.endColor = blue;
        endSprite.color = blue;
    }
    public void SetGreen()
    {
        lineRenderer.startColor = greenGray;
        lineRenderer.endColor = green;
        endSprite.color = green;
    }

    private Vector3 CalculateBezierPoint(float t, Vector3 p0, Vector3 p1, Vector3 p2)
    {
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;

        Vector3 p = uu * p0; // (1-t)^2 * p0
        p += 2 * u * t * p1; // 2 * (1-t) * t * p1
        p += tt * p2; // t^2 * p2

        return p;
    }

    

    Vector3 Lerp(Vector3 start, Vector3 end, float t)
    {
        float x = Mathf.Lerp(start.x, end.x, t);
        float y = Mathf.Lerp(start.y, end.y, t);
        float z = Mathf.Lerp(start.z, end.z, t);

        return new Vector3(x, y, z);
    }
}
