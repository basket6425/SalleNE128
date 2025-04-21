using UnityEngine;
using TMPro;

// Classe qui gère l'affichage des messages d'interaction dans l'interface utilisateur
public class InteractionUIManager : MonoBehaviour
{
    // Instance statique pour permettre un accès global au gestionnaire
    public static InteractionUIManager Instance;

    // Référence à l'objet UI qui affiche le message d'interaction
    public GameObject promptUI;

    // Texte affiché dans l'interface utilisateur
    public TMP_Text promptText;

    // Référence à la source actuelle qui a demandé l'affichage du message
    private GameObject currentSource;

    // Méthode appelée au démarrage du script
    private void Awake()
    {
        Instance = this;

        // Désactive l'UI d'interaction au démarrage si elle est définie
        if (promptUI != null)
            promptUI.SetActive(false);
    }

    // Affiche un message d'interaction avec une source spécifique
    public void Show(string message, GameObject source)
    {

        promptText.text = message;
        promptUI.SetActive(true);

        // Enregistre la source qui a demandé l'affichage
        currentSource = source;
    }

    // Cache l'UI d'interaction si la source correspond à celle qui l'a affichée
    public void Hide(GameObject source)
    {
        // Vérifie si la source qui demande à cacher est la même que celle qui a affiché
        if (currentSource == source)
        {
            // Désactive l'UI d'interaction
            promptUI.SetActive(false);

            // Réinitialise la source actuelle
            currentSource = null;
        }
    }
}