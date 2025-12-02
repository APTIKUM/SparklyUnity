using Assets.Scripts.App;
using Assets.Scripts.Models;
using Assets.Scripts.Services;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ParentRegisterSceneManager : MonoBehaviour
{

    public Button RegisterButton;

    public TMP_InputField EmailInputField;
    public TMP_InputField PasswordInputField;

    public Color ErrorColor = Color.softRed;
    public Color StandartColor = new(243f / 255f, 239f / 255f, 255f / 255f);

    public void GoToParentLoginScene()
    => SceneLoader.GoToParentLoginScene();

    private void Awake()
    {
        SetupInputFields();
        SetupRegisterButton();
    }

    private void SetupInputFields()
    {
        EmailInputField.onValueChanged.AddListener(OnInputValueChanged);
        PasswordInputField.onValueChanged.AddListener(OnInputValueChanged);
    }

    private void OnInputValueChanged(string newValue)
    {
        SetStandartColor();
    }

    private void SetupRegisterButton()
    {
        if (RegisterButton != null)
        {
            RegisterButton.onClick.AddListener(RegisterAsync);
        }
    }

    public async void RegisterAsync()
    {
        if (string.IsNullOrEmpty(EmailInputField.text)
            || string.IsNullOrEmpty(PasswordInputField.text))
        {
            return;
        }

        RegisterButton.interactable = false;

        try
        {
            Parent parent = await AuthParentService.Instance.RegisterParent(EmailInputField.text, PasswordInputField.text);
            SceneLoader.GoToParentSettingsScene();
            Debug.Log($"Успешная регистрация: {parent.Id}");
        }
        catch (Exception ex)
        {
            SetErrorColor();
            Debug.LogError($"Ошибка регистрации: {ex.Message}");
        }
        finally
        {
            RegisterButton.interactable = true;
        }

    }

    public void SetErrorColor()
    {
        EmailInputField.textComponent.color = ErrorColor;
        PasswordInputField.textComponent.color = ErrorColor;
    }

    public void SetStandartColor()
    {
        EmailInputField.textComponent.color = StandartColor;
        PasswordInputField.textComponent.color = StandartColor;
    }


}
