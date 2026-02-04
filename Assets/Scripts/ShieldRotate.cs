using System;
using DG.Tweening;
using UnityEngine;

public class ShieldRotate : MonoBehaviour
{
    private void Start()
    {
        transform.DORotate(new Vector3(0, 360, 0), 5f, RotateMode.FastBeyond360)
            .SetEase(Ease.Linear)
            .SetLoops(-1);
        
        gameObject.SetActive(false);
    }
}