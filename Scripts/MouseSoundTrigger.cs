using UnityEngine;

public class MouseSoundTrigger : MonoBehaviour
{
    public float triggerDistance = 3f;
    public float stopDelay = 5f;
    public float fadeDuration = 1.5f; // Durée du fondu

    public AudioSource audioSource;

    private Transform player;
    private float timeSinceExit = 0f;
    private bool playerIsInRange = false;
    private bool isFadingOut = false;
    private float initialVolume;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
        else
            Debug.LogWarning("Aucun objet avec le tag 'Player' trouvé.");

        if (audioSource == null)
        {
            Debug.LogError("AudioSource non assigné dans l'inspecteur.");
            return;
        }

        initialVolume = audioSource.volume;
    }

    void Update()
    {
        if (player == null || audioSource == null) return;

        float distance = Vector3.Distance(transform.position, player.position);
        bool isInRange = distance <= triggerDistance;

        if (isInRange)
        {
            if (!audioSource.isPlaying)
            {
                audioSource.volume = initialVolume;
                audioSource.Play();
            }

            // Reset tout
            timeSinceExit = 0f;
            playerIsInRange = true;
            isFadingOut = false;
        }
        else if (playerIsInRange)
        {
            timeSinceExit += Time.deltaTime;

            if (timeSinceExit >= stopDelay && !isFadingOut)
            {
                StartCoroutine(FadeOut());
                playerIsInRange = false;
            }
        }
    }

    System.Collections.IEnumerator FadeOut()
    {
        isFadingOut = true;
        float startVolume = audioSource.volume;

        float t = 0f;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            audioSource.volume = Mathf.Lerp(startVolume, 0f, t / fadeDuration);
            yield return null;
        }

        audioSource.Stop();
        audioSource.volume = initialVolume; // Reset volume pour la prochaine fois
        isFadingOut = false;
        timeSinceExit = 0f;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, triggerDistance);
    }
}
