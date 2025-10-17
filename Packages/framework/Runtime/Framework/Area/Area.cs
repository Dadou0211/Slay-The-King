using Framework.SerializableDic;
using Framework.Tools;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Area
{
    public abstract class Area : MonoBehaviour
    {
        public interface IOrderedNamedLocation : INamedLocation
        {
            public Location? GetNextLocation(string current);
            public Location? GetPreviousLocation(string current);
            public bool IsRightOrder(string firstLocation, string secondLocation);
            public int GetIndex(string current);
        }

        public interface INamedLocation {
            public Location? GetNamedLocation(string name);
        }

        public interface ILocationWithData : INamedLocation
        {
            public string GetLocationData(string locationName, string key);
        }

        public struct Location
        {
            public Location(Vector3 position, Quaternion rotation, string name = "NoName")
            {
                Position = position;
                Rotation = rotation;
                Name = name;
            }

            public Vector3 Position { get; set; }
            public Quaternion Rotation { get; set; }
            public string Name { get; set; }
        }

        public abstract string GetName();
        public abstract Location GetRandomLocation();

        [UnityEngine.Serialization.FormerlySerializedAs("extraData")]
        [SerializeField]
        protected SerializableDic<string,string> _extraData = new();

        [SerializeField] int _seed = -1;
        [SerializeField] bool _selfRegisterWhenActive = false;

        private Randomizer _randomizer;
        private AreaManager _areaManager; // only used by self-registering areas

        public int Seed { 
            set
            {
                _seed = value;
                if (_seed <= 0)
                {
                    _randomizer = new Randomizer();
                }
                else
                {
                    _randomizer = new Randomizer(_seed);
                }
            }
            get
            {
                return _seed;
            }
        }

        protected Randomizer Randomizer
        {
            get
            {
                if (null == _randomizer)
                {
                    Seed = _seed;
                }
                return _randomizer;
            }
        }

        protected virtual void OnEnable()
        {
            if(_selfRegisterWhenActive)
            {
                Register();
            }
        }

        protected virtual void OnDisable()
        {
            if (_selfRegisterWhenActive)
            {
                Unregister();
            }
        }

        public Dictionary<string, string> GetAllExtraData()
        {
            return _extraData;
        }

        public void ClearExtraData()
        {
            _extraData.Clear();
        }

        public void AddExtraData(string key, string value)
        {
            _extraData[key] = value;
        }

        public void RemoveExtraData(string key)
        {
            if (_extraData.ContainsKey(key))
                _extraData.Remove(key);
        }

        public string GetExtraData(string key)
        {
            if (_extraData.ContainsKey(key))
                return _extraData[key];
            else
                return string.Empty;
        }

        public void Register()
        {
            _areaManager = FindObjectOfType<AreaManager>();
            if (null == _areaManager)
            {
                return;
            }
            if (_areaManager.GetArea(GetName()) == null)
                _areaManager.AddArea(this);
        }

        public void Unregister ()
        {
            if(_areaManager == null)
                _areaManager = FindObjectOfType<AreaManager>();
            if (null == _areaManager)
            {
                return;
            }
            _areaManager.RemoveArea(GetName());
        }

#if UNITY_EDITOR
        [UnityEngine.Serialization.FormerlySerializedAs("gizmosColor")]
        [SerializeField]
        private Color _gizmosColor = Color.red;

        public Color GizmosColor { get { return _gizmosColor; } }

        protected static GameObject Create()
        {
            Transform parent = null;
            if (UnityEditor.Selection.activeObject != null && UnityEditor.Selection.activeObject as GameObject)
            {
                parent = ((GameObject)UnityEditor.Selection.activeObject).transform;
            }
            GameObject newObj = new();
            newObj.name = "Area";
            UnityEditor.Selection.activeObject = newObj;
            Camera view = UnityEditor.SceneView.lastActiveSceneView.camera;
            Vector3 pos = view.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 0f));
            newObj.transform.position = pos + view.transform.forward * 2f;
            newObj.transform.parent = parent;
            return newObj;
        }

        protected static void AutoAddAreaIntoAreaManagerIfInParents(GameObject areaGameObject)
        {
            Area area = areaGameObject.GetComponent<Area>();
            if (null == area)
            {
                return;
            }
            IAreaManager areaManager = areaGameObject.GetComponentInParent<IAreaManager>();
            if (null == areaManager)
            {
                return;
            }
            areaManager.AddArea(area);
        }
#endif
    }
}