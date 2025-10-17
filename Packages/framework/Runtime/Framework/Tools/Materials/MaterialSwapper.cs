using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Tools.Materials
{
    public class MaterialSwapper : MonoBehaviour
    {
        [Serializable]
        public struct MaterialOption
        {
            public string OptionName;
            public Material TargetMaterial;
        }

        [SerializeField] Renderer _renderer;

        [Header("Choice")]
        [SerializeField] string _defaultOption = string.Empty;
        [SerializeField] List<MaterialOption> _options;

        [Header("Settings")]
        [SerializeField] bool _applyOnEnable = false;
        [SerializeField] int _materialIndex = 0;
        [SerializeField] bool _changeSharedMaterial = false;

        private string _currentOption;

        private void OnEnable()
        {
            if(_applyOnEnable)
            {
                SetOption(_defaultOption);
            }
        }

        public void SetOption (string option) 
        {
            _currentOption = option;

           for (int i=0; i< _options.Count; i++)
           {
                if (_options[i].OptionName == _currentOption)
                {
                    ApplyOption(_options[i]);
                    break;
                }
           }
        }
        
        private void ApplyOption (MaterialOption option)
        {
            if(_renderer != null)
            {
                if(_changeSharedMaterial)
                {
                    var sharedMaterials = _renderer.sharedMaterials;
                    sharedMaterials[_materialIndex] = option.TargetMaterial;
                    _renderer.sharedMaterials = sharedMaterials;
                }
                else
                {
                    var materials = _renderer.materials;
                    materials[_materialIndex] = option.TargetMaterial;
                    _renderer.materials = materials;
                }
            }
        }
    }
}