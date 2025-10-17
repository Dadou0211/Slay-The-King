using UnityEngine;

namespace Framework.Core.Tools
{
    [ExecuteAlways]
    public class TempGizmo : MonoBehaviour
    {
        public float DurationBeforeDestroying { get; set; }

        private void Start()
        {
            if (Application.isPlaying)
            {
                DestroyImmediate(gameObject);
            }
        }

        private void Update()
        {
            if (Application.isPlaying)
            {
                return;
            }
            DurationBeforeDestroying -= Time.deltaTime;
            if (DurationBeforeDestroying <= 0)
            {
                DestroyImmediate(gameObject);
            }
        }

#if UNITY_EDITOR
        [SerializeField]
        private Color _gizmosColor = Color.red;

        public Color GizmosColor { get { return _gizmosColor; } set { _gizmosColor = value; } }

        [SerializeField]
        private float _gizmosRadius = 0.5f;

        public float GizmosRadius { get { return _gizmosRadius; } set { _gizmosRadius = value; } }

        private void OnDrawGizmos()
        {
            Gizmos.color = _gizmosColor;
            Gizmos.DrawSphere(transform.position, _gizmosRadius);
        }
#endif
    }
}