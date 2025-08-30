using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Scrollbar))]
public class ScrollbarSize : MonoBehaviour
{
    public ScrollRect scrollRect;
    public float fixedSize = 0.2f;

    private Scrollbar scrollbar;
    private bool isSyncing = false;

    void Awake()
    {
        scrollbar = GetComponent<Scrollbar>();

        // 자동 연결 제거
        if (scrollRect != null && scrollRect.verticalScrollbar == scrollbar)
        {
            scrollRect.verticalScrollbar = null;
        }

        // 고정된 핸들 크기 설정
        scrollbar.size = fixedSize;

        // 방향이 올바르게 맞춰져 있는지 확인
        scrollbar.direction = Scrollbar.Direction.BottomToTop; // 또는 TopToBottom, 원하는대로

        // 리스너 설정
        scrollbar.onValueChanged.AddListener(OnScrollbarMoved);
        scrollRect.onValueChanged.AddListener(_ => SyncScrollbar());
    }

    void Start()
    {
        Invoke(nameof(InitialSync), 0.05f);
    }

    void InitialSync()
    {
        SyncScrollbar(); // 처음 위치 정렬
    }

    void OnScrollbarMoved(float value)
    {
        if (isSyncing) return;

        isSyncing = true;
        scrollRect.verticalNormalizedPosition = value;
        isSyncing = false;
    }

    void SyncScrollbar()
    {
        if (isSyncing) return;

        isSyncing = true;
        scrollbar.value = scrollRect.verticalNormalizedPosition;
        isSyncing = false;
    }
}