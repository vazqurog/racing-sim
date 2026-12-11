
using UnityEngine;

public class LapTimer : MonoBehaviour
{
    public float CurrentLapTime { get; private set; }
    public float BestLapTime { get; private set; }
    public float TotalRaceTime { get; private set; }
    public int CurrentLap { get; private set; } = 1;

    private bool raceStarted = false;


    
void Update()
{
    if (!raceStarted)
        return;

    CurrentLapTime += Time.deltaTime;
    TotalRaceTime += Time.deltaTime;
}


    public void StartRace()
    {
        CurrentLapTime = 0f;
        BestLapTime = 0f;
        TotalRaceTime = 0f;
        CurrentLap = 1;
        raceStarted = true;
    }

    public void CompleteLap()
    {
        if (!raceStarted)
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
        raceStarted = false;
    }
}
