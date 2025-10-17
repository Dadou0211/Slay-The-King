using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Core
{
    [AddComponentMenu("Framework/Core/ActionList")]
    public class ActionList : MonoBehaviour
    {
        [SerializeField]
        private List<Action> actionList = new List<Action>();

        public void PlayDelayedAction(string actionName)
        {
            PlayActionWithDelay(actionName);
        }

        public void PlayActionWithDelay(string actionName, float delay = -1)
        {
            foreach(Action oneAction in actionList)
            {
                if (oneAction.gameObject.name.Trim().ToLower() == actionName.Trim().ToLower())
                {
                    if (-1 == delay)
                    {
                        oneAction.ActWithDelay();
                    } else {
                        oneAction.DelayedAct(delay);
                    }
                }
            }
        }

        public void PlayAction(string actionName)
        {
            foreach (Action oneAction in actionList)
            {
                if (oneAction.gameObject.name.Trim().ToLower() == actionName.Trim().ToLower())
                {
                    oneAction.Act();
                }
            }
        }
    }
}
