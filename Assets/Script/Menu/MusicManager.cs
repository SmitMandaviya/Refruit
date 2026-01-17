using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    // Singleton pour y accéder partout via MusicManager.instance
    public static MusicManager instance;

    private AudioSource audioSource;

    void Awake()
    {
        // Gestion du Singleton (Persistance)
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Récupération automatique de l'AudioSource
        audioSource = GetComponent<AudioSource>();
    }

    /// <summary>
    /// Joue une nouvelle musique. Si la musique est déjà la même, elle continue.
    /// </summary>
    public void PlayMusic(AudioClip clip, bool loop = true)
    {
        if (audioSource.clip == clip) return; // Évite de relancer si c'est déjà la même

        audioSource.clip = clip;
        audioSource.loop = loop;
        audioSource.Play();
    }

    /// <summary>
    /// Arrête la musique
    /// </summary>
    public void StopMusic()
    {
        audioSource.Stop();
    }

    /// <summary>
    /// Modifie le volume (utile pour les réglages d'options)
    /// </summary>
    public void SetVolume(float volume)
    {
        audioSource.volume = Mathf.Clamp01(volume);
    }
}