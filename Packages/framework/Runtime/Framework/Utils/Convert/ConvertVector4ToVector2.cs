using UnityEngine;
using UnityEngine.Events;

namespace Framework.Utils.Convert
{
    public class ConvertVector4ToVector2 : MonoBehaviour
    {
        public enum Axis
        {
            xy, yx, xz, zx, zy, yz, xx, yy, zz, wx, xw, wy, yw, wz, zw, ww
        }

        [SerializeField]
        private Axis _axis = Axis.xy;

        [SerializeField]
        private Vector2 _factor = new Vector2(1,1);

        public UnityEvent<Vector2> OnConvert;

        public void ConvertWithoutReturn(Vector4 value)
        {
            Convert(value);
        }

        public Vector2 Convert(Vector4 value)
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
                case Axis.wx:
                    ret = new Vector2(value.w, value.x);
                    break;
                case Axis.xw:
                    ret = new Vector2(value.x, value.w);
                    break;
                case Axis.wy:
                    ret = new Vector2(value.w, value.y);
                    break;
                case Axis.yw:
                    ret = new Vector2(value.y, value.w);
                    break;
                case Axis.wz:
                    ret = new Vector2(value.w, value.z);
                    break;
                case Axis.zw:
                    ret = new Vector2(value.z, value.w);
                    break;
                case Axis.ww:
                    ret = new Vector2(value.w, value.w);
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