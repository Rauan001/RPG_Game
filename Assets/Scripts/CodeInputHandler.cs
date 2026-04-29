using UnityEngine;
using TMPro;

public class CodeInputHandler : MonoBehaviour
{
    public TMP_InputField inputField;
    public PlayerMovement player;

    public void ExecuteCommand()
    {
        string code = inputField.text.ToLower();

        ProcessCode(code);

        inputField.text = "";
    }

    void ProcessCode(string code)
    {
        if (code.Contains("move"))
        {
            if (code.Contains("right"))
                player.MoveCommand(Vector2.right);

            else if (code.Contains("left"))
                player.MoveCommand(Vector2.left);

            else if (code.Contains("up"))
                player.MoveCommand(Vector2.up);

            else if (code.Contains("down"))
                player.MoveCommand(Vector2.down);
        }
        else
        {
            Debug.Log("Unknown command");
        }
    }
}