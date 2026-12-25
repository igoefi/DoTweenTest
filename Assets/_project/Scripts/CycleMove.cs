using System;
using DG.Tweening;
using UnityEngine;

public class CycleMove : MonoBehaviour
{
    [SerializeField] private Transform _point;
    [SerializeField] private float _timeToMove;

    private void Start()
    {
        transform.DOMove(_point.position, _timeToMove).SetLoops(-1, LoopType.Yoyo);
    }
}
