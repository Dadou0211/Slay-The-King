using UnityEngine;
using UnityEngine.Events;

namespace Framework.Utils.Scale
{
    public class ScaleVector2: MonoBehaviour
    {
        [SerializeField]
        private Vector2 _factor = new Vector2(1,1);

        public enum TimeDeltaFactor
        {
            none, deltaTime, fixedDeltaTime
        }

        [SerializeField]
        [Tooltip("If you want to scale the value with Time.deltaTime/fixedDeltaTime")]
        private TimeDeltaFactor _timeDeltaFactor = TimeDeltaFactor.none;


        public UnityEvent<Vector2> OnScale;

        public void ScaleWithoutReturn(Vector2 value)
        {
            Scale(value);
        }

        public Vector2 Scale(Vector2 value)
        {
            Vector2 ret = new Vector2(value.x * _factor.x, value.y * _factor.y);

            if (_timeDeltaFactor == TimeDeltaFactor.fixedDeltaTime)
            {
                ret *= Time.fixedDeltaTime;
            }
            else if (_timeDeltaFactor == TimeDeltaFactor.deltaTime)
            {
                ret *= Time.deltaTime;
            }

            OnScale?.Invoke(ret);

            return ret;
        }
    }
}