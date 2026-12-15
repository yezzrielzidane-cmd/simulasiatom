using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SimulationUI : MonoBehaviour
{
    [Header("UI Components")]
    public GameObject infoPanel;
    public TMP_Text pauseButtonText;

    private bool isPaused = false;

    // Menampilkan atau menyembunyikan informasi
    public void ToggleInfo()
    {
        infoPanel.SetActive(!infoPanel.activeSelf);
    }

    // Menghentikan atau menjalankan simulasi
    public void TogglePause()
    {
        isPaused = !isPaused;

        Time.timeScale = isPaused ? 0f : 1f;

        pauseButtonText.text = isPaused
            ? "LANJUTKAN"
            : "PAUSE SIMULASI";
    }

    // Mengulang simulasi
    public void ResetSimulation()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}