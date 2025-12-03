using Assets.Scripts.App;
using Assets.Scripts.Prefabs;
using Assets.Scripts.Services;
using UnityEngine;
using UnityEngine.UI;


namespace Assets.Scripts.SceneManagers
{
    public class ParentFamilySceneManager : MonoBehaviour
    {
        [SerializeField] private GameObject _kidMiniProfileButtonPrefab; 
        [SerializeField] private Transform _contentParent;
        [SerializeField] private Button _goBackButton;
        [SerializeField] private Button _addKidButton;

        private void Awake()
        {
            SetupButtons();
            CreateKidMiniProfileButtons();
        }

        private void SetupButtons()
        {
            if (_goBackButton != null)
            {
                _goBackButton.onClick.AddListener(SceneLoader.GoBack);
            }

            if (_addKidButton != null)
            {
                _addKidButton.onClick.AddListener(OnAddKidButtonClick);
            }
        }

        private async void OnAddKidButtonClick()
        {
            await AuthParentService.Instance.CreateKidAsync();
            CreateKidMiniProfileButtons();
        }

        private void CreateKidMiniProfileButtons()
        {
            ClearContent();
            foreach (var kid in AuthParentService.Instance.Kids)
            {
                GameObject newKidButton = Instantiate(_kidMiniProfileButtonPrefab, _contentParent);
                
                if (newKidButton.TryGetComponent<KidMiniProfileButton>(out var kidButtonItem))
                {
                    kidButtonItem.Initialize(kid);
                }
            }
        }

        private void ClearContent()
        {
            foreach (Transform child in _contentParent)
            {
                Destroy(child.gameObject);
            }
        }

        
    }
}
