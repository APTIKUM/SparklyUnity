using Assets.Scripts.App;
using Assets.Scripts.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ParentProfileSceneManager : MonoBehaviour
{
    public TMP_Text EmailText;
    public TMP_InputField NameInputField;
    public Button PasswordButton;
    public Button ExitButton;
    public Button GoBackButton;

    private void Awake()
    {
        SetupButtons();
        SetupProfileData();
        SetupNameInputField();
    }

    private void SetupProfileData()
    {
        if (EmailText != null)
        {
            EmailText.text = ParentService.Instance.CurrentParent.Email;
        }
    }

    private void SetupNameInputField()
    {
        if (NameInputField != null)
        {
            NameInputField.text = ParentService.Instance.CurrentParent.Name;

            NameInputField.onEndEdit.AddListener(OnNameInputDeselect);

            NameInputField.onDeselect.AddListener(OnNameInputDeselect);
        }
    }

    private async void OnNameInputDeselect(string value)
    {
        if (value.Trim() != ParentService.Instance.CurrentParent?.Name)
        {
            Debug.Log("update start");
            await ParentService.Instance.UpdateCurrentParent(new { name = value });
        }
    }

    private void SetupButtons()
    {
        if (GoBackButton != null)
        {
            GoBackButton.onClick.AddListener(SceneLoader.GoBack);
        }

        if (ExitButton != null)
        {
            ExitButton.onClick.AddListener(SceneLoader.GoToWelcomeScene);
        }
    }
}
