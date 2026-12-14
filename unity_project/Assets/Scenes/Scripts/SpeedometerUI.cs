using UnityEngine;
using TMPro;

public class SpeedometerUI : MonoBehaviour
{
    public CarController car;
    public TextMeshProUGUI speedText;

    void Update()
    {
        if (car == null || speedText == null)
            return;

        speedText.text = $"{Mathf.RoundToInt(car.SpeedMph)} mp/h";
    }
}