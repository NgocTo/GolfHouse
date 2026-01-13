using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;
using UnityEngine.UI;
using UnityEngine.Diagnostics;


public class GolfBall : MonoBehaviour
{
    public Rigidbody rigidBody;
    private Arrow arrowScriptReference;
    public AudioSource hitSound;
    public AudioSource winSound;
    public AudioSource fallSound;
    public AudioSource deathSound;


    public Animator transition;
    private bool ballStopped = true;
    private bool hasCollided = false;
    public float unstuckDistance = 0.5f;
    private Vector3 initialPosition;

    // Start is called before the first frame update
    void Start()
    {
        initialPosition = transform.position;
        arrowScriptReference = GameObject.Find("Arrow").GetComponent<Arrow>();
    }

    // Update is called once per frame
    void Update()
    {
        // check if the ball has stopped
        if (rigidBody.velocity.magnitude < 1f)
        {
            rigidBody.velocity = Vector3.zero;
            arrowScriptReference.gameObject.SetActive(true);
            ballStopped = true;
        } else
        {
            arrowScriptReference.gameObject.SetActive(false);
            ballStopped = false;
        }

        if (ballStopped)
        {
            if (Input.GetKey(KeyCode.Space))
            {
                ScoreManager.AddForce(1);
            }
            if (Input.GetKeyUp(KeyCode.Space))
            {
                hitSound.Play();
                rigidBody.AddForce(arrowScriptReference.GetDirectionToBallVector() * ScoreManager.GetForce());
                ScoreManager.ResetForce();
                ScoreManager.AddStroke(1);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        GameObject collidedObject = collision.gameObject;
        if (collidedObject.CompareTag("Flag") && !hasCollided)
        {
            hasCollided = true;
            winSound.Play();
            int nextLevel = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextLevel >= SceneManager.sceneCountInBuildSettings)
            {
                nextLevel = 0; // Go back to the first scene
            }
            StartCoroutine(DelayRestart(1f, nextLevel));
        } 
    }
    private void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Trap"))
        {
            deathSound.Play();
            StartCoroutine(DelayRestart(3f, SceneManager.GetActiveScene().buildIndex));
        }
        else if (collider.CompareTag("Water"))
        {
            fallSound.Play();
            StartCoroutine(DelayRestart(1f, SceneManager.GetActiveScene().buildIndex));
        }
        else if (collider.CompareTag("Fire"))
        {
            deathSound.Play();
            StartCoroutine(DelayRestart(1f, SceneManager.GetActiveScene().buildIndex));
        }
    }

    IEnumerator DelayRestart(float delay, int level)
    {
        if (transition != null)
        {
            transition.SetTrigger("Start");
        }
        GetComponent<Renderer>().enabled = false;
        yield return new WaitForSeconds(delay);
        hasCollided = false;
        SceneManager.LoadSceneAsync(level);
    }
}
