using Assets.Scripts.App;
using Assets.Scripts.Models;
using Assets.Scripts.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Prefabs
{
    public class KidMiniProfileButton : MonoBehaviour
    {
        [SerializeField] 
        private Image _avatarImage;

        [SerializeField]
        private TextMeshProUGUI _nameText;

        private Image _buttonBackground;

        private Color _backgroundColor = new (243f / 255f, 239f / 255f, 255f / 255f);

        public Kid Kid { get; private set; }

        void Awake()
        {
            _buttonBackground = GetComponent<Image>();
        }

        public void Initialize(Kid kid)
        {
            Kid = kid;
            
            if (_nameText != null) _nameText.text = Kid.Name;

            if (_buttonBackground != null)
            {
                //_buttonBackground.color = ColorHasher.GetHashedColor(Kid.Id, _buttonBackground.color);
                _buttonBackground.color = ColorHasher.GetHashedColorDifferent(Kid.Id, _buttonBackground.color);
            }
        }

        public void OnItemClicked()
        {
            Debug.Log($"Клик по : {_nameText.text}");
            AuthParentService.Instance.SelectedKid = Kid;
            SceneLoader.GoToKidProfileScene();
        }


    }
}
