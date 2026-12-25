using System;
using DG.Tweening;
using UnityEngine;

public class CycleRotate : MonoBehaviour
{
    [SerializeField] private Vector3 _rotatePerSecond;
    
    private void Start()
    {
        transform.DORotate(_rotatePerSecond, 1f).SetLoops(-1, LoopType.Incremental);
    }
}
