using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuDontDestroy : MonoBehaviour
{
    private static MenuDontDestroy menuInstance;

    // Start is called before the first frame update
    void Start()
    {
        if (menuInstance == null)
        {
            menuInstance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            DestroyImmediate(gameObject);
        }
    }
}
