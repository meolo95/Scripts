using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

public enum TextColor { red, blue, green, gold, black, pink, skyBlue, lightGreen }

public static class TextParsing
{

    public static string ColorParsing(string text)
    {// 정규식 패턴: {color:text}
        string pattern = @"\{(\w+):(.+?)\}";

        // 변환된 텍스트 반환
        return Regex.Replace(text, pattern, match =>
        {
            string colorName = match.Groups[1].Value; // 색상 이름
            string content = match.Groups[2].Value;  // 텍스트 내용

            // Unity의 ColorUtility를 사용하여 색상 이름을 RGB로 변환
            if (ColorUtility.TryParseHtmlString(colorName, out Color color))
            {
                string hexColor = ColorUtility.ToHtmlStringRGB(color);
                return $"<color=#{hexColor}>{content}</color>";
            }
            else
            {
                // 색상이 잘못되었으면 원래 텍스트를 유지
                return match.Value;
            }
        });
    }

    public static string ColorParsing(string text, string pattern1, string pattern2, Color color)
    {
        string hexColor = ColorUtility.ToHtmlStringRGB(color);

        // 정규식으로 변환
        string pattern = $@"\{pattern1}(.+?)\{pattern2}"; // pattern1과 pattern2를 동적으로 삽입

        // 변환된 텍스트 반환
        return Regex.Replace(text, pattern, $"<color=#{hexColor}>$1</color>");
    }

    public static string Coloring(string text, Color color)
    {
        string hexColor = ColorUtility.ToHtmlStringRGB(color); // Color를 HEX 문자열로 변환
        return $"<color=#{hexColor}>{text}</color>"; // 텍스트 전체에 색상을 적용
    }


}
