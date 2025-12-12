using Assets.Scripts.App;
using Assets.Scripts.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KidGamesSceneManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] TMP_Text _balanceText;
    [SerializeField] Button _memoryButton;


    private void Awake()
    {
        _balanceText.text = KidService.Instance.CurrentKid.GameBalance.ToString();
        _memoryButton.onClick.AddListener(SceneLoader.GoToMemoryGame);
    }


}
