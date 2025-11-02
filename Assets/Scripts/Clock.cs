using System;
using UnityEngine;

public class Clock : MonoBehaviour
{
    public Transform hourHand;
    public Transform minuteHand;
    public Transform secondHand;

    private const float degreesPerHour = 30f;   // 360 degrees / 12 hours
    private const float degreesPerMinute = 6f;  // 360 degrees / 60 minutes
    private const float degreesPerSecond = 6f;  // 360 degrees / 60 seconds

    void Update()
    {
        // 1. Get the current real-world time
        DateTime currentTime = DateTime.Now;

        // 2. Calculate the rotation for each hand

        // Hour hand:
        // (Hour 12) gets the 12-hour time.
        float hourRotation = (float)(currentTime.Hour % 12 + currentTime.Minute / 60f) * degreesPerHour;

        // Minute hand:
        float minuteRotation = (float)(currentTime.Minute + currentTime.Second / 60f) * degreesPerMinute;

        // Second hand:
        float secondRotation = (float)(currentTime.Second + currentTime.Millisecond / 1000f) * degreesPerSecond;


        // 3. Apply the rotation to the hands
        // This is set to rotate on the Z-axis (0, 0, -angle).
        // If your clock is flat, change this to (0, -angle, 0).
        hourHand.localRotation = Quaternion.Euler(hourRotation, 0f, 0f);
        minuteHand.localRotation = Quaternion.Euler(minuteRotation, 0f, 0f);
        secondHand.localRotation = Quaternion.Euler(secondRotation, 0f, -0f);
    }
}