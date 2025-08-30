using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class Pillarbox16x9 : MonoBehaviour
{
    const float TARGET_RATIO = 16f / 9f;
    Camera cam;
    int lastWidth, lastHeight;

    void Awake()
    {
        cam = GetComponent<Camera>();
        // 초기 한 번 적용
        ApplyPillarbox();
    }

    void Update()
    {
        ApplyPillarbox();
    }

    private void ApplyPillarbox()
    {
        int w = Screen.width;
        int h = Screen.height;

        // 변경 없으면 리턴 → 대부분 프레임은 여기서 즉시 반환
        if (w == lastWidth && h == lastHeight)
            return;

        lastWidth = w;
        lastHeight = h;

        float windowRatio = (float)w / h;
        Rect rect = new Rect(0, 0, 1, 1);

        if (Mathf.Abs(windowRatio - TARGET_RATIO) < 0.001f)
        {
            // 이미 16:9
            cam.rect = rect;
            return;
        }

        if (windowRatio > TARGET_RATIO)
        {
            // Pillarbox: 좌우 검은 바
            float normalizedWidth = TARGET_RATIO / windowRatio;
            rect.width = normalizedWidth;
            rect.x = (1f - normalizedWidth) * 0.5f;
        }
        else
        {
            // Letterbox: 상하 검은 바
            float normalizedHeight = windowRatio / TARGET_RATIO;
            rect.height = normalizedHeight;
            rect.y = (1f - normalizedHeight) * 0.5f;
        }

        cam.rect = rect;
    }
}