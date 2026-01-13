using UnityEngine;

public class CustomCursor : MonoBehaviour
{
    public Texture2D cursorTexture;  // Assign this in the Inspector
    public Vector2 hotSpot = Vector2.zero;  // Adjust as needed
    public CursorMode cursorMode = CursorMode.Auto;

    void Start()
    {
        SetCustomCursor();
    }

    public void SetCustomCursor()
    {
        Cursor.SetCursor(cursorTexture, hotSpot, cursorMode);
    }

    public void ResetCursor()
    {
        Cursor.SetCursor(null, Vector2.zero, cursorMode);  // Resets to default cursor
    }
}
