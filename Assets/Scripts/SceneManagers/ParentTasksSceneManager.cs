using Assets.Scripts.SceneManagers;
using Assets.Scripts.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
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
    [SerializeField] private TMP_Text _textDay;

    private List<DayTogglePrefab> _dayTogglePrefabs;

    private DateTime _date;
    public DateTime Date
    {
        get => _date;
        set
        {
            if (value < AuthParentService.Instance.CurrentParent.RegistrationDate)
            {
                return;
            }

            _date = value;

            _textDay.text = _date.ToString("d MMMM", CultureInfo.GetCultureInfo("ru-RU"));

            SetupDayToggleByDate();
        }
    }

    private void Awake()
    {
        SetupDropdown();
        SetupKidData();
        SetupToggleDayPanel();
        Date = DateTime.Now;
        SetupDayToggleByDate();
        SetupWeekButtons();
    }

    private void SetupWeekButtons()
    {
        if (_buttonPrevWeek != null)
        {
            _buttonPrevWeek.onClick.AddListener(
                () =>
                {
                    Debug.Log($"prev! {Date} {Date.AddDays(-7)}");
                    Date = Date.AddDays(-7);
                });
        }

        if (_buttonNextWeek != null)
        {
            _buttonNextWeek.onClick.AddListener(() =>
            {
                Debug.Log($"next! {Date} {Date.AddDays(7)}");
                Date = Date.AddDays(7);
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
        var date = Date;

        while (date.DayOfWeek != DayOfWeek.Monday)
        {
            date = date.AddDays(-1);
        }

        foreach (var dayTogglePrefab in _dayTogglePrefabs)
        {
            if (dayTogglePrefab.TryGetComponent<Toggle>(out var toggleComponent))
            {
                toggleComponent.isOn = date == Date;
            }

            dayTogglePrefab.Date = date;
            date = date.AddDays(1);
        }
    }

    private void OnDayToggleValueChanged(DayTogglePrefab dayTogglePrefab, bool isOn)
    {
        if (isOn)
        {
            Date = dayTogglePrefab.Date;
            OnDaySelected(dayTogglePrefab);
        }
    }

    private void OnDaySelected(DayTogglePrefab selectedDayToggle)
    {
        Debug.Log($"Выбран день: {selectedDayToggle.Date}");
        
    }

    private void SetupKidData()
    {
        if (AuthParentService.Instance.SelectedKid != null)
        {
            if (_kidBalanceText != null)
            {
                _kidBalanceText.text = AuthParentService.Instance.SelectedKid.GameBalance.ToString();
            }
        }
    }

    private void SetupDropdown()
    {
        _kidDropdown.ClearOptions();
        var kidsNames = AuthParentService.Instance.Kids?.Select(k => k.Name).ToList();

        _kidDropdown.AddOptions(kidsNames);
        
        _kidDropdown.onValueChanged.AddListener(OnKidChanged);
    }

    private void OnKidChanged(int indexKid)
    {
        AuthParentService.Instance.SelectedKid = AuthParentService.Instance.Kids[indexKid];
        Debug.Log(AuthParentService.Instance.SelectedKid.Name);
        SetupKidData();
    }



}
