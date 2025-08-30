using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.Text;
using Newtonsoft.Json; // JSON 변환을 위한 패키지 (Newtonsoft.Json 사용)

public class AIEventGenerator : MonoBehaviour
{


    private static string ParseResponse(string response)
    {
        // 응답을 JSON에서 파싱하여 생성된 텍스트 추출
        var jsonResponse = JsonUtility.FromJson<OpenAIResponse>(response);
        return jsonResponse.choices[0].text.Trim();  // 텍스트 앞뒤 공백 제거
    }

}

[System.Serializable]
public class OpenAIResponse
{
    public Choice[] choices;
}

[System.Serializable]
public class Choice
{
    public string text;
}