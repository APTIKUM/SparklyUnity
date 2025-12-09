using Assets.Scripts.App;
using Assets.Scripts.Models;
using System;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TaskButtonPrefab : MonoBehaviour
{
    [SerializeField] Image _image;
    [SerializeField] TMP_Text _title;
    [SerializeField] TMP_Text _time;
    [SerializeField] TMP_Text _price;
    [SerializeField] Toggle _toggle;

    public void Initialize(KidTask task, DateTime dateTime)
    {
        _title.text = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(task.Title.ToLower());
        _price.text = task.Price.ToString();
        _toggle.isOn = task.IsRepetitive ? task.CompletedDates.Contains(dateTime.Date) : task.IsCompleted;
        ImageLoader.LoadImage(_image, task.ImageUrl);


        if (task.TimeStart.Hour != 0 || task.TimeStart.Minute != 0)
        {
            _time.text = task.TimeStart.ToString("HH:mm");
        }
        else
        {
            _time.text = string.Empty;
        }

        if (task.TimeEnd != null)
        {
            _time.text += $" - {((DateTime)task.TimeEnd).ToString("HH:mm")}";
        }

        if (TryGetComponent<Image>(out var _buttonBackground))
        {
            _buttonBackground.color = ColorHasher.GetHashedColorDifferent(task.ImageUrl, _buttonBackground.color);
        }
    }



    public void OnItemClicked()
    {
        Debug.Log($" лик по : {_title.text}");
    }
}
