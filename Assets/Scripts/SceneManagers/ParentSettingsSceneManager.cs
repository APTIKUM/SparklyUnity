using Assets.Scripts.App;
using UnityEngine;

public class ParentSettingsSceneManager : MonoBehaviour
{
    public void GoToParentProfileScene()
        => SceneLoader.GoToParentProfileScene();

    public void GoToParentFamilyScene()
        => SceneLoader.GoToParentFamilyScene();
}
