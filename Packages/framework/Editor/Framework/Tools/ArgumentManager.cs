using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Framework.Tools.Editor
{
    public class ArgumentManager
    {
        public static string GetArgument(string name)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i].Contains(name))
                {
                    return args[i + 1];
                }
            }
            return null;
        }
    }
}
