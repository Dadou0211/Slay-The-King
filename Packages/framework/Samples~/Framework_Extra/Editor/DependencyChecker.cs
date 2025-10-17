using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

namespace Framework.VR.WithDependencies.Editor
{
    [ExecuteInEditMode]
    public class DependencyChecker
    {
        private const string UnityOpenXRPackageDefine = "IMPORTEDPACKAGE_UNITY_OPEN_XR";
        private const string UnityXROculusPackageDefine = "IMPORTEDPACKAGE_UNITY_XR_OCULUS";
        private const string PopcronConsolePackageDefine = "IMPORTEDPACKAGE_POPCRON_CONSOLE";
        private const string ScriptableObjectArchitecturePackageDefine = "IMPORTEDPACKAGE_SCRIPTABLE_OBJECT_ARCHITECTURE";
        private const string BNGFrameworkPackageDefine = "IMPORTEDPACKAGE_BNG_FRAMEWORK";
        private const string UnitySplinesPackageDefine = "IMPORTEDPACKAGE_UNITY_SPLINES";
        private const string LocalizationPackageDefine = "IMPORTEDPACKAGE_LOCALIZATION";
        private const string ThrowLabPackageDefine = "IMPORTEDPACKAGE_THROW_LAB";
        private const string DryWetMidiPackageDefine = "IMPORTEDPACKAGE_DRY_WET_MIDI";
        private const string ObiRopePackageDefine = "IMPORTEDPACKAGE_OBI_ROPE";
        private const string FmodPackageDefine = "IMPORTEDPACKAGE_FMOD_FRAMEWORK";
        private const string MegaFiersPackageDefine = "IMPORTEDPACKAGE_MEGAFIERS";
        private const string BakeryPackageDefine = "IMPORTEDPACKAGE_BAKERY";
        private const string APathfindingProjectPackageDefine = "IMPORTEDPACKAGE_APATHFINDINGPROJECT";
        private const string AddressablePackageDefine = "IMPORTEDPACKAGE_ADDRESSABLE";
        private const string NewtonsoftJsonPackageDefine = "IMPORTEDPACKAGE_NEWTONSOFTJSON";
        private const string NodeCanvasPackageDefine = "IMPORTEDPACKAGE_NODECANVAS";
        private const string VfxUtilityPackageDefine = "IMPORTEDPACKAGE_VFXUTILITY";
        private const string VolumetricFogAndMystPackageDefine = "IMPORTEDPACKAGE_VOLUMETRICFOGANDMYST";
        private const string SectrPackageDefine = "IMPORTEDPACKAGE_SECTR";

        private static bool hasUnityOpenXRPackage;
        private static bool hasUnityXROculusPackage;
        private static bool hasPopcronConsolePackage;
        private static bool hasScriptableObjectArchitecturePackage;
        private static bool hasBNGFrameworkPackage;
        private static bool hasUnitySplinesPackage;
        private static bool hasLocalizationPackage;
        private static bool hasThrowLabPackage;
        private static bool hasDryWetMidiPackage;
        private static bool hasObiRopePackage;
        private static bool hasFmodPackage;
        private static bool hasMegaFiersPackage;
        private static bool hasBakeryPackage;
        private static bool hasAPathfindingProjectPackage;
        private static bool hasAddressablePackage;
        private static bool hasNewtonsoftJsonPackage;
        private static bool hasNodeCanvasPackage;
        private static bool hasVfxUtilityPackage;
        private static bool hasVolumetricFogAndMystPackage;
        private static bool hasSectrPackage;

        private static bool manual;

        [MenuItem("Tools/Framework/Check Dependencies", priority = 1)]
        private static void ManualCheck()
        {
            manual = true;
            Check();
        }

        [DidReloadScripts]
        private static void Check()
        {
            hasUnityOpenXRPackage = DoesTypeExist("OpenXRInput", "UnityEngine.XR.OpenXR.Input");
            hasUnityXROculusPackage = DoesTypeExist("Utils", "Unity.XR.Oculus");
            hasPopcronConsolePackage = DoesTypeExist("Generator", "Popcron.Console");
            hasScriptableObjectArchitecturePackage = DoesTypeExist("GameEventBase", "ScriptableObjectArchitecture");
            hasBNGFrameworkPackage = DoesTypeExist("BNGPlayerController", "BNG");
            hasUnitySplinesPackage = DoesTypeExist("SplineContainer", "UnityEngine.Splines");
            hasLocalizationPackage = DoesTypeExist("LocalizationSettings", "UnityEngine.Localization.Settings");
            hasThrowLabPackage = DoesTypeExist("ThrowHandle", "CloudFine.ThrowLab");
            hasDryWetMidiPackage = DoesTypeExist("Note", "Melanchall.DryWetMidi.Interaction");
            hasObiRopePackage = DoesTypeExist("ObiRope", "Obi");
            hasFmodPackage = DoesTypeExist("StudioEventEmitter", "FMODUnity");
            hasMegaFiersPackage = DoesTypeExist("MegaPathDeform", "MegaFiers");
            hasBakeryPackage = DoesTypeExist("BakeryVolume");
            hasAPathfindingProjectPackage = DoesTypeExist("Seeker", "Pathfinding");
            hasAddressablePackage = DoesTypeExist("AssetReference", "UnityEngine.AddressableAssets");
            hasNewtonsoftJsonPackage = DoesTypeExist("DefaultContractResolver", "Newtonsoft.Json.Serialization");
            hasNodeCanvasPackage = DoesTypeExist("Blackboard", "NodeCanvas.Framework");
            hasVfxUtilityPackage = DoesTypeExist("VFXBinderBase", "UnityEngine.VFX.Utility");
            hasVolumetricFogAndMystPackage = DoesTypeExist("VolumetricFogManager", "VolumetricFogAndMist2");
            hasSectrPackage = DoesTypeExist("SECTR_Sector");

            string[] scriptingDefines = GetScriptingDefines();

            bool hasUnityOpenXRDefine = scriptingDefines.Contains(UnityOpenXRPackageDefine);
            bool hasUnityXROculusDefine = scriptingDefines.Contains(UnityXROculusPackageDefine);
            bool hasPopcronConsolePackageDefine = scriptingDefines.Contains(PopcronConsolePackageDefine);
            bool hasScriptableObjectArchitecturePackageDefine = scriptingDefines.Contains(ScriptableObjectArchitecturePackageDefine);
            bool hasBNGFrameworkPackageDefine = scriptingDefines.Contains(BNGFrameworkPackageDefine);
            bool hasUnitySplinesPackageDefine = scriptingDefines.Contains(UnitySplinesPackageDefine);
            bool hasLocalizationPackageDefine = scriptingDefines.Contains(LocalizationPackageDefine);
            bool hasThrowLabPackageDefine = scriptingDefines.Contains(ThrowLabPackageDefine);
            bool hasDryWetMidiPackageDefine = scriptingDefines.Contains(DryWetMidiPackageDefine);
            bool hasObiRopePackageDefine = scriptingDefines.Contains(ObiRopePackageDefine);
            bool hasFmodPackageDefine = scriptingDefines.Contains(FmodPackageDefine);
            bool hasMegaFiersPackageDefine = scriptingDefines.Contains(MegaFiersPackageDefine);
            bool hasBakeryPackageDefine = scriptingDefines.Contains(BakeryPackageDefine);
            bool hasAPathfindingProjectPackageDefine = scriptingDefines.Contains(APathfindingProjectPackageDefine);
            bool hasAddressablePackageDefine = scriptingDefines.Contains(AddressablePackageDefine);
            bool hasNewtonsoftJsonPackageDefine = scriptingDefines.Contains(NewtonsoftJsonPackageDefine);
            bool hasNodeCanvasPackageDefine = scriptingDefines.Contains(NodeCanvasPackageDefine);
            bool hasVfxUtilityPackageDefine = scriptingDefines.Contains(VfxUtilityPackageDefine);
            bool hasVolumetricFogAndMystPackageDefine = scriptingDefines.Contains(VolumetricFogAndMystPackageDefine);
            bool hasSectrPackageDefine = scriptingDefines.Contains(SectrPackageDefine);

            #region UNITY_OPEN_XR
            // UNITY_OPEN_XR

            if (hasUnityOpenXRPackage && !hasUnityOpenXRDefine)
            {
                if(EditorUtility.DisplayDialog("Framework Dependency Checker",
                    "The \"Open XR Plugin\" package is installed in the project, \"Scripting Define Symbols\" will be automatically configured.",
                    "OK", "Cancel"))
                {
                    AddDefine(UnityOpenXRPackageDefine);
                }
            }
            else if(!hasUnityOpenXRPackage && hasUnityOpenXRDefine)
            {
                if(EditorUtility.DisplayDialog("Framework Dependency Checker",
                   "The \"Open XR Plugin\" package is NOT installed in the project, the concerned \"Scripting Define Symbol\" will be automatically removed.",
                   "OK", "Cancel"))
                {
                    RemoveDefine(UnityOpenXRPackageDefine);
                }
            }
            #endregion

            #region UNITY_XR_OCULUS
            // UNITY_XR_OCULUS

            if (hasUnityXROculusPackage && !hasUnityXROculusDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker", 
                    "The \"Oculus XR Plugin\" package is installed in the project, \"Scripting Define Symbols\" will be automatically configured.", 
                    "OK", "Cancel"))
                {
                    AddDefine(UnityXROculusPackageDefine);
                }
            } else if (!hasUnityXROculusPackage && hasUnityXROculusDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                   "The \"Oculus XR Plugin\" package is NOT installed in the project, the concerned \"Scripting Define Symbol\" will be automatically removed.",
                   "OK", "Cancel"))
                {
                    RemoveDefine(UnityXROculusPackageDefine);
                }
            }
            #endregion

            #region POPCRON_CONSOLE
            // POPCRON_CONSOLE

            if (hasPopcronConsolePackage && !hasPopcronConsolePackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                    "The \"Popcron Console\" package is installed in the project, \"Scripting Define Symbols\" will be automatically configured.",
                    "OK", "Cancel"))
                {
                    AddDefine(PopcronConsolePackageDefine);
                }
            }
            else if (!hasPopcronConsolePackage && hasPopcronConsolePackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                   "The \"Popcron Console\" package is NOT installed in the project, the concerned \"Scripting Define Symbol\" will be automatically removed.",
                   "OK", "Cancel"))
                {
                    RemoveDefine(PopcronConsolePackageDefine);
                }
            }
            #endregion

            #region SCRIPTABLE_OBJECT_ARCHITECTURE
            // SCRIPTABLE_OBJECT_ARCHITECTURE

            if (hasScriptableObjectArchitecturePackage && !hasScriptableObjectArchitecturePackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                    "The \"SO Architecture\" package is installed in the project, \"Scripting Define Symbols\" will be automatically configured.",
                    "OK", "Cancel"))
                {
                    AddDefine(ScriptableObjectArchitecturePackageDefine);
                }
            }
            else if (!hasScriptableObjectArchitecturePackage && hasScriptableObjectArchitecturePackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                   "The \"SO Architecture\" package is NOT installed in the project, the concerned \"Scripting Define Symbol\" will be automatically removed.",
                   "OK", "Cancel"))
                {
                    RemoveDefine(ScriptableObjectArchitecturePackageDefine);
                }
            }
            #endregion

            #region BNG Framework
            // BNG Framework

            if (hasBNGFrameworkPackage && !hasBNGFrameworkPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                    "The \"BNG Framework\" package is installed in the project, \"Scripting Define Symbols\" will be automatically configured.",
                    "OK", "Cancel"))
                {
                    AddDefine(BNGFrameworkPackageDefine);
                }
            }
            else if (!hasBNGFrameworkPackage && hasBNGFrameworkPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                   "The \"BNG Framework\" package is NOT installed in the project, the concerned \"Scripting Define Symbol\" will be automatically removed.",
                   "OK", "Cancel"))
                {
                    RemoveDefine(BNGFrameworkPackageDefine);
                }
            }
            #endregion

            #region UNITY SPLINES
            // BNG Framework

            if (hasUnitySplinesPackage && !hasUnitySplinesPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                    "The \"Unity Splines\" package is installed in the project, \"Scripting Define Symbols\" will be automatically configured.",
                    "OK", "Cancel"))
                {
                    AddDefine(UnitySplinesPackageDefine);
                }
            }
            else if (!hasUnitySplinesPackage && hasUnitySplinesPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                   "The \"Unity Splines\" package is NOT installed in the project, the concerned \"Scripting Define Symbol\" will be automatically removed.",
                   "OK", "Cancel"))
                {
                    RemoveDefine(UnitySplinesPackageDefine);
                }
            }
            #endregion

            #region LOCALIZATION
            // LOCALIZATION

            if (hasLocalizationPackage && !hasLocalizationPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                    "The \"Localization Plugin\" package is installed in the project, \"Scripting Define Symbols\" will be automatically configured.",
                    "OK", "Cancel"))
                {
                    AddDefine(LocalizationPackageDefine);
                }
            }
            else if (!hasLocalizationPackage && hasLocalizationPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                   "The \"Localization Plugin\" package is NOT installed in the project, the concerned \"Scripting Define Symbol\" will be automatically removed.",
                   "OK", "Cancel"))
                {
                    RemoveDefine(LocalizationPackageDefine);
                }
            }
            #endregion

            #region THROW_LAB
            // THROW_LAB

            if (hasThrowLabPackage && !hasThrowLabPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                    "The \"Throw Lab Plugin\" package is installed in the project, \"Scripting Define Symbols\" will be automatically configured.",
                    "OK", "Cancel"))
                {
                    AddDefine(ThrowLabPackageDefine);
                }
            }
            else if (!hasThrowLabPackage && hasThrowLabPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                   "The \"Throw Lab Plugin\" package is NOT installed in the project, the concerned \"Scripting Define Symbol\" will be automatically removed.",
                   "OK", "Cancel"))
                {
                    RemoveDefine(ThrowLabPackageDefine);
                }
            }
            #endregion

            #region DRY_WET_MIDI
            // DRY_WET_MIDI

            if (hasDryWetMidiPackage && !hasDryWetMidiPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                    "The \"DryWetMidi Plugin\" package is installed in the project, \"Scripting Define Symbols\" will be automatically configured.",
                    "OK", "Cancel"))
                {
                    AddDefine(DryWetMidiPackageDefine);
                }
            }
            else if (!hasDryWetMidiPackage && hasDryWetMidiPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                   "The \"DryWetMidi Plugin\" package is NOT installed in the project, the concerned \"Scripting Define Symbol\" will be automatically removed.",
                   "OK", "Cancel"))
                {
                    RemoveDefine(DryWetMidiPackageDefine);
                }
            }
            #endregion

            #region OBI_ROPE
            // OBI_ROPE

            if (hasObiRopePackage && !hasObiRopePackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                    "The \"ObiRope Plugin\" package is installed in the project, \"Scripting Define Symbols\" will be automatically configured.",
                    "OK", "Cancel"))
                {
                    AddDefine(ObiRopePackageDefine);
                }
            }
            else if (!hasObiRopePackage && hasObiRopePackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                   "The \"ObiRope Plugin\" package is NOT installed in the project, the concerned \"Scripting Define Symbol\" will be automatically removed.",
                   "OK", "Cancel"))
                {
                    RemoveDefine(ObiRopePackageDefine);
                }
            }
            #endregion

            #region FMOD
            // FMOD

            if (hasFmodPackage && !hasFmodPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                    "The \"Fmod Plugin\" package is installed in the project, \"Scripting Define Symbols\" will be automatically configured.",
                    "OK", "Cancel"))
                {
                    AddDefine(FmodPackageDefine);
                }
            }
            else if (!hasFmodPackage && hasFmodPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                   "The \"Fmod Plugin\" package is NOT installed in the project, the concerned \"Scripting Define Symbol\" will be automatically removed.",
                   "OK", "Cancel"))
                {
                    RemoveDefine(FmodPackageDefine);
                }
            }
            #endregion

            #region MegaFiers
            // MegaFiers

            if (hasMegaFiersPackage && !hasMegaFiersPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                    "The \"MegaFiers Plugin\" package is installed in the project, \"Scripting Define Symbols\" will be automatically configured.",
                    "OK", "Cancel"))
                {
                    AddDefine(MegaFiersPackageDefine);
                }
            }
            else if (!hasMegaFiersPackage && hasMegaFiersPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                   "The \"MegaFiers Plugin\" package is NOT installed in the project, the concerned \"Scripting Define Symbol\" will be automatically removed.",
                   "OK", "Cancel"))
                {
                    RemoveDefine(MegaFiersPackageDefine);
                }
            }
            #endregion

            #region BAKERY
            // BAKERY

            if (hasBakeryPackage && !hasBakeryPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                    "The \"Bakery Plugin\" package is installed in the project, \"Scripting Define Symbols\" will be automatically configured.",
                    "OK", "Cancel"))
                {
                    AddDefine(BakeryPackageDefine);
                }
            }
            else if (!hasBakeryPackage && hasBakeryPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                   "The \"Bakery Plugin\" package is NOT installed in the project, the concerned \"Scripting Define Symbol\" will be automatically removed.",
                   "OK", "Cancel"))
                {
                    RemoveDefine(BakeryPackageDefine);
                }
            }
            #endregion

            #region APATHFINDINGPROJECT
            // APATHFINDINGPROJECT

            if (hasAPathfindingProjectPackage && !hasAPathfindingProjectPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                    "The \"APathfinding Project Plugin\" package is installed in the project, \"Scripting Define Symbols\" will be automatically configured.",
                    "OK", "Cancel"))
                {
                    AddDefine(APathfindingProjectPackageDefine);
                }
            }
            else if (!hasAPathfindingProjectPackage && hasAPathfindingProjectPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                   "The \"APathfinding Project Plugin\" package is NOT installed in the project, the concerned \"Scripting Define Symbol\" will be automatically removed.",
                   "OK", "Cancel"))
                {
                    RemoveDefine(APathfindingProjectPackageDefine);
                }
            }
            #endregion

            #region ADDRESSABLE
            // ADDRESSABLE

            if (hasAddressablePackage && !hasAddressablePackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                    "The \"Addressable\" package is installed in the project, \"Scripting Define Symbols\" will be automatically configured.",
                    "OK", "Cancel"))
                {
                    AddDefine(AddressablePackageDefine);
                }
            }
            else if (!hasAddressablePackage && hasAddressablePackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                   "The \"Addressable\" package is NOT installed in the project, the concerned \"Scripting Define Symbol\" will be automatically removed.",
                   "OK", "Cancel"))
                {
                    RemoveDefine(AddressablePackageDefine);
                }
            }
            #endregion

            #region NEWTONSOFTJSON
            // NEWTONSOFTJSON

            if (hasNewtonsoftJsonPackage && !hasNewtonsoftJsonPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                    "The \"Newtonsoft Json\" package is installed in the project, \"Scripting Define Symbols\" will be automatically configured.",
                    "OK", "Cancel"))
                {
                    AddDefine(NewtonsoftJsonPackageDefine);
                }
            }
            else if (!hasAddressablePackage && hasAddressablePackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                   "The \"Newtonsoft Json\" package is NOT installed in the project, the concerned \"Scripting Define Symbol\" will be automatically removed.",
                   "OK", "Cancel"))
                {
                    RemoveDefine(NewtonsoftJsonPackageDefine);
                }
            }
            #endregion

            #region NODECANVAS
            // NODECANVAS

            if (hasNodeCanvasPackage && !hasNodeCanvasPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                    "The \"NodeCanvas\" package is installed in the project, \"Scripting Define Symbols\" will be automatically configured.",
                    "OK", "Cancel"))
                {
                    AddDefine(NodeCanvasPackageDefine);
                }
            }
            else if (!hasNodeCanvasPackage && hasNodeCanvasPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                   "The \"NodeCanvas\" package is NOT installed in the project, the concerned \"Scripting Define Symbol\" will be automatically removed.",
                   "OK", "Cancel"))
                {
                    RemoveDefine(NodeCanvasPackageDefine);
                }
            }
            #endregion

            #region VFXUTILITY
            // VFXUTILITY

            if (hasVfxUtilityPackage && !hasVfxUtilityPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                    "The \"Vfx Utility\" package is installed in the project, \"Scripting Define Symbols\" will be automatically configured.",
                    "OK", "Cancel"))
                {
                    AddDefine(VfxUtilityPackageDefine);
                }
            }
            else if (!hasNodeCanvasPackage && hasNodeCanvasPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                   "The \"Vfx Utility\" package is NOT installed in the project, the concerned \"Scripting Define Symbol\" will be automatically removed.",
                   "OK", "Cancel"))
                {
                    RemoveDefine(VfxUtilityPackageDefine);
                }
            }
            #endregion

            #region VOLUMETRICFOGANDMYST
            // VOLUMETRICFOGANDMYST

            if (hasVolumetricFogAndMystPackage && !hasVolumetricFogAndMystPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                    "The \"Volumetric Fog And Myst 2\" package is installed in the project, \"Scripting Define Symbols\" will be automatically configured.",
                    "OK", "Cancel"))
                {
                    AddDefine(VolumetricFogAndMystPackageDefine);
                }
            }
            else if (!hasVolumetricFogAndMystPackage && hasVolumetricFogAndMystPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                   "The \"Volumetric Fog And Myst 2\" package is NOT installed in the project, the concerned \"Scripting Define Symbol\" will be automatically removed.",
                   "OK", "Cancel"))
                {
                    RemoveDefine(VolumetricFogAndMystPackageDefine);
                }
            }
            #endregion

            #region SECTR
            // SECTR

            if (hasSectrPackage && !hasSectrPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                    "The \"Sectr\" package is installed in the project, \"Scripting Define Symbols\" will be automatically configured.",
                    "OK", "Cancel"))
                {
                    AddDefine(SectrPackageDefine);
                }
            }
            else if (!hasSectrPackage && hasSectrPackageDefine)
            {
                if (EditorUtility.DisplayDialog("Framework Dependency Checker",
                   "The \"Sectr\" package is NOT installed in the project, the concerned \"Scripting Define Symbol\" will be automatically removed.",
                   "OK", "Cancel"))
                {
                    RemoveDefine(SectrPackageDefine);
                }
            }
            #endregion

            if (manual)
            {
                manual = false;
                EditorUtility.DisplayDialog("Framework Dependency Checker", "Scripting Define Symbols configured.", "OK");
            }
        }

        public static bool DoesTypeExist(string className, string ns = null)
        {
            var foundType = (from assembly in AppDomain.CurrentDomain.GetAssemblies()
                             from type in GetTypesSafe(assembly)
                             where type.Name == className && (ns == null || type.Namespace == ns)
                             select type).FirstOrDefault();

            return foundType != null;
        }
        private static IEnumerable<Type> GetTypesSafe(Assembly assembly)
        {
            Type[] types;

            try
            {
                types = assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException e)
            {
                types = e.Types;
            }

            return types.Where(x => x != null);
        }

        static private void RemoveDefine(string define)
        {
            AddOrRemoveDefine(false, define);
        }

        static private void AddDefine(string define)
        {
            AddOrRemoveDefine(true, define);
        }

        private static string[] GetScriptingDefines()
        {
            var group = GetBuildTargetGroup();
            string scriptingDefine = PlayerSettings.GetScriptingDefineSymbolsForGroup(group);
            return scriptingDefine.Split(';');
        }

        static private void AddOrRemoveDefine(bool add, string define)
        {
            var group = GetBuildTargetGroup();
            string scriptingDefine = PlayerSettings.GetScriptingDefineSymbolsForGroup(group);
            string[] scriptingDefines = scriptingDefine.Split(';');
            List<string> listDefines = scriptingDefines.ToList();
            if (add)
            {
                listDefines.Add(define);
            }
            else
            {
                listDefines.Remove(define);
            }
            string newDefines = string.Join(";", listDefines.ToArray());
            var target = UnityEditor.Build.NamedBuildTarget.FromBuildTargetGroup(group);
            PlayerSettings.SetScriptingDefineSymbols(target, newDefines);
        }

        private static BuildTargetGroup GetBuildTargetGroup()
        {
            var target = EditorUserBuildSettings.activeBuildTarget;
            return BuildPipeline.GetBuildTargetGroup(target);
        }
    }
}
