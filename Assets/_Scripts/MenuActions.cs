using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuAction : MonoBehaviour
{

    public void IniciaJogo()
    {
        if (AudioManager.instance != null)
            AudioManager.instance.StopEndSounds();
        
        GameController.Init();
        SceneManager.LoadScene("Game");

        if (AudioManager.instance != null)
            AudioManager.instance.PlayMusic(AudioManager.instance.gameMusic);
    }

    public void Menu()
    {
        if (AudioManager.instance != null)
            AudioManager.instance.StopEndSounds();
            
        SceneManager.LoadScene("MainMenu");

        if (AudioManager.instance != null)
            AudioManager.instance.PlayMusic(AudioManager.instance.menuMusic);
    }
}
