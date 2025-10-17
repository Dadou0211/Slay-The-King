using UnityEngine;

namespace Framework.Utils
{
    public class SwapMaterialUtils : MonoBehaviour
    {
        [SerializeField]
        private int _materialId = 0;

        [SerializeField]
        private Renderer _renderer;

        private void OnEnable()
        {
            if (null == _renderer)
            {
                _renderer = GetComponent<Renderer>();
            }
            if (null == _renderer)
            {
                enabled = false;
            }
        }

        public void SetMaterial(Material newMat)
        {
            Material[] matArray = _renderer.materials;
            matArray[_materialId] = newMat;
            _renderer.materials = matArray;
        }

        public void SetSharedMaterial(Material newMat)
        {
            Material[] matArray = _renderer.sharedMaterials;
            matArray[_materialId] = newMat;
            _renderer.sharedMaterials = matArray;
        }
    }
}