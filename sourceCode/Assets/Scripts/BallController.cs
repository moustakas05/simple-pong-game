using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(AudioSource))]
public class BallController : MonoBehaviour
{
    public float startSpeed = 6f;

    [Header("Audio")]
    public AudioClip paddleHitClip;

    private Rigidbody2D rb;
    private AudioSource audioSource;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        ResetBall();
    }

    public void ResetBall()
    {
        // σταμάτα κίνηση
        rb.linearVelocity = Vector2.zero;
        rb.position = Vector2.zero;

        // ξεκίνα μετά από μικρή καθυστέρηση
        GameManager.Instance.StartCoroutine(LaunchAfterDelay());
    }

    private IEnumerator LaunchAfterDelay()
    {
        yield return new WaitForSecondsRealtime(1f); // Realtime γιατί παίζουμε με timeScale

        // Διάλεξε τυχαία κατεύθυνση
        float dirX = Random.value < 0.5f ? -1f : 1f;
        float dirY = Random.Range(-0.5f, 0.5f);

        Vector2 dir = new Vector2(dirX, dirY).normalized;
        rb.linearVelocity = dir * startSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Paddle"))
        {
            // Scale effect
            StopAllCoroutines();
            StartCoroutine(HitScaleEffect());

            // Ήχος
            if (audioSource != null && paddleHitClip != null)
            {
                audioSource.PlayOneShot(paddleHitClip);
            }
        }
    }

    private IEnumerator HitScaleEffect()
    {
        Vector3 originalScale = transform.localScale;
        Vector3 targetScale = originalScale * 1.2f;

        float t = 0f;
        while (t < 0.1f)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(originalScale, targetScale, t / 0.1f);
            yield return null;
        }

        t = 0f;
        while (t < 0.1f)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(targetScale, originalScale, t / 0.1f);
            yield return null;
        }

        transform.localScale = originalScale;
    }
}
