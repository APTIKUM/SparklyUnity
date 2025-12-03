using Assets.Scripts.App;
using Assets.Scripts.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KidProfileSceneManager : MonoBehaviour
{
    public TMP_InputField NameInputField;
    public TMP_Text CodeText;
    public Button DeleteButton;
    public Button GoBackButton;

    private void Awake()
    {
        SetupButtons();
        SetupCodeText();
        SetupNameInputField();
    }

    private void SetupCodeText()
    {
        if (CodeText != null)
        {
            CodeText.text = AuthParentService.Instance.SelectedKid?.Id;
        }
    }

    private void SetupNameInputField()
    {
        if (NameInputField != null)
        {
            NameInputField.text = AuthParentService.Instance.SelectedKid?.Name;

            NameInputField.onEndEdit.AddListener(OnNameInputDeselect);

            NameInputField.onDeselect.AddListener(OnNameInputDeselect);
        }
    }

    private async void OnNameInputDeselect(string value)
    {
        if (value.Trim() != AuthParentService.Instance.SelectedKid?.Name)
        {
            Debug.Log("update start");

            await AuthParentService.Instance.UpdateSelectedKid(new {name = value });    
        }

    }

    private void SetupButtons()
    {
        if (GoBackButton != null)
        {
            GoBackButton.onClick.AddListener(SceneLoader.GoBack);
        }

        if (DeleteButton != null)
        {
            DeleteButton.onClick.AddListener(DeleteKid);
        }
    }

    private async void DeleteKid()
    {
        
        if (await AuthParentService.Instance.DeleteSelectedKidAsync())
        {
            Debug.Log("Deleted kid");

            SceneLoader.GoBack();

        }
        
    }
}
