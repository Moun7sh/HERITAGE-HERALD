using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    public DiceManager diceManager;
    public Transform startPoint;

    [Header("Movement Settings")]
    public float stepDistance = 1f;
    public float stepDelay = 0.3f;

    private bool enteredBoard = false;
    private bool isMoving = false;

    void Start()
    {
        if (startPoint == null)
        {
            Debug.LogError("❌ Start Point NOT assigned in Inspector");
            enabled = false;
            return;
        }

        transform.position = startPoint.position;
    }

    // THIS is called by the UI Button
    public void RollDiceButton()
    {
        if (isMoving) return;

        if (diceManager == null)
        {
            Debug.LogError("❌ DiceManager NOT assigned in Inspector");
            return;
        }

        diceManager.Roll();

        // First entry rule (double required)
        if (!enteredBoard)
        {
            if (!diceManager.IsDouble())
            {
                Debug.Log("🎲 Not a double → cannot enter board");
                return;
            }

            enteredBoard = true;
            Debug.Log("✅ Entered the board");
        }

        StartCoroutine(MoveSteps(diceManager.Total()));
    }

    IEnumerator MoveSteps(int steps)
    {
        isMoving = true;

        for (int i = 0; i < steps; i++)
        {
            transform.position += Vector3.right * stepDistance;
            yield return new WaitForSeconds(stepDelay);
        }

        isMoving = false;
        Debug.Log("🧍 Player finished moving");
    }
}
