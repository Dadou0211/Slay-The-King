using Packages.framework.Runtime.Framework.Tools.Materials;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Tools.Materials
{
    public class CustomMaterialGradientSelector : CustomMaterialPropertySelector
    {
        [System.Serializable]
        public struct MaterialChoice
        {
            public Gradient Gradient;
            public string Name;
            public float GradientDuration;
        }

        [Header("Color Options")]
        [SerializeField] string[] _colorPropertiesNames;

        [Header("Color Selection")]
        [SerializeField] string _defaultChoice;
        [SerializeField] List<MaterialChoice> _colorSelection;

        private string _currentSelection = string.Empty;
        private float _timeSinceLastChange = 0f;
        private int[] _colorPropertyIds;
        private Color _currentColor;

        protected override void PreparePropertyIDs()
        {
            _colorPropertyIds = new int[_colorPropertiesNames.Length];
            for(int i=0; i<_colorPropertiesNames.Length; i++)
            {
                _colorPropertyIds[i] = Shader.PropertyToID(_colorPropertiesNames[i]);
            }
        }

        protected override void OnEnable()
        {  
            base.OnEnable();
            SetPropertyByName(_defaultChoice);
        }

        private void Update()
        {
            if(!string.IsNullOrEmpty(_currentSelection))
            {
                _timeSinceLastChange += Time.deltaTime;
                for (int i = 0; i < _colorSelection.Count; i++) // Todo: find a way to avoid looping
                {
                    if (_colorSelection[i].Name == _currentSelection)
                    {
                        if(_colorSelection[i].GradientDuration > 0f)
                        {
                            if (_timeSinceLastChange > _colorSelection[i].GradientDuration)
                            {
                                _timeSinceLastChange = 0f;
                            }

                            float evaluationScore = _timeSinceLastChange 
                                / _colorSelection[i].GradientDuration;
                            SetColor(_colorSelection[i].Gradient.Evaluate(evaluationScore));
                        }
                        else
                        {
                            // No duration means no need to change color, since we consider
                            // initial 0 color
                        }

                        break;
                    }
                }
            }
        }

        public override void PreparePropertyBlock(MaterialPropertyBlock block)
        {
            if (_colorPropertyIds == null) return;

            for(int i=0; i<_colorPropertyIds.Length; i++)
            {
                block.SetColor(_colorPropertyIds[i], _currentColor);
            }
        }

        public void SetColor(Color color)
        {
            _currentColor = color;

            NotifyPropertyChange();
        }

        public override void SetPropertyByName(string choice)
        {
            _currentSelection = choice;
            _timeSinceLastChange = 0f;

            Color desiredColor = _currentColor;
            for (int i = 0; i < _colorSelection.Count; i++)
            {
                if (_colorSelection[i].Name == choice)
                {
                    desiredColor = _colorSelection[i].Gradient.Evaluate(0f);
                    break;
                }
            }

            SetColor(desiredColor);
        }
    }
}