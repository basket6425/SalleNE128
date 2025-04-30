using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class DanceZone : MonoBehaviour
{
    // Message affiché à l'utilisateur pour l'inviter à interagir
    public string promptMessage = "Appuyez sur 'R' pour une surprise";

    // Source audio pour jouer la musique
    public AudioSource musicSource;

    // Référence au transform de l'armature du joueur (pour accéder à l'Animator)
    private Transform playerArmature;

    // Indique si le joueur est dans la zone
    private bool playerInZone = false;

    // Indique si le joueur est en train de danser
    private bool isDancing = false;

    // Référence à l'Animator pour contrôler les animations
    private Animator animator;

    void Start()
    {
        GameObject playerObject = GameObject.FindWithTag("Player");

        if (playerObject != null)
        {
            playerArmature = playerObject.transform;
        }
        else
        {
            Debug.LogError("❌ Aucun objet avec le tag 'Player' trouvé dans la scène.");
        }

    }

    // Méthode appelée lorsqu'un objet entre dans le trigger
    void OnTriggerEnter(Collider other)
    {
        // Récupère l'Animator de l'armature du joueur
        animator = playerArmature.GetComponent<Animator>();
        // Indique que le joueur est dans la zone
        playerInZone = true;
    }

    // Méthode appelée lorsqu'un objet sort du trigger
    void OnTriggerExit(Collider other)
    {
        // Indique que le joueur n'est plus dans la zone
        playerInZone = false;
        
        // Si le joueur dansait, arrête la danse
        if (isDancing)
            StopDancing();

        // Cache l'interface d'interaction
        InteractionUIManager.Instance.Hide(gameObject);
    }

    // Méthode appelée à chaque frame
    void Update()
    {
        // Si le joueur n'est pas dans la zone, ne rien faire
        if (!playerInZone) return;

        // Si le joueur appuie sur 'R', démarre ou arrête la danse
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (isDancing)
                StopDancing();
            else
                StartDancing();
        }

        // Si le joueur est en train de danser, permet de changer les animations de danse
        if (isDancing)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
                animator.Play("Dance1");

            if (Input.GetKeyDown(KeyCode.Alpha2))
                animator.Play("Dance2");

            if (Input.GetKeyDown(KeyCode.Alpha3))
                animator.Play("Dance3");

            if (Input.GetKeyDown(KeyCode.Alpha4))
                animator.Play("Dance4");
        }

        // Affiche un message d'interaction à l'utilisateur
        InteractionUIManager.Instance.Show(
            isDancing ? "Appuyez sur '1', '2', '3', '4' pour danser\nAppuyez sur 'R' pour arrêter" : promptMessage,
            gameObject
        );
    }

    // Démarre la danse
    void StartDancing()
    {
        isDancing = true; // Active l'état de danse
        musicSource.Play(); // Joue la musique
        animator.Play("Dance3"); // Joue une animation de danse par défaut
    }

    // Arrête la danse
    void StopDancing()
    {
        isDancing = false; // Désactive l'état de danse
        musicSource.Stop(); // Arrête la musique
        animator.Play("Idle Walk Run Blend"); // Retourne à l'animation Idle ou de base
        InteractionUIManager.Instance.Hide(gameObject); // Cache l'interface d'interaction
    }
}
