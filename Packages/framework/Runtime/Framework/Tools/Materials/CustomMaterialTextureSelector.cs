using Packages.framework.Runtime.Framework.Tools.Materials;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Tools.Materials
{
    public class CustomMaterialTextureSelector : CustomMaterialPropertySelector
    {
        [System.Serializable]
        public struct MaterialChoice
        {
            public Texture2D Texture;
            public string Name;
        }

        [Header("Texture Options")]
        [SerializeField] string _texturePropertyName = "_MainTex";

        [Header("Texture Selection")]
        [SerializeField] string _defaultChoice;
        [SerializeField] List<MaterialChoice> _textureSelection;

        private int _texturePropertyId;
        private Texture2D _currentTexture;

        protected override void PreparePropertyIDs()
        {
            _texturePropertyId = Shader.PropertyToID(_texturePropertyName);
        }

        protected override void OnEnable()
        {
            SetPropertyByName(_defaultChoice);
            base.OnEnable();
        }

        protected override void OnValidate()
        {
            SetPropertyByName(_defaultChoice);
            base.OnValidate();
        }

        public override void PreparePropertyBlock(MaterialPropertyBlock block)
        {
            block.SetTexture(_texturePropertyId, _currentTexture);
        }

        public void SetTexture (Texture2D texture)
        {
            _currentTexture = texture;

            NotifyPropertyChange();
        }

        public override void SetPropertyByName (string name)
        {
            Texture2D desiredTexture = _currentTexture;
            for (int i = 0; i < _textureSelection.Count; i++)
            {
                if (_textureSelection[i].Name == name)
                {
                    desiredTexture = _textureSelection[i].Texture;
                    break;
                }
            }

            SetTexture(desiredTexture);
        }
    }
}