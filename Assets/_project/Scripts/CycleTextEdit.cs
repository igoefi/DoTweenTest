using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class CycleTextEdit : MonoBehaviour
{
    [SerializeField] private float _timeToEdit;
    [SerializeField] private string _needText;
    
    private Text _text;
    
    private void Awake()
    {
        _text = GetComponent<Text>();    
    }

    private void Start()
    {
        Sequence sequence = DOTween.Sequence();
        
        sequence.Append(_text.DOText(_needText, _timeToEdit));
        sequence.Append(_text.DOText(_needText, _timeToEdit).SetRelative());
        sequence.Append(_text.DOText(_needText, _timeToEdit, true, ScrambleMode.All));

        sequence.Play().SetLoops(-1);
    }
}
