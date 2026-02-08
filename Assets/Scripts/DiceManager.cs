using UnityEngine;
using TMPro;

public class DiceManager : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text diceText1;
    public TMP_Text diceText2;

    [Header("Values")]
    public int dice1;
    public int dice2;

    public void Roll()
    {
        if (diceText1 == null || diceText2 == null)
        {
            Debug.LogError("❌ Dice Texts not assigned");
            return;
        }

        dice1 = Random.Range(1, 7);
        dice2 = Random.Range(1, 7);

        diceText1.text = dice1.ToString();
        diceText2.text = dice2.ToString();

        Debug.Log($"🎲 Rolled: {dice1} & {dice2}");
    }

    public bool IsDouble()
    {
        return dice1 == dice2;
    }

    public int Total()
    {
        return dice1 + dice2;
    }
}
