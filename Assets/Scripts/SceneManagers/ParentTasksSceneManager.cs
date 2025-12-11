using Assets.Scripts.Models;
using Assets.Scripts.Prefabs;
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

public class ParentTasksSceneManager : MonoBehaviour
{
    [SerializeField] private Image _kidAvatarImage;
    [SerializeField] private TMP_Text _kidBalanceText;
    [SerializeField] private TMP_Dropdown _kidDropdown;
    [SerializeField] private ToggleGroup _toggleDayPanel;
    [SerializeField] private Button _buttonPrevWeek;
    [SerializeField] private Button _buttonNextWeek;
    [SerializeField] private Button _buttonAddTask;
    [SerializeField] private TMP_Text _textDay;
    [SerializeField] private Transform _contentTasks;
    [SerializeField] private GameObject _taskButtonPrefab;
    [SerializeField] private EditTaskPanel _editTaskPanel;


    private List<DayTogglePrefab> _dayTogglePrefabs;

    private DateTime _date;
    public DateTime SelectedDate
    {
        get => _date;
        private set
        {
            if (value < ParentService.Instance.CurrentParent.RegistrationDate)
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
        SetupDropdown();
        LoadKidData();
        SetupToggleDayPanel();
        SelectedDate = DateTime.Now.Date;
        SetupButtons();
    }

    private List<KidTask> GetCurrentDateTasks()
    {
        return KidService.Instance.CurrentKid.Tasks
            .Where(t => t.IsRepetitive
                        ? t.RepeatDays.Contains(SelectedDate.DayOfWeek) && t.TimeStart.Date <= SelectedDate.Date
                        : t.TimeStart.Date == SelectedDate.Date)
            .OrderBy(t => t.TimeStart.TimeOfDay)
            .ToList();
    }

    private void SetupTasks()
    {
        ClearContent();

        foreach (var task in GetCurrentDateTasks())
        {
            GameObject newKidButton = Instantiate(_taskButtonPrefab, _contentTasks);

            if (newKidButton.TryGetComponent<TaskButtonPrefab>(out var taskButtonItem))
            {
                taskButtonItem.Initialize(task, SelectedDate);
                taskButtonItem.OnTaskClicked += _editTaskPanel.Open;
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

        if (_buttonAddTask != null)
        {
            _buttonAddTask.onClick.AddListener(async () =>
            {
                KidTaskService.Instance.CurrentKidTask = await KidTaskService.Instance.CreateTaskAsync(KidService.Instance.CurrentKid.Id,
                                                                                                        new { timeStart = SelectedDate });

                _editTaskPanel.Open();
            });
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
            OnDaySelected(dayTogglePrefab);
        }
    }

    private void OnDaySelected(DayTogglePrefab selectedDayToggle)
    {
        Debug.Log($"Выбран день: {selectedDayToggle.Date}");

    }

    private async void LoadKidData()
    {
        if (ParentService.Instance.SelectedKid != null)
        {
            await KidService.Instance.RefreshCurrentKidAsync();
            if (_kidBalanceText != null)
            {
                _kidBalanceText.text = ParentService.Instance.SelectedKid.GameBalance.ToString();
            }
        }
    }

    private void SetupDropdown()
    {
        _kidDropdown.ClearOptions();
        var kidsNames = ParentService.Instance.Kids?.Select(k => k.Name).ToList();

        _kidDropdown.AddOptions(kidsNames);

        _kidDropdown.onValueChanged.AddListener(OnKidChangedAsync);
    }

    private async void OnKidChangedAsync(int indexKid)
    {
        ParentService.Instance.SelectedKid = ParentService.Instance.Kids[indexKid];
        Debug.Log(ParentService.Instance.SelectedKid.Name);

        await UpdateKidTasksAsync();
        LoadKidData();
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
