using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Scripts.SceneManagers
{
    public class DaySelectButtonPrefab : MonoBehaviour
    {
        private Color _standartColor = new(243f / 255f, 239f / 255f, 255f / 255f);
        private Color _errorColor = new(134f / 255f, 29f / 255f, 61f / 255f);

        private TMP_Text _text;

        public TMP_InputField HiddenInputField { get; set; }

        void Awake()
        {
            _text = GetComponentInChildren<TMP_Text>();
        }
    }
}

