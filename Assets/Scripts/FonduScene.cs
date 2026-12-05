using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// À mettre sur l'objet racine "CanvasFondu" (qui doit rester coché).
// Utilisation : FonduScene.ChargerScene("NomDeLaScene");
// L'image noire (FondNoir, décochée au départ) apparaît doucement,
// la scène change, puis le noir disparaît doucement.
public class FonduScene : MonoBehaviour
{
    private static FonduScene instance;

    [Header("L'image noire (FondNoir), décochée dans la Hierarchy")]
    [SerializeField] private Image fondNoir;

    [Header("Durée de l'apparition du noir, en secondes")]
    [SerializeField] private float dureeFondu = 0.6f;

    [Header("Durée de la disparition du noir, en secondes")]
    [SerializeField] private float dureeSortie = 1.5f;

    [Header("Pause en plein noir après le chargement, en secondes")]
    [SerializeField] private float pauseNoir = 0.3f;

    private bool enCours;

    private void Awake()
    {
        // Si on revient dans le menu, la copie en trop se supprime toute seule
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject); // le fondu survit au changement de scène

        if (fondNoir != null)
        {
            RegleAlpha(0f);
            fondNoir.gameObject.SetActive(false);
        }
    }

    public static void ChargerScene(string nomScene)
    {
        if (instance == null || instance.fondNoir == null)
        {
            Debug.LogWarning("FonduScene : aucun fond noir branché, la scène est chargée sans transition.");
            SceneManager.LoadScene(nomScene);
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(nomScene))
        {
            Debug.LogWarning("FonduScene : la scène \"" + nomScene + "\" est introuvable. Ajoute-la dans File > Build Profiles > Scene List.");
            return;
        }

        if (instance.enCours) return;
        instance.StartCoroutine(instance.Transition(nomScene));
    }

    private IEnumerator Transition(string nomScene)
    {
        enCours = true;

        RegleAlpha(0f);
        fondNoir.gameObject.SetActive(true); // l'image noire bloque aussi les clics pendant la transition

        yield return Fondu(0f, 1f, dureeFondu);

        AsyncOperation chargement = SceneManager.LoadSceneAsync(nomScene);
        while (!chargement.isDone) yield return null;

        // On laisse la nouvelle scène se stabiliser avant de montrer quoi que ce soit
        yield return null;
        yield return new WaitForSecondsRealtime(pauseNoir);

        yield return Fondu(1f, 0f, dureeSortie);

        fondNoir.gameObject.SetActive(false);
        enCours = false;
    }

    private IEnumerator Fondu(float depart, float arrivee, float duree)
    {
        float temps = 0f;
        while (temps < duree)
        {
            // On plafonne le temps d'une image pour qu'un saccade ne saute pas tout le fondu
            temps += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            float t = Mathf.SmoothStep(0f, 1f, temps / duree);
            RegleAlpha(Mathf.Lerp(depart, arrivee, t));
            yield return null;
        }
        RegleAlpha(arrivee);
    }

    private void RegleAlpha(float alpha)
    {
        Color couleur = fondNoir.color;
        couleur.a = alpha;
        fondNoir.color = couleur;
    }
}