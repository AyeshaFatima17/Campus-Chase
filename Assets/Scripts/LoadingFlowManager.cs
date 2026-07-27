using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingFlowManager : MonoBehaviour
{
    public GameObject loaderPanel;
    public GameObject[] storyPanels;

    private int currentPanel = 0;

    void Start()
    {
        loaderPanel.SetActive(true);

        foreach (GameObject panel in storyPanels)
            panel.SetActive(false);

        Invoke(nameof(ShowFirstStory), 3f);
    }

    void ShowFirstStory()
    {
        loaderPanel.SetActive(false);
        storyPanels[0].SetActive(true);
    }

    public void ContinueStory()
    {
        storyPanels[currentPanel].SetActive(false);
        currentPanel++;

        if (currentPanel < storyPanels.Length)
            storyPanels[currentPanel].SetActive(true);
    }

    public void StartGame()
    {
        SceneManager.LoadScene("University");
    }
}