using UnityEngine;

public class ChairInteraction : MonoBehaviour
{
    public Transform seatPoint;
    public float interactionDistance = 2f;
    public string promptMessage = "Appuyez sur E pour vous asseoir";
    public Transform player;

    private CharacterController controller;
    private bool isSitting = false;

    void Start()
    {
        controller = player.GetComponent<CharacterController>();
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if (!isSitting && distance <= interactionDistance)
        {
            InteractionUIManager.Instance.Show(promptMessage, gameObject);

            if (Input.GetKeyDown(KeyCode.E))
                Sit();
        }
        else if (!isSitting)
        {
            InteractionUIManager.Instance.Hide(gameObject);
        }

        if (isSitting && Input.GetKeyDown(KeyCode.E))
            StandUp();
    }


    void Sit()
    {
        isSitting = true;

        if (controller != null)
            controller.enabled = false;

        // Position assise : on place le joueur un peu plus bas
        Vector3 sitPosition = seatPoint.position;
        sitPosition.y += 0.1f; 

        player.position = sitPosition;
        player.rotation = seatPoint.rotation;

        InteractionUIManager.Instance.Show("Appuyez sur E pour vous lever", gameObject);
    }


    void StandUp()
    {
        isSitting = false;

        if (controller != null)
            controller.enabled = true;

        InteractionUIManager.Instance.Hide(gameObject);
    }

}
