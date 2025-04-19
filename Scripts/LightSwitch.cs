using UnityEngine;

public class LightSwitch : MonoBehaviour
{
    public Transform rootLamps;
    public float interactionDistance = 3f;
    public string promptMessage = "Appuyez sur E pour allumer/éteindre";
    public Transform player;

    private GameObject[] spotLights;

    void Start()
    {
        spotLights = GetSpotLightsUnderRoot(rootLamps);
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= interactionDistance)
        {
            InteractionUIManager.Instance.Show(promptMessage, gameObject);

            if (Input.GetKeyDown(KeyCode.E))
                ToggleSpotLights();
        }
        else
        {
            InteractionUIManager.Instance.Hide(gameObject);
        }
    }

    void ToggleSpotLights()
    {
        foreach (GameObject lightObj in spotLights)
            lightObj.SetActive(!lightObj.activeSelf);
    }

    GameObject[] GetSpotLightsUnderRoot(Transform root)
    {
        var allChildren = root.GetComponentsInChildren<Transform>(true);
        var spotLightsList = new System.Collections.Generic.List<GameObject>();

        foreach (Transform t in allChildren)
        {
            if (t.name == "Spot Light")
                spotLightsList.Add(t.gameObject);
        }

        return spotLightsList.ToArray();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
    }
}
