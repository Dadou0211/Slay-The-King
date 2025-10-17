using UnityEngine;
using UnityEngine.Events;

namespace Framework.Utils.Convert
{
    public class ConvertVector3ToQuaternion : MonoBehaviour
    {
        [SerializeField]
        private Vector3 _upVector = Vector3.up;

        public UnityEvent<Quaternion> OnConvert;

        public void ConvertWithoutReturn(Vector3 value)
        {
            Convert(value);
        }

        public Quaternion Convert(Vector3 value)
        {
            Quaternion ret = Quaternion.LookRotation(value, _upVector);
            OnConvert?.Invoke(ret);
            return ret;
        }
    }
}