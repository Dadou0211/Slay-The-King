using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Framework.Tools.Materials
{
    public abstract class CustomMaterialProperties : MonoBehaviour
    {
        public UnityEvent MaterialPropertyChanged;

        [Header("Renderer")]
        [SerializeField] MeshRenderer _renderer;
        [SerializeField] int _materialIndex;

        [Header("Options")]
        [SerializeField] bool _selfApply = true;
        [SerializeField] bool _applyDefaultValuesOnEnable = false;
        [SerializeField] bool _applyInEditor = false;

        protected MaterialPropertyBlock _propertyBlock;

        protected abstract void PreparePropertyIDs();

        protected virtual void OnEnable ()
        {
            PreparePropertyIDs();

            if (_applyDefaultValuesOnEnable && _selfApply)
            {
                ApplyProperties();
            }
        }

        protected virtual void OnValidate ()
        {
            if (!_applyInEditor) return;

            if(_applyDefaultValuesOnEnable && _selfApply)
            {
                PreparePropertyIDs();
                ApplyProperties();
            }   
        }

        public abstract void PreparePropertyBlock(MaterialPropertyBlock block);

        private void ApplyProperties()
        {
            if (_propertyBlock == null)
                _propertyBlock = new MaterialPropertyBlock();

            if (_renderer == null) return;

            _renderer.GetPropertyBlock(_propertyBlock, _materialIndex);

            PreparePropertyBlock(_propertyBlock);

            _renderer.SetPropertyBlock(_propertyBlock, _materialIndex);
        }

        protected virtual void NotifyPropertyChange ()
        {
            if (_selfApply)
            {
                ApplyProperties();
            }

            MaterialPropertyChanged?.Invoke();
        }
    }
}