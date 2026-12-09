using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private string gameSceneName = "Game";
    [SerializeField] private float clickDelay = 0.25f;

    private void Start()
    {
        settingsPanel.SetActive(false);
    }

    public void PlayGame()
    {
        DOVirtual.DelayedCall(clickDelay, () => SceneManager.LoadScene(gameSceneName)).SetUpdate(true);
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    public void QuitGame()
    {

#if UNITY_EDITOR

        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
