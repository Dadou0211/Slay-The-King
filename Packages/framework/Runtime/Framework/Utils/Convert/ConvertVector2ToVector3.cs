using UnityEngine;
using UnityEngine.Events;

namespace Framework.Utils.Convert
{
    public class ConvertVector2ToVector3 : MonoBehaviour
    {
        public enum Vector2Axis
        {
            x, y, zero
        }

        [SerializeField]
        [Tooltip("Drag&Drop a Transform if you want to translate the origin")]
        private Transform _relativeDirection;

        [SerializeField]
        private float _factorX = 1f;

        [SerializeField]
        private Vector2Axis _vector3XValue = Vector2Axis.zero;

        [SerializeField]
        private float _factorY = 1f;

        [SerializeField]
        private Vector2Axis _vector3YValue = Vector2Axis.zero;

        [SerializeField]
        private float _factorZ = 1f;

        [SerializeField]
        private Vector2Axis _vector3ZValue = Vector2Axis.zero;

        public UnityEvent<Vector3> OnConvert;

        public void ConvertWithoutReturn(Vector2 value)
        {
            Convert(value);
        }

        public Vector3 Convert(Vector2 value)
        {
            float xValue = 0;
            switch (_vector3XValue)
            {
                case Vector2Axis.x:
                    xValue = value.x;
                    break;
                case Vector2Axis.y:
                    xValue = value.y;
                    break;
                case Vector2Axis.zero:
                    break;
            }
            xValue *= _factorX;

            float yValue = 0;
            switch (_vector3YValue)
            {
                case Vector2Axis.x:
                    yValue = value.x;
                    break;
                case Vector2Axis.y:
                    yValue = value.y;
                    break;
                case Vector2Axis.zero:
                    break;
            }
            yValue *= _factorY;

            float zValue = 0;
            switch (_vector3ZValue)
            {
                case Vector2Axis.x:
                    zValue = value.x;
                    break;
                case Vector2Axis.y:
                    zValue = value.y;
                    break;
                case Vector2Axis.zero:
                    break;
            }
            zValue *= _factorZ;

            Vector3 retLocalSpace = new Vector3(xValue, yValue, zValue);
            Vector3 ret = null != _relativeDirection ? _relativeDirection.TransformDirection(retLocalSpace) : retLocalSpace;

            OnConvert?.Invoke(ret);
            return ret;
        }
    }
}