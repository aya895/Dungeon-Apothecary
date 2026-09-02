using System;
using UnityEngine;
using UnityEngine.SceneManagement;

#if UNITY_EDITOR
using UnityEditor;
#endif


public class MenuUIHandler : MonoBehaviour
{
    public static event Action OnPlayClicked;
    public static event Action OnScoreUpdate;

    public void PlayClicked()
    {
        OnPlayClicked?.Invoke();
        SceneManager.LoadScene(0);
    }

    public void QuitClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

    private void UpdateScore()
    {

    }
}
