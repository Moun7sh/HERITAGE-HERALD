using UnityEngine;

public class TurnManager : MonoBehaviour
{
    public PlayerMovement[] players;
    int turn = 0;

    public void NextTurn()
    {
        turn = (turn + 1) % players.Length;
        Debug.Log("Player Turn: " + (turn + 1));
    }
}
