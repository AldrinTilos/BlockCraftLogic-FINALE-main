using UnityEngine;
using TMPro;

public class PuzzleManager : MonoBehaviour
{
    public PuzzleSlot[] slots;

    public GameObject submitPanel;

    public TMP_Text resultText;

    // Called by button
    public void SubmitPuzzle()
    {
        // Check if all slots are filled
        foreach (PuzzleSlot slot in slots)
        {
            if (!slot.isFilled)
            {
                submitPanel.SetActive(true);

                resultText.text =
                    "Fill all slots first!";

                return;
            }
        }

        // Check correctness
        bool solved = true;

        foreach (PuzzleSlot slot in slots)
        {
            if (!slot.IsCorrect())
            {
                solved = false;
                break;
            }
        }

        submitPanel.SetActive(true);

        if (solved)
        {
            resultText.text =
                "Puzzle Solved!";
        }
        else
        {
            resultText.text =
                "Wrong Answer!";
        }
    }
}