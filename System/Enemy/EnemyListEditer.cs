using UnityEngine;
using UnityEditor;

#if UNITY_EDITOR

[CustomEditor(typeof(EnemyGroup))]
public class EnemyGroupEditor : Editor
{
    private EnemyGroup group;

    private bool showDefaultInspector = true;

    

    private void OnEnable()
    {
        group = (EnemyGroup)target;
    }

    public override void OnInspectorGUI()
    {
        showDefaultInspector = EditorGUILayout.Toggle("Show Default Inspector", showDefaultInspector);

        if (showDefaultInspector)
        {
            // 기본 인스펙터를 그리기
            DrawDefaultInspector();
        }
        else
        {


            EditorGUILayout.LabelField("Enemy Group Editor", EditorStyles.boldLabel);

            GUILayout.Space(10);

            group.OnValidate();

            EditorGUILayout.LabelField("Total Value:", group.sumValue.ToString());

            GUILayout.Space(10);
            DrawEnemyGrid();
        }

        
    }

    private void DrawEnemyGrid()
    {
        int[] columnHeights = { 3, 4, 3, 4 };

        for (int x = 0; x < 4; x++)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Space(x % 2 == 0 ? 75 : 0); // 짝수 열은 오른쪽으로 밀기

            

            for (int y = columnHeights[x] - 1; y >= 0; y--)
            {
                DrawCell(x, y);
            }

            GUILayout.EndHorizontal();
        }
    }

    private void DrawCell(int x, int y)
    {
        GUILayout.BeginVertical();

        // enemyGrid[x, y]가 null이면 초기화
        if (group.enemyGrids[x].enemies[y] == null)
        {
            //group.enemyGrids[x, y] = new EnemyProperty();
        }

        // 직렬화된 EnemyProperty를 ObjectField로 표시
        group.enemyGrids[x].enemies[y] = (EnemyProperty)EditorGUILayout.ObjectField(group.enemyGrids[x].enemies[y], typeof(EnemyProperty), false, GUILayout.Width(150), GUILayout.Height(40));


        GUIStyle centeredStyle = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter
        };

        // 선택된 적이 없으면 [Empty]를 표시
        if (group.enemyGrids[x].enemies[y] == null)
        {
            GUILayout.Label("(" + x + ", " + y + ")", centeredStyle, GUILayout.Width(150), GUILayout.Height(40));
        }

        GUILayout.EndVertical();
    }
}

#endif