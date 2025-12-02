using Assets.Scripts.Models;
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

        public Kid Kid { get; private set; } 

        public void Initialize(Kid kid)
        {
            Kid = kid;
            //if (_avatarImage != null) _avatarImage.sprite = kid;
            if (_nameText != null) _nameText.text = Kid.Name;
        }

        public void OnItemClicked()
        {
            Debug.Log($"Клик по : {_nameText.text}");
        }


    }
}
