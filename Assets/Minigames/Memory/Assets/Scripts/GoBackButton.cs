using Assets.Scripts.App;
using UnityEngine;

public class GoBackButton : MonoBehaviour
{
    public void GoBack()
        => SceneLoader.GoBack();
}
