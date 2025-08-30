using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RecordPanel : MonoBehaviour
{
    public UIBasic panelUI;

    [Header("타이틀 (승리/패배)")]
    [SerializeField] private TextTyping titleText;

    [Header("기록 텍스트들 (순서 중요)")]
    [SerializeField] private TextTyping killText;
    [SerializeField] private TextTyping moveText;
    [SerializeField] private TextTyping neutralEventText;
    [SerializeField] private TextTyping visitEnemyText;
    [SerializeField] private TextTyping visitEliteText;
    [SerializeField] private TextTyping combatText;
    [SerializeField] private TextTyping floorText;
    [SerializeField] private TextTyping goldText;
    [SerializeField] private TextTyping relicText;
    [SerializeField] private TextTyping cardText;
    [SerializeField] private TextTyping timeText;

    public UIBasic button;

    public void Erase()
    {
        titleText.Erase();
        button.Close(0f, 0f, 0f);
        killText.Erase();
        moveText.Erase();
        neutralEventText.Erase();
        visitEnemyText.Erase();
        visitEliteText.Erase();
        combatText.Erase();
        floorText.Erase();
        goldText.Erase();
        relicText.Erase();
        cardText.Erase();
        timeText.Erase();
    }

    public void StartTyping(Recorder recorder, bool isVictory)
    {
        
        float delay = 0f;
        float gap = 0.02f;
        float perCharDelay = 0.01f;

        // 타이틀 먼저
        string title = isVictory ? "EscapeResult" : "DefeatResult";
        titleText.Setup(LocalizationManager.GetLocalizedText(title));
        titleText.Typing(delay);
        delay += title.Length * perCharDelay + gap;

        // 각각 순차 실행
        RunTyping(killText, $"{LocalizationManager.GetLocalizedText("ResultKill")}: {recorder.killCount}", ref delay, perCharDelay, gap);
        RunTyping(moveText, $"{LocalizationManager.GetLocalizedText("ResultMove")}: {recorder.movedNodes}", ref delay, perCharDelay, gap);
        RunTyping(neutralEventText, $"{LocalizationManager.GetLocalizedText("ResultRandom")}: {recorder.visitedNeutralEvents}", ref delay, perCharDelay, gap);
        RunTyping(visitEnemyText, $"{LocalizationManager.GetLocalizedText("ResultEnemy")}: {recorder.visitedEnemies}", ref delay, perCharDelay, gap);
        RunTyping(visitEliteText, $"{LocalizationManager.GetLocalizedText("ResultElite")}: {recorder.visitedElites}", ref delay, perCharDelay, gap);
        RunTyping(combatText, $"{LocalizationManager.GetLocalizedText("ResultBattle")}: {recorder.combatCount}", ref delay, perCharDelay, gap);
        RunTyping(floorText, $"{LocalizationManager.GetLocalizedText("ResultFloor")}: {recorder.maxReachedFloor}", ref delay, perCharDelay, gap);
        RunTyping(goldText, $"{LocalizationManager.GetLocalizedText("ResultGold")}: {recorder.finalGold}", ref delay, perCharDelay, gap);
        RunTyping(relicText, $"{LocalizationManager.GetLocalizedText("ResultRelic")}: {recorder.collectedRelics}", ref delay, perCharDelay, gap);
        RunTyping(cardText, $"{LocalizationManager.GetLocalizedText("ResultCard")}: {recorder.collectedCards}", ref delay, perCharDelay, gap);
        RunTyping(timeText, $"{LocalizationManager.GetLocalizedText("ResultTime")}: {FormatTime(recorder.playTime)}", ref delay, perCharDelay, gap);
    }

    private void RunTyping(TextTyping target, string content, ref float delay, float perChar, float gap)
    {
        target.Setup(content);
        target.Typing(delay);
        delay += content.Length * perChar + gap;
    }

    private string FormatTime(float seconds)
    {
        int min = Mathf.FloorToInt(seconds / 60f);
        int sec = Mathf.FloorToInt(seconds % 60f);
        return $"{min} : {sec:D2}";
    }
}
