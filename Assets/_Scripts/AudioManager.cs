using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource musicSource;
    public AudioSource sfxSource;

    public AudioClip winSound;
    public AudioClip loseSound;
    public AudioClip menuMusic;
    public AudioClip gameMusic;

    void Start()
    {
        HandleSceneMusic(SceneManager.GetActiveScene().name);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        HandleSceneMusic(scene.name);
    }

    void HandleSceneMusic(string sceneName)
    {
        if (sceneName == "MainMenu")
        {
            PlayMusic(menuMusic);
        }
        else if (sceneName == "Game")
        {
            PlayMusic(gameMusic);
        }
    }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayMusic(AudioClip clip)
    {
        if (musicSource.clip == clip && musicSource.isPlaying)
            return;

        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlayWin()
    {
        musicSource.Stop();
        sfxSource.PlayOneShot(winSound);
    }

    public void PlayLose()
    {
        musicSource.Stop();
        sfxSource.PlayOneShot(loseSound);
    }

    public void StopEndSounds()
    {
        if (sfxSource.isPlaying)
            sfxSource.Stop();
    }
}