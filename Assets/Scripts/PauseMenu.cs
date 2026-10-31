using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public Slider volumeSlider;
    public TextMeshProUGUI volumeLabel;

    private bool isPaused = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);

        // Use the same saved volume as the main menu Settings
        float savedVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        AudioListener.volume = savedVolume;
        if (volumeSlider != null) volumeSlider.SetValueWithoutNotify(savedVolume);
        UpdateVolumeLabel(savedVolume);
    }

    // Update is called once per frame
    void Update()
    {
        // ESC toggles the pause menu
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    // Called by the PAUSE button and the ESC key
    public void Pause()
    {
        // Don't pause on the game over screen
        if (GameManager.Instance != null && GameManager.Instance.isGameOver) return;

        // Don't pause while choosing a synergy card (that screen already pauses the game)
        if (SynergyCardManager.Instance != null && SynergyCardManager.Instance.cardPanel != null
            && SynergyCardManager.Instance.cardPanel.activeSelf) return;

        isPaused = true;
        pausePanel.SetActive(true);
        Time.timeScale = 0f; // freeze the game
    }

    // Called by the RESUME button and the ESC key
    public void Resume()
    {
        isPaused = false;
        pausePanel.SetActive(false);
        Time.timeScale = 1f; // unfreeze
    }

    // Called by the volume slider (0 = mute, 1 = full)
    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("MasterVolume", value); // shared with main menu Settings
        UpdateVolumeLabel(value);
    }

    // Called by the MAIN MENU button
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

        void UpdateVolumeLabel(float value)
    {
        if (volumeLabel == null) return;

        // 20 signal bars: orange = on, dark grey = off (matches the main menu Settings)
        int totalBars = 20;
        int onBars = Mathf.RoundToInt(value * totalBars);

        string bars = "<color=#FFA130>" + new string('|', onBars) + "</color>"
                    + "<color=#3A4550>" + new string('|', totalBars - onBars) + "</color>";

        volumeLabel.text = "VOLUME   " + bars + "   " + Mathf.RoundToInt(value * 100) + "%";
    }
}