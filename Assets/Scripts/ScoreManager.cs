using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    private static Text strokeText;
    private static int stroke;
    private static Text forceText;
    private static float force;

    // Use this for initialization
    void Start()
    {
        stroke = 0;
        strokeText = GameObject.FindGameObjectWithTag("Stroke").GetComponent<Text>();
        forceText = GameObject.FindGameObjectWithTag("Force").GetComponent<Text>();
    }

    public static void ResetForce()
    {
        force = 0;
        forceText.text = "FORCE: 0";
    }

    public static void AddStroke(int pointsToAdd)
    {
        stroke += pointsToAdd;
        strokeText.text = "STROKE: " + stroke;
    }
    public static void AddForce(float forceToAdd)
    {
        if (force < 800)
        {
            force += forceToAdd;
        }
        forceText.text = "FORCE: " + force;
    }
    public static float GetForce()
    {
        return force;
    }
}
