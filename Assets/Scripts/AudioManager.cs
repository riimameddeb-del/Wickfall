using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    // Clé de la sauvegarde du volume de la musique (réglé dans le menu Options)
    public const string CleVolumeMusique = "VolumeMusique";

    [Header("Musique du niveau (en boucle)")]
    [SerializeField] private AudioClip musique;
    [SerializeField, Range(0f, 1f)] private float volumeMusique = 0.35f;

    [Header("Effets sonores (laisse vide pour ne pas jouer de son)")]
    [SerializeField] private AudioClip sonAttaque;      // coup d'épée
    [SerializeField] private AudioClip sonCoupEnnemi;   // l'ennemi est touché
    [SerializeField] private AudioClip sonMortEnnemi;   // l'ennemi meurt
    [SerializeField] private AudioClip sonDegatsJoueur; // le golem est touché
    [SerializeField] private AudioClip sonMortJoueur;   // le golem meurt
    [SerializeField] private AudioClip sonBrasero;      // un brasero s'allume
    [SerializeField] private AudioClip sonGoutte;       // une goutte est ramassée
    [SerializeField] private AudioClip sonTir;          // le golem tire

    [SerializeField, Range(0f, 1f)] private float volumeEffets = 0.8f;

    private AudioSource sourceMusique;
    private AudioSource sourceEffets;

    // Volume choisi par le joueur dans les Options (entre 0 et 1, 1 par défaut)
    public static float VolumeMusiqueJoueur
    {
        get { return PlayerPrefs.GetFloat(CleVolumeMusique, 1f); }
    }

    void Awake()
    {
        Instance = this;

        sourceMusique = gameObject.AddComponent<AudioSource>();
        sourceMusique.clip = musique;
        sourceMusique.loop = true;
        sourceMusique.playOnAwake = false;
        sourceMusique.spatialBlend = 0f;

        sourceEffets = gameObject.AddComponent<AudioSource>();
        sourceEffets.playOnAwake = false;
        sourceEffets.spatialBlend = 0f;

        AppliquerVolumeMusique();
    }

    void Start()
    {
        if (musique != null) sourceMusique.Play();
    }

    private void AppliquerVolumeMusique()
    {
        if (sourceMusique != null)
            sourceMusique.volume = volumeMusique * VolumeMusiqueJoueur;
    }

    // Appelée par le slider du menu Options
    public static void ChangerVolumeMusique(float valeur)
    {
        valeur = Mathf.Clamp01(valeur);
        PlayerPrefs.SetFloat(CleVolumeMusique, valeur);
        PlayerPrefs.Save();

        // Si une musique joue dans cette scène, elle change tout de suite
        if (Instance != null) Instance.AppliquerVolumeMusique();
    }

    private void Jouer(AudioClip clip)
    {
        if (clip != null) sourceEffets.PlayOneShot(clip, volumeEffets);
    }

    // ----- Fonctions à appeler depuis les autres scripts -----

    public static void JouerAttaque()
    {
        if (Instance != null) Instance.Jouer(Instance.sonAttaque);
    }

    public static void JouerCoupEnnemi()
    {
        if (Instance != null) Instance.Jouer(Instance.sonCoupEnnemi);
    }

    public static void JouerMortEnnemi()
    {
        if (Instance != null) Instance.Jouer(Instance.sonMortEnnemi);
    }

    public static void JouerDegatsJoueur()
    {
        if (Instance != null) Instance.Jouer(Instance.sonDegatsJoueur);
    }

    public static void JouerMortJoueur()
    {
        if (Instance == null) return;
        Instance.sourceMusique.Stop(); // la musique s'arrête quand le golem meurt
        Instance.Jouer(Instance.sonMortJoueur);
    }

    public static void JouerBrasero()
    {
        if (Instance != null) Instance.Jouer(Instance.sonBrasero);
    }

    public static void JouerGoutte()
    {
        if (Instance != null) Instance.Jouer(Instance.sonGoutte);
    }

    public static void JouerTir()
    {
        if (Instance != null) Instance.Jouer(Instance.sonTir);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}