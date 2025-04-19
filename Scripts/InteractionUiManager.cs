using UnityEngine;
using TMPro;

public class InteractionUIManager : MonoBehaviour
{
    public static InteractionUIManager Instance;

    public GameObject promptUI;
    public TMP_Text promptText;

    private GameObject currentSource; // ← qui a demandé l'affichage ?

    private void Awake()
    {
        Instance = this;

        if (promptUI != null)
            promptUI.SetActive(false);
    }

    public void Show(string message, GameObject source)
    {
        promptText.text = message;
        promptUI.SetActive(true);
        currentSource = source;
    }

    public void Hide(GameObject source)
    {
        // On cache seulement si celui qui demande à cacher est celui qui avait affiché
        if (currentSource == source)
        {
            promptUI.SetActive(false);
            currentSource = null;
        }
    }
}
 