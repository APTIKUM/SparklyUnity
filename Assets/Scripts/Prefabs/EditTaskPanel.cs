using Assets.Scripts.Models;
using Assets.Scripts.Services;
using System.Collections.Generic;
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

    private List<Image> _images = new();

    private KidTask _task => KidTaskService.Instance.CurrentKidTask;

    private void Awake()
    {
        SetupButtons();
        SetupImageScrollSnap();

        Toggle[] allToggles = _dayOfWeek.GetComponentsInChildren<Toggle>(true);

        Debug.Log($"Найдено Toggle: {allToggles.Length}");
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
            _imageScrollSnap.ChangePage(math.max(0, _images.FindIndex(i => i.sprite?.name == _task.ImageUrl)));
            _titleInputField.text = _task.Title;
            _descriptionInputField.text = _task.Description;

            _dateInputField.text = _task.IsRepetitive 
                ? _parentTasksSceneManager.SelectedDate.ToString("dd.MM.yyyy")
                : _task.TimeStart.Date.ToString("dd.MM.yyyy");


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
            _confirmButton.onClick.AddListener(Close);
        }

        if (_closeButton != null)
        {
            _closeButton.onClick.AddListener(Close);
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
                    _images.Add(imageComponent);
                }
            }

            _imageScrollSnap.onPageChange += OnScrollSnapItemChange;
        }
    }

    private void OnScrollSnapItemChange(int indexItem)
    {

        Debug.Log($"{_images[indexItem].sprite?.name}");
    }
}
