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
using Unity.Mathematics;
using Assets.Scripts.App;

public class ViewTaskPanel : MonoBehaviour
{
    [SerializeField] private SlideSimple _slidePanel;
    [SerializeField] private Button _closeButton;
    [SerializeField] private Image _taskImage;
    [SerializeField] private TMP_InputField _titleInputField;
    [SerializeField] private TMP_InputField _descriptionInputField;
    [SerializeField] private TMP_InputField _dateInputField;
    [SerializeField] private TMP_InputField _timeInputField;
    [SerializeField] private TMP_InputField _priceInputField;
    [SerializeField] private KidTasksSceneManager _kidTasksSceneManager;

    private KidTask _task => KidTaskService.Instance.CurrentKidTask;

    private void Awake()
    {
        SetupButtons();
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
            await _kidTasksSceneManager.UpdateKidTasksAsync();
        }

        _slidePanel.SlideOut();
    }

    private void LoadTaskData()
    {
        if (_task != null)
        {
            ImageLoader.LoadImage(_taskImage, _task.ImageUrl);
            _titleInputField.text = _task.Title;
            _descriptionInputField.text = _task.Description;

            _dateInputField.text = _task.IsRepetitive 
                ? _kidTasksSceneManager.SelectedDate.ToString("dd.MM.yyyy") 
                : _task.TimeStart.Date.ToString("dd.MM.yyyy");

            _timeInputField.text = _task.TimeStart.ToString("HH:mm");

            _priceInputField.text = _task.Price.ToString();
        }
    }

    private void SetupButtons()
    {

        if (_closeButton != null)
        {
            _closeButton.onClick.AddListener(() => Close(false));
        }
    }
}