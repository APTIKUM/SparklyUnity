using Assets.Scripts.Models;
using Assets.Scripts.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TMPro;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;
using Unity.Mathematics;

public class EditTaskPanel : MonoBehaviour
{
    [SerializeField] private SlideSimple _slidePanel;
    [SerializeField] private Button _confirmButton;
    [SerializeField] private Button _closeButton;
    [SerializeField] private ScrollSnap _imageScrollSnap;
    [SerializeField] private TMP_InputField _titleInputField;
    [SerializeField] private TMP_InputField _descriptionInputField;
    [SerializeField] private TMP_InputField _dateInputField;
    [SerializeField] private TimePickerPrefab _timePicker;
    [SerializeField] private TMP_InputField _priceInputField;
    [SerializeField] private GameObject _dayOfWeek;
    [SerializeField] private Button _deleteButton;
    [SerializeField] private ParentTasksSceneManager _parentTasksSceneManager;

    private DateTime _taskDateTime;
    private List<string> _imageSpriteNames = new();
    private List<Toggle> _toggleDaysOfWeek = new();
    private List<DayOfWeek> _selectedDays = new();

    private KidTask _task => KidTaskService.Instance.CurrentKidTask;

    private void Awake()
    {
        SetupButtons();
        SetupInputFields();
        SetupImageScrollSnap();
        SetupDaysOfWeek();
    }

    private void SetupInputFields()
    {
        _dateInputField.onEndEdit.AddListener((value) =>
        {
            if (DateTime.TryParseExact(value, "dd.MM.yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
            {
                _taskDateTime = result;
            }
            else
            {
                _dateInputField.text = _taskDateTime.ToString("dd.MM.yyyy");
            }
        });
    }

    private void SetupDaysOfWeek()
    {
        _toggleDaysOfWeek = _dayOfWeek.GetComponentsInChildren<Toggle>(true).ToList();
        _toggleDaysOfWeek.Insert(0, _toggleDaysOfWeek.Last());
        _toggleDaysOfWeek.RemoveAt(7);


        foreach (var toggle in _toggleDaysOfWeek)
        {
            toggle.onValueChanged.AddListener((isOn) => 
            {
                _selectedDays = new List<DayOfWeek>();

                for (int i = 0; i < _toggleDaysOfWeek.Count; i++)
                {
                    if (_toggleDaysOfWeek[i].isOn)
                    {
                        _selectedDays.Add((DayOfWeek)i);
                    }
                }

                if (_selectedDays.Count > 0)
                {
                    _dateInputField.text = "–егул€рно";
                    _dateInputField.interactable = false;
                }
                else
                {
                    _dateInputField.interactable = true;
                    _dateInputField.text = _taskDateTime.ToString("dd.MM.yyyy");
                }
            });
        }

        SetOffDaysOfWeek();
    }

    private void SetOffDaysOfWeek()
    {
        foreach (Toggle toggle in _toggleDaysOfWeek)
        {
            toggle.isOn = false;
        }
    }



    public void Open()
    {
        _slidePanel.SlideIn();
        LoadTaskData();
    }

    public async void Close(bool isNeedUpdate = true)
    {
        if (isNeedUpdate)
        {
            await _parentTasksSceneManager.UpdateKidTasksAsync();
        }

        _slidePanel.SlideOut();
    }

    private void LoadTaskData()
    {
        if (_task != null)
        {
            _imageScrollSnap.ChangePage(math.max(0, _imageSpriteNames.IndexOf(_task.ImageUrl)));
            _titleInputField.text = _task.Title;
            _descriptionInputField.text = _task.Description;

            _taskDateTime = _task.TimeStart.Date;
            _dateInputField.text = _taskDateTime.ToString("dd.MM.yyyy");

            SetOffDaysOfWeek();
            _dateInputField.interactable = true;
            if (_task.IsRepetitive)
            {

                foreach (int day in _task.RepeatDays)
                {
                    _toggleDaysOfWeek[day].isOn = true;
                }

                _dateInputField.text = "–егул€рно";
                _dateInputField.interactable = false;
            }


            _timePicker.SetTime(_task.TimeStart);
            //_timePicker.SetTime(0, 0);
            //if (_task.TimeStart != null)
            //{
            //    _timePicker.SetTime(_task.TimeStart);
            //}

            _priceInputField.text = _task.Price.ToString();
        }
    }

    private void SetupButtons()
    {
        if (_confirmButton != null)
        {
            _confirmButton.onClick.AddListener(UpdateTask);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.AddListener(() => Close(false));
        }

        if (_deleteButton != null)
        {
            _deleteButton.onClick.AddListener(async () =>
            {
                if (await KidTaskService.Instance.DeleteCurrentTaskAsync())
                {
                    Close();
                }
            });
        }
    }

    private async void UpdateTask()
    {
        var dataUpdate = new
        {
            title = _titleInputField.text,
            description = _descriptionInputField.text,
            price = int.Parse(_priceInputField.text),
            imageUrl = _imageSpriteNames[_imageScrollSnap.CurrentPage()],
            timeStart = _task.IsRepetitive
            ? _task.TimeStart.Date.AddHours(_timePicker.Hour).AddMinutes(_timePicker.Minute)
            : _taskDateTime.AddHours(_timePicker.Hour).AddMinutes(_timePicker.Minute),
            repeatDaysJson = JsonConvert.SerializeObject(_selectedDays)
        };

        if (await KidTaskService.Instance.UpdateCurrentTaskAsync(dataUpdate) != null)
        {
            Close();
        }

    }

    private void SetupImageScrollSnap()
    {
        if (_imageScrollSnap != null)
        {
            foreach (RectTransform child in _imageScrollSnap.transform.GetChild(0))
            {
                if (child.TryGetComponent<Image>(out var imageComponent))
                {
                    _imageSpriteNames.Add(imageComponent.sprite?.name);
                }
            }
        }
    }

}
