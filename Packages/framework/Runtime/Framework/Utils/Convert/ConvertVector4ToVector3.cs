using UnityEngine;
using UnityEngine.Events;

namespace Framework.Utils.Convert
{

    public class ConvertVector4ToVector3 : MonoBehaviour
    {
        public enum Axis
        {
            xxx, xxy, xxz, xxw,
            xyx, xyy, xyz, xyw,
            xzx, xzy, xzz, xzw,
            xwx, xwy, xwz, xww,
            yxx, yxy, yxz, yxw,
            yyx, yyy, yyz, yyw,
            yzx, yzy, yzz, yzw,
            ywx, ywy, ywz, yww,
            zxx, zxy, zxz, zxw,
            zyx, zyy, zyz, zyw,
            zzx, zzy, zzz, zzw,
            zwx, zwy, zwz, zww,
            wxx, wxy, wxz, wxw,
            wyx, wyy, wyz, wyw,
            wzx, wzy, wzz, wzw,
            wwx, wwy, wwz, www
        }

        [SerializeField]
        private Axis _axis = Axis.xxx;

        [SerializeField]
        private Vector3 _factor = new Vector3(1, 1, 1);

        public UnityEvent<Vector3> OnConvert;

        public void ConvertWithoutReturn(Vector4 value)
        {
            Convert(value);
        }

        public Vector3 Convert(Vector4 value)
        {
            Vector3 ret;

            switch (_axis)
            {
                case Axis.xxx: ret = new Vector3(value.x, value.x, value.x); break;
                case Axis.xxy: ret = new Vector3(value.x, value.x, value.y); break;
                case Axis.xxz: ret = new Vector3(value.x, value.x, value.z); break;
                case Axis.xxw: ret = new Vector3(value.x, value.x, value.w); break;
                case Axis.xyx: ret = new Vector3(value.x, value.y, value.x); break;
                case Axis.xyy: ret = new Vector3(value.x, value.y, value.y); break;
                case Axis.xyz: ret = new Vector3(value.x, value.y, value.z); break;
                case Axis.xyw: ret = new Vector3(value.x, value.y, value.w); break;
                case Axis.xzx: ret = new Vector3(value.x, value.z, value.x); break;
                case Axis.xzy: ret = new Vector3(value.x, value.z, value.y); break;
                case Axis.xzz: ret = new Vector3(value.x, value.z, value.z); break;
                case Axis.xzw: ret = new Vector3(value.x, value.z, value.w); break;
                case Axis.xwx: ret = new Vector3(value.x, value.w, value.x); break;
                case Axis.xwy: ret = new Vector3(value.x, value.w, value.y); break;
                case Axis.xwz: ret = new Vector3(value.x, value.w, value.z); break;
                case Axis.xww: ret = new Vector3(value.x, value.w, value.w); break;
                case Axis.yxx: ret = new Vector3(value.y, value.x, value.x); break;
                case Axis.yxy: ret = new Vector3(value.y, value.x, value.y); break;
                case Axis.yxz: ret = new Vector3(value.y, value.x, value.z); break;
                case Axis.yxw: ret = new Vector3(value.y, value.x, value.w); break;
                case Axis.yyx: ret = new Vector3(value.y, value.y, value.x); break;
                case Axis.yyy: ret = new Vector3(value.y, value.y, value.y); break;
                case Axis.yyz: ret = new Vector3(value.y, value.y, value.z); break;
                case Axis.yyw: ret = new Vector3(value.y, value.y, value.w); break;
                case Axis.yzx: ret = new Vector3(value.y, value.z, value.x); break;
                case Axis.yzy: ret = new Vector3(value.y, value.z, value.y); break;
                case Axis.yzz: ret = new Vector3(value.y, value.z, value.z); break;
                case Axis.yzw: ret = new Vector3(value.y, value.z, value.w); break;
                case Axis.ywx: ret = new Vector3(value.y, value.w, value.x); break;
                case Axis.ywy: ret = new Vector3(value.y, value.w, value.y); break;
                case Axis.ywz: ret = new Vector3(value.y, value.w, value.z); break;
                case Axis.yww: ret = new Vector3(value.y, value.w, value.w); break;
                case Axis.zxx: ret = new Vector3(value.z, value.x, value.x); break;
                case Axis.zxy: ret = new Vector3(value.z, value.x, value.y); break;
                case Axis.zxz: ret = new Vector3(value.z, value.x, value.z); break;
                case Axis.zxw: ret = new Vector3(value.z, value.x, value.w); break;
                case Axis.zyx: ret = new Vector3(value.z, value.y, value.x); break;
                case Axis.zyy: ret = new Vector3(value.z, value.y, value.y); break;
                case Axis.zyz: ret = new Vector3(value.z, value.y, value.z); break;
                case Axis.zyw: ret = new Vector3(value.z, value.y, value.w); break;
                case Axis.zzx: ret = new Vector3(value.z, value.z, value.x); break;
                case Axis.zzy: ret = new Vector3(value.z, value.z, value.y); break;
                case Axis.zzz: ret = new Vector3(value.z, value.z, value.z); break;
                case Axis.zzw: ret = new Vector3(value.z, value.z, value.w); break;
                case Axis.zwx: ret = new Vector3(value.z, value.w, value.x); break;
                case Axis.zwy: ret = new Vector3(value.z, value.w, value.y); break;
                case Axis.zwz: ret = new Vector3(value.z, value.w, value.z); break;
                case Axis.zww: ret = new Vector3(value.z, value.w, value.w); break;
                case Axis.wxx: ret = new Vector3(value.w, value.x, value.x); break;
                case Axis.wxy: ret = new Vector3(value.w, value.x, value.y); break;
                case Axis.wxz: ret = new Vector3(value.w, value.x, value.z); break;
                case Axis.wxw: ret = new Vector3(value.w, value.x, value.w); break;
                case Axis.wyx: ret = new Vector3(value.w, value.y, value.x); break;
                case Axis.wyy: ret = new Vector3(value.w, value.y, value.y); break;
                case Axis.wyz: ret = new Vector3(value.w, value.y, value.z); break;
                case Axis.wyw: ret = new Vector3(value.w, value.y, value.w); break;
                case Axis.wzx: ret = new Vector3(value.w, value.z, value.x); break;
                case Axis.wzy: ret = new Vector3(value.w, value.z, value.y); break;
                case Axis.wzz: ret = new Vector3(value.w, value.z, value.z); break;
                case Axis.wzw: ret = new Vector3(value.w, value.z, value.w); break;
                case Axis.wwx: ret = new Vector3(value.w, value.w, value.x); break;
                case Axis.wwy: ret = new Vector3(value.w, value.w, value.y); break;
                case Axis.wwz: ret = new Vector3(value.w, value.w, value.z); break;
                case Axis.www: ret = new Vector3(value.w, value.w, value.w); break;
                default: ret = Vector3.zero; break;
            }

            ret = new Vector3(ret.x * _factor.x, ret.y * _factor.y, ret.z * _factor.z);

            OnConvert?.Invoke(ret);

            return ret;
        }

    }

}