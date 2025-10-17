using Packages.framework.Runtime.Framework.Tools.Materials;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Tools.Materials
{
    public class CustomMaterialColorSelector : CustomMaterialPropertySelector
    {
        [System.Serializable]
        public struct MaterialChoice
        {
            public Color Color;
            public string Name;
        }

        [Header("Color Options")]
        [SerializeField] string _colorPropertyName = "_BaseColor";

        [Header("Color Selection")]
        [SerializeField] string _defaultChoice;
        [SerializeField] List<MaterialChoice> _colorSelection;

        private int _colorPropertyId;
        private Color _currentColor;

        protected override void PreparePropertyIDs()
        {
            _colorPropertyId = Shader.PropertyToID(_colorPropertyName);
        }

        protected override void OnEnable()
        {
            SetPropertyByName(_defaultChoice);
            base.OnEnable();
        }

        public override void PreparePropertyBlock(MaterialPropertyBlock block)
        {
            block.SetColor(_colorPropertyId, _currentColor);
        }

        public void SetColor (Color color)
        {
            _currentColor = color;

            NotifyPropertyChange();
        }

        public override void SetPropertyByName (string name)
        {
            Color desiredColor = _currentColor;
            for(int i=0; i< _colorSelection.Count; i++)
            {
                if (_colorSelection[i].Name == name)
                {
                    desiredColor = _colorSelection[i].Color;
                    break;
                }
            }

            SetColor(desiredColor);
        }
    }
}