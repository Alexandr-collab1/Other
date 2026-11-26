using TMPro;
using Unity.AppUI.UI;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class Interact : MonoBehaviour
{
    [SerializeField] private bool _ItUsed = false;
    [SerializeField] private bool _ItRead = true;

    [SerializeField] private TextMeshProUGUI _Read;
    [SerializeField] private TextMeshProUGUI _Used;
    [SerializeField] private float _RadiusIntaraction = 1f;
    [SerializeField] private Transform _PlayerTransform;
    private Transform _ThisObjectPosition;

    void Start()
    {
        _ThisObjectPosition = this.transform;
    }

    // Update is called once per frame
    void Update()
    {
        if(_RadiusIntaraction > LocatePlayer())
        {
            if (_ItRead)
            {
                _Read.enabled = true;
            }

            if (_ItUsed)
            {
                _Used.enabled = true;
            }

        }
        else
        {
           if (_ItRead)
            {
                _Read.enabled = false;
            }

            if (_ItUsed)
            {
                _Used.enabled = false;
            } 
        }
    }

    private float LocatePlayer()
    {
        return Vector3.Distance(_PlayerTransform.position, _ThisObjectPosition.position);
    }
}
