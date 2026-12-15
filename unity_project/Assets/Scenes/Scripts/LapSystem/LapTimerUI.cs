
using UnityEngine;
using TMPro;

public class LapTimerUI : MonoBehaviour
{
    public LapTimer lapTimer;
    public TextMeshProUGUI lapTimerText;

    void Update()
    {
        if (lapTimer == null || lapTimerText == null)
            return;

        string bestTime = lapTimer.BestLapTime > 0f
            ? FormatTime(lapTimer.BestLapTime)
            : "--:--.---";

        lapTimerText.text =
            $"Lap: {lapTimer.CurrentLap}\n" +
            $"Current: {FormatTime(lapTimer.CurrentLapTime)}\n" +
            $"Best: {bestTime}\n" +
            $"Total: {FormatTime(lapTimer.TotalRaceTime)}";
    }

    string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        int milliseconds = Mathf.FloorToInt((time % 1f) * 1000f);

        return $"{minutes:00}:{seconds:00}.{milliseconds:000}";
    }
}
