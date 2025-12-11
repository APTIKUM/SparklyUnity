using Assets.Scripts.App;
using Assets.Scripts.Services;
using UnityEngine;

public class KidSettingsSceneManager : MonoBehaviour
{
    public void Logout()
    {
        KidService.Instance.Logout();
        SceneLoader.GoToWelcomeScene();
    }
}
