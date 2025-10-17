using UnityEngine;
using UnityEngine.Events;

namespace Framework.Utils
{

    public class FindGameObjectAndAssign : MonoBehaviour
    {
        public enum SearchType { Name, Tag }

        [SerializeField]
        private bool _searchOnStart = true;

        [SerializeField]
        private bool _searchOnEnable = false;

        [SerializeField]
        private SearchType _searchBy = SearchType.Name;

        [SerializeField]
        private string _targetNameOrTag;

        [SerializeField]
        private UnityEvent<GameObject> _found;

        [SerializeField]
        private UnityEvent<string> _didntFind;

        private void Start()
        {
            if (_searchOnStart)
            {
                Search();
            }
        }

        private void OnEnable()
        {
            if (_searchOnEnable)
            {
                Search();
            }
        }

        public void Search()
        {
            GameObject foundObject = null;

            if (_searchBy == SearchType.Name)
            {
                foundObject = GameObject.Find(_targetNameOrTag);
            }
            else if (_searchBy == SearchType.Tag)
            {
                foundObject = GameObject.FindGameObjectWithTag(_targetNameOrTag);
            }

            if (foundObject != null)
            {
                _found?.Invoke(foundObject);
            }
            else
            {
                _didntFind?.Invoke(_targetNameOrTag);
            }
        }

#if UNITY_EDITOR
        [UnityEditor.CustomEditor(typeof(FindGameObjectAndAssign))]
        public class FindGameObjectAndAssignEditor : UnityEditor.Editor
        {
            public override void OnInspectorGUI()
            {
                DrawDefaultInspector();

                if (Application.isPlaying)
                {
                    FindGameObjectAndAssign action = (FindGameObjectAndAssign)target;
                    if (GUILayout.Button("Search"))
                    {
                        action.Search();
                    }
                }
            }
        }
#endif
    }
}