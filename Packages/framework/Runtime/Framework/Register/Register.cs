using System.Collections.Generic;
using UnityEngine;

namespace Framework.Register
{
    [AddComponentMenu("Framework/Register/Register")]
    public class Register : MonoBehaviour
    {
        [SerializeField]
        private List<GameObject> _objects = new();

        public void Add(GameObject obj)
        {
            _objects.Add(obj);
        }

        public void Remove(GameObject obj)
        {
            _objects.Remove(obj);
        }

        public List<T> GetObjects<T>() where T : Component
        {
            List<T> ret = new();
            foreach(var oneObject in _objects)
            {
                T component = oneObject.GetComponent<T>();
                if (null != component)
                {
                    ret.Add(component);
                }
            }
            return ret;
        }

        public GameObject GetObject(string fullname)
        {
            foreach (var oneObject in _objects)
            {
                if (oneObject.name == fullname)
                {
                    return oneObject;
                }
            }
            return null;
        }

#if UNITY_EDITOR
        [UnityEditor.MenuItem("GameObject/Framework/Managers/Register", false, 1)]
        public static GameObject CreateRegsiter()
        {
            GameObject newObj = CreateGameObject();
            newObj.name = "Register";
            newObj.AddComponent<Register>();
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