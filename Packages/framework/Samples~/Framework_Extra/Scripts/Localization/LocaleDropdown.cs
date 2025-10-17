using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if IMPORTEDPACKAGE_LOCALIZATION
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
#endif
using TMPro;

namespace Framework.WithDependencies.Localization
{
    public class LocaleDropdown : MonoBehaviour
    {
        [SerializeField] TMP_Dropdown _dropdown;

#if IMPORTEDPACKAGE_LOCALIZATION
        IEnumerator Start()
        {
            // Wait for the localization system to initialize
            yield return LocalizationSettings.InitializationOperation;

            // Generate list of available Locales
            var options = new List<TMP_Dropdown.OptionData>();
            int selected = 0;
            for (int i = 0; i < LocalizationSettings.AvailableLocales.Locales.Count; ++i)
            {
                Locale locale = LocalizationSettings.AvailableLocales.Locales[i];
                if (LocalizationSettings.SelectedLocale == locale)
                    selected = i;
                string localizedName = locale.Identifier.CultureInfo.NativeName;
                options.Add(new TMP_Dropdown.OptionData($"{ localizedName[0].ToString().ToUpper() }{localizedName.Substring(1)}"));
            }
            _dropdown.options = options;

            _dropdown.value = selected;
            _dropdown.onValueChanged.AddListener(LocaleSelected);
        }

        private void LocaleSelected(int localeId)
        {
            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[localeId];
        }
#endif
    }
}