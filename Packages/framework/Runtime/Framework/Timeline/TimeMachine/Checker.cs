using System.Collections.Generic;
using UnityEngine;

namespace Framework.Timeline.TimeMachine
{
    [AddComponentMenu("Framework/Timeline/TimeMachine/Checker")]
    public class Checker : MonoBehaviour
    {
        [SerializeField]
        protected bool currentValue = false;

        private void Awake()
        {
            listeners = new List<IValueChangeListener>();
        }


        public virtual bool Check()
        {
            return currentValue;
        }

        public void UpdateValue(bool newValue)
        {
            currentValue = newValue;
            NotifyListenersValueChanged();
        }

        public interface IValueChangeListener
        {
            void OnValueChanged(bool newValue);
        }

        private List<IValueChangeListener> listeners;

        public void AddListener(IValueChangeListener oneListener)
        {
            if (null != oneListener && !listeners.Contains(oneListener))
                listeners.Add(oneListener);
        }

        public void RemoveListener(IValueChangeListener oneListener)
        {
            if (null != oneListener && listeners.Contains(oneListener))
                listeners.Remove(oneListener);
        }


        private void NotifyListenersValueChanged()
        {
            foreach (var oneListener in listeners)
            {
                oneListener.OnValueChanged(currentValue);
            }
        }

#if UNITY_EDITOR
        [UnityEditor.MenuItem("GameObject/Framework/TimeMachine/Checker", false, 0)]
        public static void CreateChecker()
        {
            GameObject newObj = new();
            UnityEditor.Selection.activeObject = newObj;
            newObj.transform.position = Vector3.zero; 
            newObj.transform.localScale = Vector3.one;
            newObj.transform.rotation = Quaternion.identity;
            newObj.name = "Checker";
            newObj.AddComponent<Checker>();
        }
#endif
    }
}