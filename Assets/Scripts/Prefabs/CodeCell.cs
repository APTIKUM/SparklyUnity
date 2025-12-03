using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Scripts.SceneManagers
{
    public class CodeCell : MonoBehaviour, IPointerClickHandler
    {
        private Color _standartColor = new(243f / 255f, 239f / 255f, 255f / 255f);
        private Color _errorColor = new(134f / 255f, 29f / 255f, 61f / 255f);

        private TMP_Text _text;

        public TMP_InputField HiddenInputField { get; set; }

        void Awake()
        {
            _text = GetComponentInChildren<TMP_Text>();

            SetEmpty();
        }

        public void SetEmpty()
        {
            if (_text != null)
            {
                _text.color = _standartColor;
                _text.text = "";
            }
        }

        public void SetText(string number)
        {
            if (_text != null)
            {
                _text.color = _standartColor;
                _text.text = number;
            }
        }

        public void SetErrorColor()
        {
            SetTextColor(_errorColor);
        }
        
        public void SetStandartColor()
        {
            SetTextColor(_standartColor);
        }
        private void SetTextColor(Color color)
        {
            if (_text != null)
            {
                _text.color = color;
            }
        }
        public void OnPointerClick(PointerEventData eventData)
        {
            if (HiddenInputField != null)
            {
                HiddenInputField.Select();
                HiddenInputField.ActivateInputField();
            }
        }
    }
}

