using Assets.Scripts.Services;
using TMPro;
using UnityEngine;

public class KidGamesSceneManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] TMP_Text _balanceText;

    private void Awake()
    {
        _balanceText.text = KidService.Instance.CurrentKid.GameBalance.ToString();
    }
}
