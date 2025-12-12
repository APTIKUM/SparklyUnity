using Assets.Scripts.App;
using Assets.Scripts.Services;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KidGamesSceneManager : MonoBehaviour
{
    [SerializeField] TMP_Text _balanceText;
    [SerializeField] Button _memoryButton;
    [SerializeField] TMP_Text _memoryPriceText;

    [SerializeField] int _memoryPrice = 10;

    private void Awake()
    {
        _balanceText.text = KidService.Instance.CurrentKid.GameBalance.ToString();
        _memoryButton.onClick.AddListener(() => TryLaunchGame(_memoryPrice, SceneLoader.GoToMemoryGame));
        _memoryPriceText.text = _memoryPrice.ToString();
    }

    private async void TryLaunchGame(int price, Action goToGameScene)
    {
        if (KidService.Instance.CurrentKid.GameBalance >= price)
        {
            await KidService.Instance.UpdateCurrentKidAsync(new { GameBalance = KidService.Instance.CurrentKid.GameBalance - price });
            
            _balanceText.text = (KidService.Instance.CurrentKid.GameBalance - price).ToString();
            
            goToGameScene();
        }
    }

}
