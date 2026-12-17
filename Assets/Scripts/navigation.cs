using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class navigation : MonoBehaviour
{
    [Header("Panel")]
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject finishPanel;

    [Header("Teks Hasil")]
    public TMP_Text nilai_T;
    public TMP_Text predikat_T;

    [Header("Referensi")]
    public soalmanager manager;

    void Awake()
    {
        if (manager == null) manager = FindObjectOfType<soalmanager>();
        Time.timeScale = 1f;
    }

    public void Pause()
    {
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void Resume()
    {
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    public void TogglePause()
    {
        if (Time.timeScale <= 0f) Resume();
        else Pause();
    }

    public void MainLagi()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Mulai()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("gameplay");
    }

    public void Menu()
    {
        Time.timeScale = 1f;
        if (SceneExists("menu")) SceneManager.LoadScene("menu");
        else SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Keluar()
    {
        Time.timeScale = 1f;
        Application.Quit();
    }

    public void TampilkanGameOver()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    public void TampilkanCongratulation()
    {
        if (finishPanel != null) finishPanel.SetActive(true);
        int nilai = manager != null ? manager.GetSkor() : 0;
        if (nilai_T != null) nilai_T.text = "NILAI KAMU: " + nilai;
        if (predikat_T != null) predikat_T.text = Predikat(nilai);
    }

    public static string Predikat(int nilai)
    {
        if (nilai >= 100) return "SEMPURNA";
        if (nilai >= 80) return "SANGAT BAIK";
        if (nilai >= 60) return "CUKUP BAIK";
        if (nilai >= 40) return "CUKUP";
        return "BELAJAR LAGI";
    }

    private bool SceneExists(string sceneName)
    {
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            string name = System.IO.Path.GetFileNameWithoutExtension(path);
            if (name == sceneName) return true;
        }
        return false;
    }
}
