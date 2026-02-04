using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class SettingPanel : MonoBehaviour
{
    public GameObject settingPanel;
    public VideoPlayer videoPlayer;

    public int jc_ind = 0;

    private List<Joycon> joycons;
    // Start is called before the first frame update
    void Start()
    {
        joycons = JoyconManager.Instance.j;
    }

    // Update is called once per frame
    void Update()
    {
        // Check all connected Joycons
        if (joycons != null && joycons.Count > 0)
        {
            Joycon j = joycons [jc_ind];

            if (j.GetButtonDown(Joycon.Button.SHOULDER_2))
            {
                Debug.Log("Shoulder button 2 pressed");
                if (!settingPanel.activeSelf) {
                    TogglePanel();
                }
            }
            if (j.GetButtonDown(Joycon.Button.DPAD_UP))
            {
                Debug.Log("button up pressed");
                if (settingPanel.activeSelf) {
                    BackToMenu();
                }
            }
            if (j.GetButtonDown(Joycon.Button.DPAD_DOWN))
            {
                Debug.Log("button down pressed");
                if (settingPanel.activeSelf) {
                    TogglePanel();
                }
            }
        }
    }

    public void TogglePanel()
    {
        if(settingPanel.activeSelf)
        {
            videoPlayer.Play();
            settingPanel.SetActive(false);
        } else
        {
            videoPlayer.Pause();
            settingPanel.SetActive(true);
        }
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
