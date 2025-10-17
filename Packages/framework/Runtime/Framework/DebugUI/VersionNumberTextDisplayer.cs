using TMPro;
using UnityEngine;

namespace Framework.DebugUI
{
    public class VersionNumberTextDisplayer : MonoBehaviour
    {
        [SerializeField] TMP_Text _text;

        private void Awake()
        {
            _text.text = $"{Application.version}";
        }
    }
}