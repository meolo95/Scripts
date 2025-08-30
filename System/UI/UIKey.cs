using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIKey : MonoBehaviour
{
    [Tooltip("UI를 구분하기 위한 고유한 키값입니다. 중복되지 않도록 설정하세요.")]
    [SerializeField] string key;

    /// <summary>
    /// 키값을 반환합니다. 외부 참조 시 편의용입니다.
    /// </summary>
    public string Key => key;
}
