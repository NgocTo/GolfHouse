using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class RollingObstacle : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Tween moveTween = transform.DOMove(new Vector3(transform.position.x, transform.position.y, transform.position.z - 16f), 8f)
            .SetEase(Ease.InSine)
            .SetLoops(-1, LoopType.Restart);

        // Rotate the barrel around its local Y axis
        Tween rotateTween = transform.DORotate(new Vector3(0, 360, 0), 2f, RotateMode.LocalAxisAdd)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Incremental);

        moveTween.Play();
        rotateTween.Play();
    }
}
