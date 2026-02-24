using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Main : MonoBehaviour
{
    public void Back()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }
    public void QuitGame()
    {
    Application.Quit();
    }
    public string Url;

    public void Open()
        {
            Application.OpenURL("https://ashkanrezaei5050.ir");
        }
    bool isMute;
    public void Mute ()
       {
        isMute = !isMute;
        AudioListener.volume =  isMute ? 0 : 1;
       }
}
