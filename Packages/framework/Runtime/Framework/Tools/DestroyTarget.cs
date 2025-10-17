using UnityEngine;

namespace Framework.Tools
{
    public class DestroyTarget : MonoBehaviour
    {
        [SerializeField]
        private GameObject targetGameObject;

        [SerializeField]
        private Component targetComponent;

        public void SetTargetGameObject(GameObject target)
        {
            targetGameObject = target;
        }

        public void SetTargetComponent(Component target)
        {
            targetComponent = target;
        }

        public void DestroyGameObject()
        {
            Destroy(targetGameObject);          
        }

        public void DestroyGameObject(GameObject target)
        {
            Destroy(target);
        }

        public void DestroyComponent()
        {
            Destroy(targetComponent);
        }

        public void DestroyComponent(Component target)
        {
            Destroy(target);
        }


        public void DestroyGameObjectWidthDelay(float delay)
        {
            Destroy(targetGameObject, delay);
        }

        public void DestroyGameObjectWidthDelay(GameObject target, float delay)
        {
            Destroy(target, delay);
        }

        public void DestroyComponentWidthDelay(float delay)
        {
            Destroy(targetComponent, delay);
        }

        public void DestroyComponentWidthDelay(Component target, float delay)
        {
            Destroy(target, delay);
        }
    }
}