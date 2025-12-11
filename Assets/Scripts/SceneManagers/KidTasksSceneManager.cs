using Assets.Scripts.Models;
using Assets.Scripts.SceneManagers;
using Assets.Scripts.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KidTasksSceneManager : MonoBehaviour
{
    [SerializeField] private Image _kidAvatarImage;
    [SerializeField] private TMP_Text _kidBalanceText;
    [SerializeField] private TMP_Text _kidNameText;
    [SerializeField] private ToggleGroup _toggleDayPanel;
    [SerializeField] private Button _buttonPrevWeek;
    [SerializeField] private Button _buttonNextWeek;
    [SerializeField] private TMP_Text _textDay;
    [SerializeField] private Transform _contentTasks;
    [SerializeField] private GameObject _taskButtonPrefab;
    [SerializeField] private ViewTaskPanel _viewTaskPanel;


    private List<DayTogglePrefab> _dayTogglePrefabs;

    private DateTime _date;
    public DateTime SelectedDate
    {
        get => _date;
        private set
        {
            if (value < new DateTime(2025, 12, 10))
            {
                return;
            }

            _date = value;

            _textDay.text = _date.ToString("d MMMM", CultureInfo.GetCultureInfo("ru-RU"));

            SetupTasks();
            SetupDayToggleByDate();
        }
    }

    private void Awake()
    {
        LoadKidData();
        SetupToggleDayPanel();
        SelectedDate = DateTime.Now.Date;
        SetupButtons();
    }

    private void SetupTasks()
    {
        ClearContent();

        foreach (var task in KidService.Instance.GetCurrentKidTasksByDate(SelectedDate))
        {
            GameObject newKidButton = Instantiate(_taskButtonPrefab, _contentTasks);

            if (newKidButton.TryGetComponent<TaskButtonPrefab>(out var taskButtonItem))
            {
                taskButtonItem.Initialize(task, SelectedDate);
                taskButtonItem.OnTaskClicked += _viewTaskPanel.Open;
                taskButtonItem.OnToggleChanged += LoadKidData;
            }
        }
    }

    private void ClearContent()
    {
        foreach (Transform child in _contentTasks)
        {
            Destroy(child.gameObject);
        }
    }

    private void SetupButtons()
    {
        if (_buttonPrevWeek != null)
        {
            _buttonPrevWeek.onClick.AddListener(
                () =>
                {
                    Debug.Log($"prev! {SelectedDate} {SelectedDate.AddDays(-7)}");
                    SelectedDate = SelectedDate.AddDays(-7);
                });
        }

        if (_buttonNextWeek != null)
        {
            _buttonNextWeek.onClick.AddListener(() =>
            {
                Debug.Log($"next! {SelectedDate} {SelectedDate.AddDays(7)}");
                SelectedDate = SelectedDate.AddDays(7);
            }); // + 7 days = next week
        }
    }

    private void SetupToggleDayPanel()
    {
        if (_toggleDayPanel != null)
        {
            _dayTogglePrefabs = _toggleDayPanel.GetComponentsInChildren<DayTogglePrefab>(true).ToList();

            foreach (DayTogglePrefab dayToggle in _dayTogglePrefabs)
            {
                if (dayToggle.TryGetComponent<Toggle>(out var toggleComponent))
                {
                    toggleComponent.group = _toggleDayPanel;
                    toggleComponent.isOn = false;
                    toggleComponent.onValueChanged.AddListener((isOn) => OnDayToggleValueChanged(dayToggle, isOn));
                }
            }
        }
    }

    private void SetupDayToggleByDate()
    {
        var date = SelectedDate;

        while (date.DayOfWeek != DayOfWeek.Monday)
        {
            date = date.AddDays(-1);
        }

        foreach (var dayTogglePrefab in _dayTogglePrefabs)
        {
            if (dayTogglePrefab.TryGetComponent<Toggle>(out var toggleComponent))
            {
                toggleComponent.isOn = date == SelectedDate;
            }

            dayTogglePrefab.Date = date;
            date = date.AddDays(1);
        }
    }

    private void OnDayToggleValueChanged(DayTogglePrefab dayTogglePrefab, bool isOn)
    {
        if (isOn)
        {
            SelectedDate = dayTogglePrefab.Date;
        }
    }

    private async void LoadKidData()
    {
        if (ParentService.Instance.SelectedKid != null)
        {
            await KidService.Instance.RefreshCurrentKidAsync();
            if (_kidBalanceText != null)
            {
                _kidNameText.text = KidService.Instance.CurrentKid.Name.ToString();
                _kidBalanceText.text = KidService.Instance.CurrentKid.GameBalance.ToString();
            }
        }
    }

    public async Task UpdateKidTasksAsync()
    {
        if (ParentService.Instance.SelectedKid != null)
        {
            await KidService.Instance.LoadKidTasksToCurrentKidAsync();

            foreach (var task in ParentService.Instance.SelectedKid.Tasks)
            {
                Debug.Log($"{task.Title} {task.Id} {task.KidId}");
            }

            SetupTasks();
        }
    }
}
