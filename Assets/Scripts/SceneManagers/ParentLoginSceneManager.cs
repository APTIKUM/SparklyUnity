using Assets.Scripts.App;
using Assets.Scripts.Models;
using Assets.Scripts.Services;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ParentLoginSceneManager : MonoBehaviour
{
    public Button LoginButton;

    public TMP_InputField EmailInputField;
    public TMP_InputField PasswordInputField;

    public Color ErrorColor = Color.softRed;
    public Color StandartColor = new(243f / 255f, 239f / 255f, 255f / 255f);

    public void GoToParentRegisterScene()
        =>SceneLoader.GoToParentRegisterScene();

    private void Awake()
    {
        SetupInputFields();
        SetupLoginButton();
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

    private void SetupLoginButton()
    {
        if (LoginButton != null)
        {
            LoginButton.onClick.AddListener(LoginAsync);
        }
    }

    public async void LoginAsync()
    {
        if (string.IsNullOrEmpty(EmailInputField.text) 
            || string.IsNullOrEmpty(PasswordInputField.text))
        {
            EmailInputField.text = "localhost@example.com";
            PasswordInputField.text = "string";
            //return;
        }

        LoginButton.interactable = false;

        try
        {
            Parent parent = await AuthParentService.Instance.LoginAsync(EmailInputField.text, PasswordInputField.text);

            SceneLoader.GoToParentSettingsScene();
            Debug.Log($"Успешный вход: {parent.Id}");
        }
        catch(Exception ex)
        {
            SetErrorColor();
            Debug.LogError($"Ошибка входа: {ex.Message}");
        }
        finally
        {
            LoginButton.interactable = true;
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
