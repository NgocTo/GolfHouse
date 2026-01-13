using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    private CanvasGroup menuGroup;
    public Animator transition;
    public static MenuController menuInstance;

    private bool isHidden = true;
    private float delay = 0.5f;

    void Start()
    {
        //if (menuInstance == null)
        //{
        //    menuInstance = this;
        //    DontDestroyOnLoad(gameObject);
        //}
        //else
        //{
        //    DestroyImmediate(gameObject);
        //}

        menuGroup = GetComponent<CanvasGroup>();
        if (menuGroup != null)
        {
            menuGroup.alpha = 0f;
            menuGroup.interactable = false;
            menuGroup.blocksRaycasts = false;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleMenuVisibility();
        }
    }
    private void ToggleMenuVisibility()
    {
        if (isHidden)
        {
            // Show menu
            menuGroup.DOFade(1f, delay).SetEase(Ease.InOutQuad).OnStart(() =>
            {
                menuGroup.interactable = true;
                menuGroup.blocksRaycasts = true;
            });
            isHidden = false;
            // Cursor
            Cursor.visible = true;
        }
        else
        {
            // Hide menu
            menuGroup.DOFade(0f, delay).SetEase(Ease.InOutQuad).OnComplete(() =>
            {
                menuGroup.interactable = false;
                menuGroup.blocksRaycasts = false;
            });
            isHidden = true;
            // Cursor
            Cursor.visible = false;
        }
    }
    public void OnStageButtonClick(int level)
    {
        StartCoroutine(DelayLoadScene(delay, level));
    }
    public void OnRestartButtonClick()
    {
        StartCoroutine(DelayLoadScene(delay, SceneManager.GetActiveScene().buildIndex));
    }
    public void OnHomeButtonClick()
    {
        StartCoroutine(DelayLoadScene(delay, 0));
    }
    public void OnResumeButtonClick()
    {
        menuGroup.DOFade(0f, delay).SetEase(Ease.InOutQuad);
        isHidden = true;
    }

    IEnumerator DelayLoadScene(float delay, int level)
    {
        if (transition != null)
        {
            transition.SetTrigger("Start");
        }
        Debug.Log(level);
        yield return new WaitForSeconds(delay);
        SceneManager.LoadSceneAsync(level);
    }
}
