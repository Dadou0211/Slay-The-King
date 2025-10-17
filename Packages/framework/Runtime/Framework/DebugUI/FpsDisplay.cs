using TMPro;
using UnityEngine;

namespace Framework.DebugUI
{
    [RequireComponent(typeof(TMP_Text))]
    public class FpsDisplay : MonoBehaviour
    {
        private TMP_Text _text;
        private float _deltaTime = 0.0f;

        void Awake()
        {
            _text = GetComponent<TMP_Text>();
        }

        void Update()
        {
            _deltaTime += (Time.unscaledDeltaTime - _deltaTime) * 0.1f;

            float msec = _deltaTime * 1000.0f;
            float fps = 1.0f / _deltaTime;
            _text.SetText(string.Format("{0:0.0} ms ({1:0.} fps)", msec, fps));
        }

    }
}