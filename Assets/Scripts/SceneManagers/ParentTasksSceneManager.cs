using Assets.Scripts.Services;
using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;



public class ParentTasksSceneManager : MonoBehaviour
{
    [SerializeField] private Image _kidAvatarImage;
    [SerializeField] private TMP_Text _kidBalanceText;
    [SerializeField] private TMP_Dropdown _kidDropdown;
    [SerializeField] private Image _placeholderImage;

    private DateTime _date = DateTime.Now;

    private void Awake()
    {
        SetupDropdown();
        SetupKidData();
    }

    private void SetEnabledPlaceholder(bool turn)
    {
        _placeholderImage.gameObject.SetActive(turn);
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

        if (kidsNames == null || kidsNames.Count == 0)
        {
            SetEnabledPlaceholder(true);
        }
        else
        {
            SetEnabledPlaceholder(false);
            _kidDropdown.AddOptions(kidsNames);
        }

        _kidDropdown.onValueChanged.AddListener(OnKidChanged);
    }

    private void OnKidChanged(int indexKid)
    {
        Debug.Log(_date);
        AuthParentService.Instance.SelectedKid = AuthParentService.Instance.Kids[indexKid];
        SetupKidData();
    }



}
