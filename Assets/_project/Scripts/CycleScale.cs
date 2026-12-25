using System;
using DG.Tweening;
using UnityEngine;

public class CycleScale : MonoBehaviour
{
    [SerializeField] private Vector3 _needScale;
    [SerializeField] private float _timeToScale;
    
    private void Start()
    {
        transform.DOScale(_needScale, _timeToScale).SetLoops(-1, LoopType.Yoyo);
    }
}
