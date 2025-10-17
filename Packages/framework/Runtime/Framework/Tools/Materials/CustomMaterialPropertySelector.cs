using Framework.Tools.Materials;
using System.Collections;
using UnityEngine;

namespace Packages.framework.Runtime.Framework.Tools.Materials
{
    public abstract class CustomMaterialPropertySelector : CustomMaterialProperties
    {
        public abstract void SetPropertyByName(string name);

    }
}