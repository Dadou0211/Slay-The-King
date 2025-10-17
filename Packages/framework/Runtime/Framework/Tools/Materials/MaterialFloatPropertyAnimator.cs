using System.Collections;
using TMPro;
using UnityEngine;

namespace Framework.Tools.Materials
{
    public class MaterialFloatPropertyAnimator : MonoBehaviour
    {
        [Header("Material")]
        [SerializeField] Material _targetMaterial;
        [SerializeField] string _materialPropertyName;
        [SerializeField] float _materialPropertyValue = 0f;

        [Header("Transition")]
        [SerializeField] AnimationCurve _propertyAnimationCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

        private int _materialPropertyID;
        private float _materialPropertyCurrentValue;
        private float _ellapsedTime = 0f;

        private void Awake()
        {
            _materialPropertyID = Shader.PropertyToID(_materialPropertyName);
            _materialPropertyCurrentValue = _materialPropertyValue;
            _targetMaterial.SetFloat(_materialPropertyID, _materialPropertyCurrentValue);
        }

        private void OnEnable()
        {
            _ellapsedTime = 0f;
        }

        private void Update()
        {
            _ellapsedTime += Time.deltaTime;

            if(_ellapsedTime >= _propertyAnimationCurve.keys[_propertyAnimationCurve.length - 1].time)
            {
                _ellapsedTime = _propertyAnimationCurve.ClampToAnimationCurveTime(_ellapsedTime);
                enabled = false;
            }

            _materialPropertyCurrentValue = _propertyAnimationCurve.Evaluate(_ellapsedTime);

            _targetMaterial.SetFloat(_materialPropertyID, _materialPropertyCurrentValue);
        }

    }
}