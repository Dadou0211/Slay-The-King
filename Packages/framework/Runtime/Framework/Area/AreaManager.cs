using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Framework.Area
{
    [AddComponentMenu("Framework/Area/AreaManager")]
    public class AreaManager : MonoBehaviour, IAreaManager
    {
        [SerializeField]
        private int _seed = -1;

        [SerializeField]
        private List<Area> _areas = new();

        private readonly Dictionary<string, Area> _cachedArea = new();

        private void Start()
        {
            UpdateAreaCache();
        }

        private void UpdateAreaCache()
        {
            _cachedArea.Clear();
            _areas = _areas.Where(item => item != null).ToList();
            foreach (var oneArea in _areas)
            {
                if (_seed > 0)
                {
                    oneArea.Seed = Mathf.Abs(_seed + oneArea.name.GetHashCode());
                }
                _cachedArea.Add(oneArea.GetName(), oneArea);
            }
        }

        public Area GetArea(string name)
        {
            if (_cachedArea.Count != _areas.Count)
            {
                UpdateAreaCache();
            }
            if (_cachedArea.ContainsKey(name))
            {
                return _cachedArea[name];
            } else
            {
                return null;
            }
        }

        public List<Area> GetAll()
        {
            return _areas;
        }

        public void AddArea(Area area)
        {
            if (null == area)
            {
                Debug.LogError($"[AreaManager] AddArea - can't add a null area.");
                return;
            }
            _areas.Add(area);
            UpdateAreaCache();
        }

        public void RemoveArea(string name)
        {
            Area area = GetArea(name);
            RemoveArea(area);
        }

        public void RemoveArea(Area area)
        {
            if (null == area)
            {
                Debug.LogError($"[AreaManager] RemoveArea - can't remove a null area.");
                return;
            }
            _areas.Remove(area);
            UpdateAreaCache();
        }

#if UNITY_EDITOR
        [UnityEditor.MenuItem("GameObject/Framework/Managers/AreaManager", false, 0)]
        public static GameObject CreateAreaManager()
        {
            GameObject newObj = CreateGameObject();
            newObj.name = "AreaManager";
            newObj.AddComponent<AreaManager>();
            return newObj;
        }

        private static GameObject CreateGameObject()
        {
            Transform parent = null;
            if (UnityEditor.Selection.activeObject != null && UnityEditor.Selection.activeObject as GameObject)
            {
                parent = ((GameObject)UnityEditor.Selection.activeObject).transform;
            }
            GameObject newObj = new();
            UnityEditor.Selection.activeObject = newObj;
            newObj.transform.parent = parent;
            newObj.transform.localPosition = Vector3.zero;
            return newObj;
        }
#endif
    }
}