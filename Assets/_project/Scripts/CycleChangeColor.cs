using System;
using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
public class CycleChangeColor : MonoBehaviour
{
    [SerializeField] private Color _color;
    [SerializeField] private float _timeToColored;
    
    private MeshRenderer _mesh;
    
    private void Awake()
    {
        _mesh = GetComponent<MeshRenderer>();
    }

    private void Start()
    {
        _mesh.material.DOColor(_color, _timeToColored).SetLoops(-1, LoopType.Yoyo);
    }
}
