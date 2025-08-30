using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public static class Utils
{
    public static Vector3 EnemyGroup= new Vector3(4.5f, 0f, 0f);
    public static Vector3 AlliesGroup = new Vector3(-4.5f, 0f, 0f);


    public static float GetEpsilonValue(float input)
    {
        return input + 0.001f;
    }



    public static bool Random(int percent)
    {
        int rand = UnityEngine.Random.Range(1, 101);
        if (rand <= percent)
        {
            return true;
        }
        return false;
    }

    public static bool Random(float percent)
    {
        percent *= 100;
        int rand = UnityEngine.Random.Range(1, 101);
        if (rand <= percent)
        {
            return true;
        }
        return false;
    }

    public static int GetRandomIndex(int start, int end)
    {
        int index = UnityEngine.Random.Range(start, end);
        return index;
    }

    public static float GetRandomFloat(float start, float end)
    {
        float index = UnityEngine.Random.Range(start, end);
        return index;
    }

    public static Vector3 RandomPos(float offsetx, float offsety, float z)
    {
        float x = UnityEngine.Random.Range(-offsetx, offsetx);
        float y = UnityEngine.Random.Range(-offsety, offsety);
        Vector3 pos = new Vector3(x, y, z);
        return pos;
    }

    public static Vector3 RandomPos(float offsetx, float offx, float offsety, float z)
    {
        float x;

        if (Random(0.5f))
        {
            x = UnityEngine.Random.Range(offx, offsetx);
        }
        else
        {
            x = UnityEngine.Random.Range(-offsetx, -offx);
        }


        float y = UnityEngine.Random.Range(-offsety, offsety);
        Vector3 pos = new Vector3(x, y, z);
        return pos;
    }

    public static Vector3 RandomPos(Vector3 pos, float offsetX, float offsetY)
    {
        Vector3 temp = pos;
        temp.x = pos.x + UnityEngine.Random.Range(-offsetX, offsetX);
        temp.y = pos.y + UnityEngine.Random.Range(-offsetY, offsetY);

        return temp;
    }

    public static Vector2 RandomRectPos(float offsetx, float offsety)
    {
        float x = UnityEngine.Random.Range(960 - offsetx , 960 + offsetx);
        float y = UnityEngine.Random.Range(540 - offsety, 540 + offsety);
        Vector2 pos = new Vector2(x, y);
        return pos;
    }

    public static Vector3 MousePos()
    {
        Vector3 pos = Camera.main.ScreenToWorldPoint((Input.mousePosition));


        return pos;

    }

    public static Vector3 MouseScreenPos()
    {
        Vector3 pos = Input.mousePosition;

        return pos;
    }

    public static Vector3 MousePosOnZero()
    {
        Vector3 pos = Camera.main.ScreenToWorldPoint((Input.mousePosition));
        pos.z = 0f;
        return pos;
    }

    public static Vector3 RectToWorld(RectTransform pos)
    {
        Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(null, pos.position);
        Vector3 worldPoint = Camera.main.ScreenToWorldPoint(new Vector3(screenPoint.x, screenPoint.y, 0f));

        return worldPoint;
    }

    public static void SetWorldPosition(UIBasic uiBasic, Vector3 worldPosition)
    {
        if (uiBasic == null || uiBasic.rectTransform == null)
        {
            Debug.LogWarning("UIPositionHelper: UIBasic 또는 rectTransform이 null입니다.");
            return;
        }

        Canvas canvas = uiBasic.GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            Debug.LogWarning("UIPositionHelper: 부모 Canvas를 찾을 수 없습니다.");
            return;
        }

        Vector2 screenPos = Camera.main.WorldToScreenPoint(worldPosition);
        Vector2 localPoint;

        RectTransform canvasRect = canvas.transform as RectTransform;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPos,
            canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
            out localPoint
        );

        uiBasic.rectTransform.anchoredPosition = localPoint;
    }

    public static string GetElementIcon(ElementType type)
    {
        switch (type)
        {
            case ElementType.Normal: return "";
            case ElementType.Fire: return "<sprite=0>";
            case ElementType.Water: return "<sprite=1>";
            case ElementType.Lightning: return "<sprite=2>";
            case ElementType.Earth: return "<sprite=3>";
            case ElementType.Wind: return "<sprite=4>";
            default:
                return "";
        }
    }


    public static Color GetDifficultyColor(int difficultyIndex)
    {
        switch (difficultyIndex)
        {
            case 0: // 매우 쉬움
                return new Color(0.6f, 1f, 0.6f); // 연한 초록
            case 1: // 쉬움
                return new Color(0.4f, 1f, 0.4f); // 중간 초록
            case 2: // 보통
                return new Color(1f, 1f, 1f); // 흰색
            case 3: // 어려움
                return new Color(1f, 0.5f, 0f); // 주황
            case 4: // 매우 어려움
                return new Color(1f, 0f, 0f); // 빨강
            case 5: // 악몽
                return new Color(0.7f, 0.4f, 1f); // 보라
            default:
                return new Color(0.5f, 0.5f, 0.5f); // 예외: 회색
        }
    }
}

[System.Serializable]
public class NewEase
{
    public AnimationCurve newEase;
}