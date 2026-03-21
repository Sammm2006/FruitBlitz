using UnityEngine;

public class UIManager : MonoBehaviour
{
    public string mainMenuSceneName;
    public string gameSceneName;
    public GameObject gameOverScreen;
    public GameObject pauseMenu;
    private bool isPaused = false;
    public GameObject infoScreenObj;
    public GameObject[] windows;
    public GameObject howtoplaywindow;
    public AudioClip buttonSound;

    public void Retry()
    {
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(gameSceneName);
    }

    public void GameOver()
    {
        Invoke(nameof(GameOverWait), 1.5f);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        UnityEngine.SceneManagement.SceneManager.LoadScene(mainMenuSceneName);
    }

    public void infoScreen()
    {
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        infoScreenObj.SetActive(true);
    }
    public void closeInfoScreen()
    {
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        infoScreenObj.SetActive(false);
    }

    public void Play()
    {
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        UnityEngine.SceneManagement.SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        Application.Quit();
    }



    private void GameOverWait()
    {
        gameOverScreen.SetActive(true);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void ResumeGame()
    {

        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        isPaused = false;
    }

    public void RetryPause(string gameSceneName)
    {

        Time.timeScale = 1f; // Resume time before reload
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        UnityEngine.SceneManagement.SceneManager.LoadScene(gameSceneName);
    }

    public void OpenAppleWindow()
    {
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        windows[0].SetActive(true);
    }

    public void OpenRottenWindow()
    {
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        windows[1].SetActive(true);
    }

    public void OpenBombWindow()
    {
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        windows[2].SetActive(true);
    }

    public void RockWindow()
    {
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        windows[3].SetActive(true);
    }

    public void OpenPlayerWindow()
    {
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        windows[4].SetActive(true);
    }

    public void OpenMedPackWindow()
    {
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        windows[5].SetActive(true);
    }

    public void OpenBackGroundWindow()
    {
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        windows[6].SetActive(true);
    }

    public void CloseAppleWindow()
    {
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        windows[0].SetActive(false);
    }

    public void CloseRottenWindow()
    {
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        windows[1].SetActive(false);
    }

    public void CloseBombWindow()
    {
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        windows[2].SetActive(false);
    }

    public void CloseRockWindow()
    {
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        windows[3].SetActive(false);
    }

    public void ClosePlayerWindow()
    {
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        windows[4].SetActive(false);
    }

    public void CloseMedPackWindow()
    {
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        windows[5].SetActive(false);
    }

    public void CloseBackGroundWindow()
    {
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        windows[6].SetActive(false);
    }

    public void howtoplay()
    {
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);

        howtoplaywindow.SetActive(true);

    }

    public void closehowtoplay()
    {
        AudioSource.PlayClipAtPoint(buttonSound, Camera.main.transform.position);
        howtoplaywindow.SetActive(false);
    }

}
