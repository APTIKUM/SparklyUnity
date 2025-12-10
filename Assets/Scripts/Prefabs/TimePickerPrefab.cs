using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI.Extensions;

public class TimePickerPrefab : MonoBehaviour
{
    [SerializeField] private ScrollSnap _hoursScrollSnap;
    [SerializeField] private ScrollSnap _minutesScrollSnap;
    public int Hour => _hoursScrollSnap.CurrentPage();
    public int Minute => _minutesScrollSnap.CurrentPage();

    public void SetTime(DateTime time)
    {
        SetTime(time.Hour, time.Minute);
    }

    public void SetTime(int hour, int minute)
    {
        _hoursScrollSnap.ChangePage(math.clamp(hour, 0, 23));
        _minutesScrollSnap.ChangePage(math.clamp(minute, 0, 59));
    }


}
