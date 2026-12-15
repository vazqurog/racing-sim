
using UnityEngine;

public class LapTimer : MonoBehaviour
{
    public float CurrentLapTime { get; private set; }
    public float BestLapTime { get; private set; }
    public float TotalRaceTime { get; private set; }
    public int CurrentLap { get; private set; } = 0;

    public bool RaceStarted {get; private set;}


    
    void Update()
    {
        if (!RaceStarted)
            return;

        CurrentLapTime += Time.deltaTime;
        TotalRaceTime += Time.deltaTime;
    }


    public void StartRace()
    {
        CurrentLapTime = 0f;
        BestLapTime = 0f;
        TotalRaceTime = 0f;
        CurrentLap = 0;
        RaceStarted = true;
    }


    public void CompleteLap()
    {
        if (!RaceStarted)
            return;

        if (CurrentLapTime > 0f &&
            (BestLapTime == 0f || CurrentLapTime < BestLapTime))
        {
            BestLapTime = CurrentLapTime;
        }

        CurrentLap++;
        CurrentLapTime = 0f;
    }

    public void StopRace()
    {
        RaceStarted = false;
    }
}
