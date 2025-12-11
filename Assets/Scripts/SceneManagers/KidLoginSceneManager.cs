using Assets.Scripts.App;
using Assets.Scripts.Models;
using Assets.Scripts.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.SceneManagers
{
    public class KidLoginSceneManager : MonoBehaviour
    {
        [Header("Code Cells")]
        public CodeCell Cell1;
        public CodeCell Cell2;
        public CodeCell Cell3;
        public CodeCell Cell4;
        public CodeCell Cell5;

        public TMP_InputField HiddenInputField;
        public Button KidButton;


        private CodeCell[] _codeCells;
        private string _currentCode = "";

        void Start()
        {
            SetupHiddenInputField();

            SetupCodeCells();

            SetupKidButton();

            UpdateCellsVisual();

            FocusInput();
        }

        private void SetupKidButton()
        {
            if (KidButton != null)
            {
                KidButton.onClick.AddListener(LoginKid);
            }
        }

        private void SetupCodeCells()
        {
            _codeCells = new CodeCell[] { Cell1, Cell2, Cell3, Cell4, Cell5 };

            foreach (var cell in _codeCells)
            {
                cell.HiddenInputField = HiddenInputField;
            }
        }

        private void SetupHiddenInputField()
        {
            if (HiddenInputField != null)
            {
                HiddenInputField.onValueChanged.AddListener(OnInputValueChanged);
                HiddenInputField.characterLimit = 5;
                HiddenInputField.contentType = TMP_InputField.ContentType.Alphanumeric;
            }
        }

        private void OnInputValueChanged(string newValue)
        {
            _currentCode = newValue;
            UpdateCellsVisual();
        }

        private void UpdateCellsVisual()
        {
            for (int i = 0; i < _codeCells.Length; i++)
            {
                if (_codeCells[i] != null)
                {
                    _codeCells[i].SetText(i < _currentCode.Length
                        ? _currentCode[i].ToString() : string.Empty);
                }
            }
            SetStandartColor();
        }

        public void FocusInput()
        {
            if (HiddenInputField != null)
            {
                HiddenInputField.Select();
                HiddenInputField.ActivateInputField();
            }
        }

        public async void LoginKid()
        {
            if (_currentCode.Length != _codeCells.Length)
            {
                FocusInput();
                return;
            }

            KidButton.interactable = false;

            try
            {
                Kid kid = await KidService.Instance.LoginAsync(_currentCode);

                SceneLoader.GoToKidTasksScene();

                Debug.Log($"Успешный вход: {kid.Name}");
            }
            catch (System.Exception ex)
            {
                SetErrorColor();
                Debug.LogError($"Ошибка входа: {ex.Message}");

            }
            finally
            {
                KidButton.interactable = true;
            }
        }

        private void SetErrorColor()
        {
            foreach (var cell in _codeCells)
            {
                cell.SetErrorColor();
            }
        }

        private void SetStandartColor()
        {
            foreach (var cell in _codeCells)
            {
                cell.SetStandartColor();
            }
        }
    }
}