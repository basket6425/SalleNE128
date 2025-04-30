using UnityEngine;

public class LightSwitch : MonoBehaviour
{
    // Référence au transform contenant les lampes
    public Transform rootLamps;

    // Distance maximale pour interagir avec l'interrupteur
    public float interactionDistance = 3f;

    // Message d'invite affiché à l'utilisateur
    public string promptMessage = "Appuyez sur 'E' pour interagir";

    // Référence au transform du joueur (armature)
    private Transform playerArmature;

    // Matériau des lampes pour changer leur couleur d'émission
    public Material lampMaterial;

    // Tableau contenant les objets "Spot Light" sous rootLamps
    private GameObject[] spotLights;

    void Start()
    {
        GameObject playerObject = GameObject.FindWithTag("Player");

        if (playerObject != null)
        {
            playerArmature = playerObject.transform;
            // Initialisation des lampes en récupérant tous les "Spot Light" sous rootLamps
            spotLights = GetSpotLightsUnderRoot(rootLamps);
        } else
        {
            Debug.LogError("❌ Aucun objet avec le tag 'Player' trouvé dans la scène.");
        }

    }

    void Update()
    {
        // Calcul de la distance entre l'interrupteur et le joueur
        float distance = Vector3.Distance(transform.position, playerArmature.position);

        // Si le joueur est à portée d'interaction
        if (distance <= interactionDistance)
        {
            // Affiche le message d'interaction
            InteractionUIManager.Instance.Show(promptMessage, gameObject);

            // Si le joueur appuie sur la touche 'E', bascule l'état des lampes
            if (Input.GetKeyDown(KeyCode.E))
                ToggleSpotLights();
        }
        else
        {
            // Cache le message d'interaction si le joueur est hors de portée
            InteractionUIManager.Instance.Hide(gameObject);
        }
    }

    void ToggleSpotLights()
    {
        // Détermine le nouvel état des lampes (inverse de l'état actuel)
        bool newState = !spotLights[0].activeSelf;

        // Active ou désactive toutes les lampes
        foreach (GameObject lightObj in spotLights)
            lightObj.SetActive(newState);

        // Change la couleur d'émission des lampes si un matériau est défini
        if (lampMaterial != null)
        {
            if (newState)
                lampMaterial.SetColor("_EmissionColor", Color.white); // Lumière allumée
            else
                lampMaterial.SetColor("_EmissionColor", Color.black); // Lumière éteinte

            // Met à jour l'éclairage global pour refléter le changement
            DynamicGI.SetEmissive(GetComponent<Renderer>(), lampMaterial.GetColor("_EmissionColor"));
        }
    }

    // Méthode pour récupérer tous les objets "Spot Light" sous un transform racine donné
    GameObject[] GetSpotLightsUnderRoot(Transform root)
    {
        // Récupère tous les enfants du transform racine, y compris les désactivés
        var allChildren = root.GetComponentsInChildren<Transform>(true);

        // Liste temporaire pour stocker les objets "Spot Light"
        var spotLightsList = new System.Collections.Generic.List<GameObject>();

        // Parcourt tous les enfants pour trouver ceux nommés "Spot Light"
        foreach (Transform t in allChildren)
        {
            if (t.name == "Spot Light") // Vérifie si le nom de l'objet est "Spot Light"
                spotLightsList.Add(t.gameObject); // Ajoute l'objet à la liste
        }

        // Retourne la liste des "Spot Light" sous forme de tableau
        return spotLightsList.ToArray();
    }

    // Dessine une sphère dans l'éditeur pour visualiser la portée d'interaction
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
    }
}
