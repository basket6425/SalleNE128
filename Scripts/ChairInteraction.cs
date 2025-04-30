using UnityEngine;

public class ChairInteraction : MonoBehaviour
{
    // Point où le joueur s'assoit
    public Transform seatPoint;

    // Distance maximale pour interagir avec la chaise
    public float interactionDistance = 2f;

    // Message affiché pour l'interaction
    public string promptMessage = "Appuyez sur 'E' pour vous asseoir";

    // Référence à l'armature du joueur
    private Transform playerArmature;

    // Composant CharacterController du joueur
    private CharacterController controller;

    // Composant Animator du joueur
    private Animator animator;

    // Indique si le joueur est assis
    private bool isSitting = false;

    // Gestionnaire d'entrées du joueur
    private StarterAssets.StarterAssetsInputs playerInput;

    // Position du joueur avant de s'asseoir
    private Vector3 playerArmatureBeforeSitting;
    
    // Rotation verrouillée du joueur lorsqu'il est assis
    private Quaternion lockedRotation;

    void Start()
    {
        // Initialisation des composants nécessaires
        GameObject playerObject = GameObject.FindWithTag("Player");

        if (playerObject != null)
        {
            playerArmature = playerObject.transform;
            controller = playerObject.GetComponent<CharacterController>();
            animator = playerObject.GetComponent<Animator>();
            playerInput = playerObject.GetComponent<StarterAssets.StarterAssetsInputs>();
        }
        else
        {
            Debug.LogError("❌ Aucun objet avec le tag 'Player' trouvé dans la scène.");
        }
    }

    void Update()
    {
        // Calcul de la distance entre le joueur et la chaise
        float distance = Vector3.Distance(transform.position, playerArmature.position);

        if (isSitting)
        {
            // Verrouille la rotation du joueur et désactive les mouvements
            playerArmature.rotation = lockedRotation;
            playerInput.move = Vector2.zero;
            playerInput.sprint = false;
        }

        if (distance <= interactionDistance)
        {
            if (!isSitting)
            {
                // Affiche le message pour s'asseoir si le joueur est proche
                InteractionUIManager.Instance.Show(promptMessage, gameObject);

                if (Input.GetKeyDown(KeyCode.E))
                    Sit(); 
            }
            else
            {
                // Affiche le message pour se lever si le joueur est déjà assis
                InteractionUIManager.Instance.Show("Appuyez sur 'E' pour vous lever", gameObject);

                if (Input.GetKeyDown(KeyCode.E))
                    StandUp(); 
            }
        }
        else
        {
            // Cache l'interface d'interaction si le joueur est trop loin
            InteractionUIManager.Instance.Hide(gameObject);
        }
    }

    void Sit()
    {
        // Sauvegarde la position du joueur avant de s'asseoir
        playerArmatureBeforeSitting = playerArmature.position;

        isSitting = true;
        // Désactive le CharacterController pour éviter les mouvements
        controller.enabled = false;

        // Positionne et oriente le joueur sur le siège
        playerArmature.position = seatPoint.position;
        playerArmature.rotation = seatPoint.rotation;

        // Verrouille la rotation actuelle
        lockedRotation = playerArmature.rotation;

        // Active l'animation d'assise
        animator.SetBool("IsSitting", true);
    }

    void StandUp()
    {
        // Replace le joueur à sa position initiale
        playerArmature.position = playerArmatureBeforeSitting;
        isSitting = false;
        // Réactive le CharacterController
        controller.enabled = true;

        // Désactive l'animation d'assise
        animator.SetBool("IsSitting", false);
    }
}
