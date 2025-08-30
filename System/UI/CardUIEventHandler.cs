using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardUIEventHandler : MonoBehaviour, IScrollHandler
{
    private ScrollRect scrollRect;

    private void Awake()
    {
        // 상위 부모 중에서 ScrollRect 컴포넌트를 자동으로 찾음
        scrollRect = GetComponentInParent<ScrollRect>();
        if (scrollRect == null)
        {
            Debug.LogWarning($"[CardUIEventHandler] ScrollRect를 부모에서 찾을 수 없습니다. ({gameObject.name})");
        }
    }

    public void OnScroll(PointerEventData eventData)
    {
        if (scrollRect != null)
        {
            scrollRect.OnScroll(eventData);
        }
    }
}
