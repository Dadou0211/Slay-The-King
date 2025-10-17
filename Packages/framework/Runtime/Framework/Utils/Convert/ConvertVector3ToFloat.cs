using UnityEngine;
using UnityEngine.Events;

namespace Framework.Utils.Convert
{
    public class ConvertVector3ToFloat: MonoBehaviour
    {
        public enum Axis
        {
            x, y, z
        }

        [SerializeField]
        private Axis _axis = Axis.x;

        [SerializeField]
        private float _factor = 1f;

        public UnityEvent<float> OnConvert;

        public void ConvertWithoutReturn(Vector3 value)
        {
            Convert(value);
        }

        public float Convert(Vector3 value)
        {
            float ret;
            switch (_axis)
            {
                case Axis.x:
                    ret = value.x;
                    break;
                case Axis.y:
                    ret = value.y;
                    break;
                case Axis.z:
                    ret = value.z;
                    break;
                default:
                    ret = 0;
                    break;
            }
            ret *= _factor;

            OnConvert?.Invoke(ret);
            return ret;
        }
    }
}