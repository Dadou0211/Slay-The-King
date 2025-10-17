using UnityEngine;

namespace Framework.Area
{
    [AddComponentMenu("Framework/Area/DiskArea")]
    public class DiskArea : RandomizedArea
    {
        [Header("Properties")]
        [UnityEngine.Serialization.FormerlySerializedAs("radius")]
        [SerializeField]
        private float _radius = 2f;

        public float Radius { get { return _radius; } }

        [UnityEngine.Serialization.FormerlySerializedAs("internalRadius")]
        [SerializeField]
        private float _internalRadius = 0f;

        public float InternalRadius { get { return _internalRadius; } }

        [UnityEngine.Serialization.FormerlySerializedAs("thickness")]
        [SerializeField]
        private float _thickness = 0f;

        public float Thickness { get { return _thickness; } }

        [UnityEngine.Serialization.FormerlySerializedAs("pieAngleRadian")]
        [SerializeField]
        [Range(0.001f, Mathf.PI * 2)]
        private float _pieAngleRadian = Mathf.PI * 2;

        public float PieAngle { get { return _pieAngleRadian; } }

        private void OnValidate()
        {
            if (_thickness < 0f)
            {
                _thickness = 0f;
            }

            if (_radius < 0.001f)
            {
                _radius = 0.001f;
            }

            if (_internalRadius >= _radius)
            {
                _internalRadius = _radius - 0.001f;
            }
            if (_internalRadius < 0f)
            {
                _internalRadius = 0f;
            }
        }

        public override Vector3 GetRandomPointInArea()
        {
            Vector2 randomizedDirection = Randomizer.Random2dDirection(_pieAngleRadian);
            float randomLength = Randomizer.Range(_internalRadius, _radius);
            Vector2 randomPoint = randomizedDirection * randomLength;
            float randomPointHeight = 0f;
            if (_thickness > 0f)
            {
                randomPointHeight = Randomizer.Range(-_thickness / 2f, _thickness/2f); 
            }
            Vector3 point = new(randomPoint.x, randomPointHeight, randomPoint.y);
            return transform.TransformPoint(point);
        }

#if UNITY_EDITOR
        [UnityEditor.MenuItem("GameObject/Framework/Area/DiskArea", false, 0)]
        public static void CreateDiskArea()
        {
            GameObject newObj = Create();
            newObj.name = "DiskArea";
            newObj.AddComponent<DiskArea>();
            AutoAddAreaIntoAreaManagerIfInParents(newObj);
        }
#endif
    }
}