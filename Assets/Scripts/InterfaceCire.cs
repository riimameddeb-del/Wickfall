using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InterfaceCire : MonoBehaviour
{
    public Cire cire;
    public Slider barre;
    public TMP_Text texte;
    public TMP_Text texteProgression;

    void Start()
    {
        if (cire == null) cire = FindFirstObjectByType<Cire>();
    }

    void Update()
    {
        if (cire == null) return;

        if (barre != null)
            barre.value = cire.cire / cire.cireMax;

        if (texte != null)
            texte.text = "Cire : " + Mathf.CeilToInt(cire.cire) + " / " + Mathf.CeilToInt(cire.cireMax);

        if (texteProgression != null)
            texteProgression.text = "Gouttes : " + cire.objetsRamasses + " / " + cire.objetsTotal;
    }
}