using UnityEngine;
using UnityEngine.Events;

namespace Framework.Utils.Convert
{
    public class ConvertVector3ToVector2 : MonoBehaviour
    {
        public enum Axis
        {
            xy, yx, xz, zx, zy, yz, xx, yy, zz
        }

        [SerializeField]
        private Axis _axis = Axis.xy;

        [SerializeField]
        private Vector2 _factor = new Vector2(1,1);

        public UnityEvent<Vector2> OnConvert;

        public void ConvertWithoutReturn(Vector3 value)
        {
            Convert(value);
        }

        public Vector2 Convert(Vector3 value)
        {
            Vector2 ret;
            switch (_axis)
            {
                case Axis.xy:
                    ret = new Vector2(value.x, value.y);
                    break;
                case Axis.yx:
                    ret = new Vector2(value.y, value.x);
                    break;
                case Axis.xz:
                    ret = new Vector2(value.x, value.z);
                    break;
                case Axis.zx:
                    ret = new Vector2(value.z, value.x);
                    break;
                case Axis.zy:
                    ret = new Vector2(value.z, value.y);
                    break;
                case Axis.yz:
                    ret = new Vector2(value.y, value.z);
                    break;
                case Axis.xx:
                    ret = new Vector2(value.x, value.x);
                    break;
                case Axis.yy:
                    ret = new Vector2(value.y, value.y);
                    break;
                case Axis.zz:
                    ret = new Vector2(value.z, value.z);
                    break;
                default:
                    ret = Vector2.zero;
                    break;
            }

            ret *= _factor;

            OnConvert?.Invoke(ret);
            return ret;
        }
    }
}