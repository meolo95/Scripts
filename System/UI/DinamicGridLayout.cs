using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DinamicGridLayout : MonoBehaviour
{
    public GridLayoutGroup gridLayout; // Grid Layout Group 참조
    public RectTransform parentRect;  // 부모 RectTransform
    public int maxColumns = 2;        // 최대 열 수 (2x2를 위해 2로 설정)

    public void UpdateGrid(int itemCount)
    {
        if (itemCount <= 0) return;

        // 부모 크기 가져오기
        Vector2 parentSize = parentRect.rect.size;

        // 1개일 경우 전체 크기
        if (itemCount == 1)
        {
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = 1;
            gridLayout.cellSize = parentSize;
        }
        else if (itemCount == 2)
        {
            // 2개일 경우 가로로 반씩
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = 2;
            gridLayout.cellSize = new Vector2(parentSize.x / 2, parentSize.y);
        }
        else if (itemCount == 3)
        {
            // 3개일 경우 가로로 3등분
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = 3;
            gridLayout.cellSize = new Vector2(parentSize.x / 3, parentSize.y);
        }
        else if (itemCount == 4)
        {
            // 4개일 경우 2x2
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = maxColumns;
            gridLayout.cellSize = new Vector2(parentSize.x / 2, parentSize.y / 2);
        }
    }
}
