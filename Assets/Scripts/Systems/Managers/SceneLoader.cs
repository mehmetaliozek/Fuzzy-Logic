using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [field: SerializeField]
    private CanvasGroup CanvasGroup { get; set; }

    public void Fade()
    {
        CanvasGroup.DOFade(1, 0.5f).OnStart(() =>
        {
            CanvasGroup.blocksRaycasts = true;
        });
    }

    public void LoadScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    public async void LoadAsyncScene(int sceneIndex)
    {
        await SceneManager.LoadSceneAsync(sceneIndex);
    }

    public void Exit()
    {
        Application.Quit();
    }
}