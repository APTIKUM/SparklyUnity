using Assets.Scripts.Models;
using Assets.Scripts.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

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

    private List<string> _imageSpriteNames = new();
    private List<Toggle> _toggleDaysOfWeek = new();

    private KidTask _task => KidTaskService.Instance.CurrentKidTask;

    private void Awake()
    {
        SetupButtons();
        SetupImageScrollSnap();
        SetupDaysOfWeek();
    }

    private void SetupDaysOfWeek()
    {
        _toggleDaysOfWeek = _dayOfWeek.GetComponentsInChildren<Toggle>(true).ToList();
        _toggleDaysOfWeek.Insert(0, _toggleDaysOfWeek.Last());
        _toggleDaysOfWeek.RemoveAt(7);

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
    public void Close()
    {
        _slidePanel.SlideOut();
    }

    private void LoadTaskData()
    {
        if (_task != null)
        {
            _imageScrollSnap.ChangePage(math.max(0, _imageSpriteNames.IndexOf(_task.ImageUrl)));
            _titleInputField.text = _task.Title;
            _descriptionInputField.text = _task.Description;

            _dateInputField.text = _task.IsRepetitive 
                ? _parentTasksSceneManager.SelectedDate.ToString("dd.MM.yyyy")
                : _task.TimeStart.Date.ToString("dd.MM.yyyy");

            SetOffDaysOfWeek();
            if (_task.IsRepetitive)
            {
                foreach (int day in _task.RepeatDays)
                {
                    _toggleDaysOfWeek[day].isOn = true;
                }
            }


            if (_task.TimeStart != null)
            {
                _timePicker.SetTime(_task.TimeStart);
            }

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
            _closeButton.onClick.AddListener(Close);
        }
    }

    private async void UpdateTask()
    {

        //{
        //  "title": "string",
        //  "description": "string",
        //  "price": 0,
        //  "timeStart": "2025-12-10T21:20:26.515Z",
        //  "isRepetitive": true,
        //  "imageUrl": "string"
        //}


        var dataUpdate = new
        {
            title = _titleInputField.text,
            description = _descriptionInputField.text,
            price = int.Parse(_priceInputField.text),
            imageUrl = _imageSpriteNames[_imageScrollSnap.CurrentPage()],
            timeStart = _task.IsRepetitive 
            ? new DateTime(_task.TimeStart.Year, _task.TimeStart.Month, _task.TimeStart.Day, _timePicker.Hour, _timePicker.Minute, 0)
            : _task.TimeStart
        };

        var success = await KidTaskService.Instance.UpdateCurrentTaskAsync(dataUpdate) != null;


        if (success)
        {
            await _parentTasksSceneManager.UpdateKidTasksAsync();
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
