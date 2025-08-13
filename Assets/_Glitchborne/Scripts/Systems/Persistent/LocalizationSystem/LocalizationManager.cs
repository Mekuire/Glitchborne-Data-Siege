using System;
using System.Collections;
using Heroicsolo.DI;
using UnityEngine;
using UnityEngine.Localization.Settings;

namespace Glitchborne
{
    public class LocalizationManager : SystemBase
    {
        public void SetLocale(string localeCode)
        {
            // "en", "ru", "uk"
            StartCoroutine(SetLocaleCoroutine(localeCode));
        }

        public void FindLocalizedString(string tableName, string key, Action<string> callback)
        {
            StartCoroutine(GetLocalizedString(tableName, key, callback));
        }

        public string GetCurrentLanguage()
        {
            return LocalizationSettings.SelectedLocale.Identifier.Code;
        }
        
        private IEnumerator GetLocalizedString(string tableName, string key, Action<string> callback)
        {
            yield return LocalizationSettings.InitializationOperation;

            var tableOp = LocalizationSettings.StringDatabase.GetTableAsync(tableName);
            yield return tableOp;

            if (tableOp.Result)
            {
                var entry = tableOp.Result.GetEntry(key); 
                callback?.Invoke(entry.GetLocalizedString());
            }
            else
            {
                Debug.LogWarning($"Ключ '{key}' не найден в таблице '{tableName}'");
            }
        }

        private IEnumerator SetLocaleCoroutine(string localeCode)
        {
            yield return LocalizationSettings.InitializationOperation;

            var locales = LocalizationSettings.AvailableLocales.Locales;
            foreach (var locale in locales)
            {
                if (locale.Identifier.Code == localeCode)
                {
                    LocalizationSettings.SelectedLocale = locale;
                    yield break;
                }
            }

            Debug.LogWarning("Локаль с кодом " + localeCode + " не найдена!");
        }
    }
}
