using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Framework.Area
{
    [AddComponentMenu("Framework/Area/RectangleArea")]
    public class RectangleArea : RandomizedArea
    {

        private enum Channel
        {
            r,
            g,
            b,
            a
        }

        [Header("Properties")]
        [SerializeField]
        private float _width = 5f;

        public float Width { get { return _width; } }

        [SerializeField]
        private float _length = 5f;

        public float Length { get { return _length; } }

        [SerializeField]
        private float _thickness = 0f;

        public float Thickness { get { return _thickness; } }

        [Header("Spawn Density")]
        [SerializeField]
        private Texture2D _densityTexture;

        private float _totalDensityForTexture = -1;

        [SerializeField]
        private Channel _channel = Channel.r;

        [SerializeField]
        private AnimationCurve _densityModificationCurve;

        [SerializeField]
        private bool _debugDisplayAsImage = false;

#if UNITY_EDITOR
        [Header("EnvironmentSpawn")]
        [SerializeField]
        private List<GameObject> _environmentPrefabs;
        [SerializeField]
        private int _nbInstances;
        [SerializeField]
        private Transform _environmentParentTranform;
#endif

#if UNITY_EDITOR
        void Reset()
        {
            _densityModificationCurve = new AnimationCurve(new Keyframe(0, 0), new Keyframe(1, 1));

            AnimationUtility.SetKeyLeftTangentMode(_densityModificationCurve, 0, AnimationUtility.TangentMode.Linear);
            AnimationUtility.SetKeyRightTangentMode(_densityModificationCurve, 0, AnimationUtility.TangentMode.Linear);
            AnimationUtility.SetKeyLeftTangentMode(_densityModificationCurve, 1, AnimationUtility.TangentMode.Linear);
            AnimationUtility.SetKeyRightTangentMode(_densityModificationCurve, 1, AnimationUtility.TangentMode.Linear);
        }
#endif

        private void Start()
        {
            _totalDensityForTexture = -1f;
            UpdateDebugDisplayAsImage();
        }

        private void UpdateDebugDisplayAsImage()
        {
#if UNITY_EDITOR
            if (_debugDisplayAsImage && Application.isPlaying)
            {
                Texture2D debugTexture = Tools.Texture.DuplicateAsWritabelReadable(_densityTexture);
                for (int yPosTex = 0; yPosTex < debugTexture.height; yPosTex++)
                {
                    for (int xPosTex = 0; xPosTex < debugTexture.width; xPosTex++)
                    {
                        Color pixelColor = debugTexture.GetPixel(xPosTex, yPosTex);
                        float pixelDensity = (float)pixelColor.GetType().GetField(_channel.ToString()).GetValue(pixelColor);
                        pixelDensity = _densityModificationCurve.Evaluate(pixelDensity);
                        debugTexture.SetPixel(xPosTex, yPosTex, Color.Lerp(Color.blue, Color.red, pixelDensity));
                    }
                }
                debugTexture.Apply();
                RawImage img = GetComponent<RawImage>();
                if (null == img)
                {
                    img = gameObject.AddComponent<RawImage>();
                }
                img.texture = debugTexture;
            }
#endif
        }

        private void OnValidate()
        {
            if (_thickness < 0f)
            {
                _thickness = 0f;
            }

            if (_width < 0.001f)
            {
                _width = 0.001f;
            }

            if (_length < 0.001f)
            {
                _length = 0.001f;
            }
            _totalDensityForTexture = -1f;
            UpdateDebugDisplayAsImage();
        }

        public override Vector3 GetRandomPointInArea()
        {
            Vector2 randomXY = GetRandomXY(_width, _length);
            float randomizeX = randomXY.x - _width / 2f;
            float randomizeY = randomXY.y - _length / 2f;
            float randomPointHeight = 0f;
            if (_thickness > 0f)
            {
                randomPointHeight = Randomizer.Range(-_thickness / 2f, _thickness / 2f);
            }
            Vector3 point = new(randomizeX, randomPointHeight, randomizeY);
            return transform.TransformPoint(point);
        }

        public void SetDensityTexture(Texture2D newDensityTexture)
        {
            _densityTexture = newDensityTexture;
            _totalDensityForTexture = -1;
            UpdateDebugDisplayAsImage();
        }

        public void SetDensityModificationCurve(AnimationCurve newDensityModificationCurve)
        {
            _densityModificationCurve = newDensityModificationCurve;
            _totalDensityForTexture = -1;
            UpdateDebugDisplayAsImage();
        }

        private Vector2 GetRandomXY(float width, float length)
        {
            if (_densityTexture == null)
            {
                float x = Randomizer.Range(0, width);
                float y = Randomizer.Range(0, length);
                return new Vector2(x, y);
            }
            else
            {
                Texture2D currentTexture = _densityTexture;
                if (!_densityTexture.isReadable)
                {
                    Debug.Log($"[RectangleArea] the densityTexture <{_densityTexture.name}> should be marked readable.");
                    _densityTexture = Tools.Texture.DuplicateAsWritabelReadable(_densityTexture);
                }
                if (_totalDensityForTexture < 0)
                {
                    RecalculateTotalDensityForTexture();
                }
                float randomizedDensityValue = Randomizer.Range(0f, _totalDensityForTexture);
                Vector2 pixelCoordinates = GetPixelCoordinatesFromDensity(randomizedDensityValue);
                if (!Application.isPlaying)
                {
                    _densityTexture = currentTexture;
                }
                return new Vector2(pixelCoordinates.x * width / _densityTexture.width, pixelCoordinates.y * length / _densityTexture.height);
            }
        }

        private void RecalculateTotalDensityForTexture()
        {
            _totalDensityForTexture = 0;
            for (int yPosTex = 0; yPosTex < _densityTexture.height; yPosTex++)
            {
                for (int xPosTex = 0; xPosTex < _densityTexture.width; xPosTex++)
                {
                    Color pixelColor = _densityTexture.GetPixel(xPosTex, yPosTex);
                    float pixelDensity = (float)pixelColor.GetType().GetField(_channel.ToString()).GetValue(pixelColor);
                    pixelDensity = _densityModificationCurve.Evaluate(pixelDensity);
                    _totalDensityForTexture += pixelDensity;
                }
            }
        }

        private Vector2 GetPixelCoordinatesFromDensity(float randomizedDensityValue)
        {
            float currentDensity = 0;
            for (int yPosTex = 0; yPosTex < _densityTexture.height; yPosTex++)
            {
                for (int xPosTex = 0; xPosTex < _densityTexture.width; xPosTex++)
                {
                    Color pixelColor = _densityTexture.GetPixel(xPosTex, yPosTex);
                    float pixelDensity = (float)pixelColor.GetType().GetField(_channel.ToString()).GetValue(pixelColor);
                    currentDensity += _densityModificationCurve.Evaluate(pixelDensity);
                    if (currentDensity > randomizedDensityValue)
                    {
                        return new Vector2(xPosTex, yPosTex);
                    }
                }
            }
            return Vector2.zero;
        }

#if UNITY_EDITOR
        public void EnvironmentGeneration()
        {
            if (_environmentPrefabs.Count == 0)
                return;
            for (int numInstance = 0; numInstance < _nbInstances; numInstance++)
            {
                Location instanceLocation = this.GetRandomLocation();
                GameObject prefabToSpawn = _environmentPrefabs[Randomizer.Range(0, _environmentPrefabs.Count)];
                GameObject spawnedPrefab = PrefabUtility.InstantiatePrefab(prefabToSpawn) as GameObject;
                spawnedPrefab.transform.SetPositionAndRotation(instanceLocation.Position, instanceLocation.Rotation);
                if (_environmentParentTranform == null)
                {
                    spawnedPrefab.transform.SetParent(transform, true);
                }
                else
                {
                    spawnedPrefab.transform.SetParent(_environmentParentTranform, true);
                }
            }
        }
#endif

#if UNITY_EDITOR
        [MenuItem("GameObject/Framework/Area/RectangleArea", false, 0)]
        public static void CreateRectangleArea()
        {
            GameObject newObj = Create();
            newObj.name = "RectangleArea";
            newObj.AddComponent<RectangleArea>();
            AutoAddAreaIntoAreaManagerIfInParents(newObj);
        }
#endif

    }
#if UNITY_EDITOR
    [CustomEditor(typeof(RectangleArea))]
    public class RectangleAreaEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            RectangleArea rectangleArea = (RectangleArea)target;
            if (GUILayout.Button("Generate Environment"))
            {
                rectangleArea.EnvironmentGeneration();
            }
        }
    }
#endif
}