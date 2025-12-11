using Assets.Scripts.App;
using Assets.Scripts.Models;
using Assets.Scripts.Services;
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
    private KidTask _task;

    public event Action OnTaskClicked;
    public event Action OnToggleChanged;

    public void Initialize(KidTask task, DateTime dateTime)
    {
        _title.text = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(task.Title.ToLower());
        _price.text = task.Price.ToString();
        _toggle.isOn = task.IsRepetitive ? task.CompletedDates.Contains(dateTime.Date) : task.IsCompleted;
        ImageLoader.LoadImage(_image, task.ImageUrl);

        _toggle.onValueChanged.AddListener(async (isOn) =>
        {
            if (await KidTaskService.Instance.CompleteTaskAsync(task, isOn, dateTime) != null)
            {
                OnToggleChanged?.Invoke();
            }
            else
            {
                _toggle.isOn = false;
            }
        });

        if (task.TimeStart.Hour != 0 || task.TimeStart.Minute != 0)
        {
            _time.text = task.TimeStart.ToString("HH:mm");
            if (task.TimeEnd != null)
            {
                _time.text += $" - {(DateTime)task.TimeEnd:HH:mm}";
            }
        }

        if (TryGetComponent<Image>(out var _buttonBackground) && task.ImageUrl != "standart_task")
        {
            _buttonBackground.color = ColorHasher.GetHashedColorDifferent(task.ImageUrl, _buttonBackground.color);
        }

        _task = task;
    }



    public void OnItemClicked()
    {
        KidTaskService.Instance.CurrentKidTask = _task;

        OnTaskClicked?.Invoke();
    }
}
