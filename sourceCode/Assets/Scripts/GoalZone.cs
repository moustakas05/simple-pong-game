using UnityEngine;

public class GoalZone : MonoBehaviour
{
    public bool isLeftGoal; // αν είναι το τέρμα του αριστερού παίκτη

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger με :" + other.name);
        if (other.CompareTag("Ball"))
        {
            // Αν είναι το τέρμα του αριστερού, τότε σκοράρει ο δεξιός
            bool leftPlayerScored = !isLeftGoal;
            GameManager.Instance.GoalScored(leftPlayerScored);
        }
    }
}
