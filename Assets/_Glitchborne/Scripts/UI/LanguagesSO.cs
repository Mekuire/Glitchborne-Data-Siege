using System.Collections.Generic;
using UnityEngine;

namespace Glitchborne
{
    [CreateAssetMenu(fileName = "LanguagesSO", menuName = "SO/LanguagesSO")]
    public class LanguagesSO : ScriptableObject
    {
        [SerializeField] private LanguageInfo[] languages;

        private Dictionary<string, string> _languageDict;

        public string GetLanguageName(string code)
        {
            EnsureInitialized();
            return _languageDict.TryGetValue(code, out var name) ? name : "";
        }

        public bool TryGetLanguageName(string code, out string name)
        {
            EnsureInitialized();
            return _languageDict.TryGetValue(code, out name);
        }

        private void EnsureInitialized()
        {
            if (_languageDict != null) return;

            _languageDict = new Dictionary<string, string>();

            foreach (var lang in languages)
            {
                if (!_languageDict.ContainsKey(lang.code))
                    _languageDict.Add(lang.code, lang.name);
            }
        }

        [System.Serializable]
        public class LanguageInfo
        {
            public string code;
            public string name;
        }
    }
}
