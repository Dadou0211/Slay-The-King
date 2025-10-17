using UnityEngine;

namespace Framework.Area
{
    [AddComponentMenu("Framework/Area/SphereArea")]
    public class SphereArea : RandomizedArea
    {
        [Header("Properties")]
        [UnityEngine.Serialization.FormerlySerializedAs("radius")]
        [SerializeField]
        private float _radius = 2f;

        public float Radius{ get { return _radius; } }

        [UnityEngine.Serialization.FormerlySerializedAs("internalRadius")]
        [SerializeField]
        private float _internalRadius = 0f;

        public float InternalRadius { get { return _internalRadius; } }

        private void OnValidate()
        {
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
                _internalRadius =0f;
            }
        }

        public override Vector3 GetRandomPointInArea()
        {
            Vector3 randomizedDirection = Randomizer.Random3dDirection();
            float randomLength = Randomizer.Range(_internalRadius, _radius);
            Vector3 randomPoint = randomizedDirection * randomLength;
            return transform.TransformPoint(randomPoint);
        }

#if UNITY_EDITOR
        [UnityEditor.MenuItem("GameObject/Framework/Area/SphereArea", false, 0)]
        public static void CreateSphereArea()
        {
            GameObject newObj = Create();
            newObj.name = "SphereArea";
            newObj.AddComponent<SphereArea>();
            AutoAddAreaIntoAreaManagerIfInParents(newObj);
        }
#endif
    }
}