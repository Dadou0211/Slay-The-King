using System;
using UnityEngine;
using UnityEngine.Playables;


namespace Framework.Timeline.TextSwitcher
{
    [Serializable]
    public class TextMeshProSwitcherBehaviour : PlayableBehaviour
    {
        [SerializeField]
        private Color _color = Color.white;

        public Color Color => _color;

        [SerializeField]
        private float _fontSize = 14;

        public float FontSize => _fontSize;

        [SerializeField]
        private string _text;

        public string Text => _text;
    }
}