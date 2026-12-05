using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class PaddleController : MonoBehaviour
{
    public float startSpeed =6f;
    
    public enum PaddleSide { Left, Right }
    public PaddleSide side;

    public float playerSpeed = 8f;

    [Header("AI Settings")]
    public Transform ballTransform;

    [Header("AI Behavior")]
    public float aiMinSpeed = 4f;
    public float aiMaxSpeed = 10f;
    public float easyErrorRange = 2.5f;
    public float hardErrorRange = 0.2f;
    public float easyReactionTime = 0.3f;
    public float hardReactionTime = 0.05f;
    private float currentErrorY = 0f;
    private float nextErrorTime = 0f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        // Αν το παιχνίδι είναι παύση, μη κουνιέσαι
        if (Time.timeScale == 0f)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (side == PaddleSide.Right && GameManager.Instance.player2IsAI)
        {
            HandleAI();
        }
        else
        {
            HandlePlayerInput();
        }
    }

    private void HandlePlayerInput()
    {
        float move = 0f;

        if (side == PaddleSide.Left)
        {
            // W / S
            if (Input.GetKey(KeyCode.W)) move = 1f;
            else if (Input.GetKey(KeyCode.S)) move = -1f;
        }
        else // Right - ↑ / ↓
        {
            if (Input.GetKey(KeyCode.UpArrow)) move = 1f;
            else if (Input.GetKey(KeyCode.DownArrow)) move = -1f;
        }

        rb.linearVelocity = new Vector2(0f, move * playerSpeed);
    }

    private void HandleAI()
{
    if (ballTransform == null) return;

    float difficulty = GameManager.Instance.aiDifficulty; // 0 = εύκολο, 1 = δύσκολο

    // 1) Ο AI παίζει μόνο όταν η μπάλα κινείται προς αυτόν
    Rigidbody2D ballRb = ballTransform.GetComponent<Rigidbody2D>();
    if (ballRb == null) return;

    float dirX = ballRb.linearVelocity.x;
    bool ballComingTowardsAI =
        (side == PaddleSide.Right && dirX > 0f) ||
        (side == PaddleSide.Left && dirX < 0f);

    if (!ballComingTowardsAI)
    {
        rb.linearVelocity = Vector2.zero;
        return;
    }

    // 2) Πόσο "χαζός" είναι: σε χαμηλή δυσκολία αντιδρά πιο αργά και κάνει μεγαλύτερα λάθη
    float errorRange = Mathf.Lerp(easyErrorRange, hardErrorRange, difficulty);
    float reactionTime = Mathf.Lerp(easyReactionTime, hardReactionTime, difficulty);

    // + ΝΕΟ: πόσο "ανταποκρίνεται" γενικά
    // στο easy = 0.3 → κινείται πολύ πιο αργά σε σχέση με τη διαφορά
    // στο hard = 1.0 → πλήρως responsive
    float responsiveness = Mathf.Lerp(0.3f, 1f, difficulty);

    // Κάθε Χ δευτ. αλλάζουμε το offset στόχευσης (λάθος)
    if (Time.time >= nextErrorTime)
    {
        currentErrorY = Random.Range(-errorRange, errorRange);
        nextErrorTime = Time.time + reactionTime;
    }

    // 3) Στόχος: όχι ακριβώς στο y της μπάλας, αλλά με λίγο offset (λάθος)
    float targetY = ballTransform.position.y + currentErrorY;
    float diffY = targetY - transform.position.y;

    // Περιορίζουμε την κίνηση και τη “δύναμη” του AI
    float move = Mathf.Clamp(diffY * responsiveness, -1f, 1f);

    // 4) Ταχύτητα AI ανάλογα με τη δυσκολία
    float aiSpeed = Mathf.Lerp(aiMinSpeed, aiMaxSpeed, difficulty);

    rb.linearVelocity = new Vector2(0f, move * aiSpeed);
}

}
