using UnityEngine;
using System;

namespace Framework.PropertyAttributes
{
    public class RequireInterfaceAttribute : PropertyAttribute
    {
        public readonly Type type;

        public RequireInterfaceAttribute(Type type)
        {
            this.type = type;
        }
    }
}