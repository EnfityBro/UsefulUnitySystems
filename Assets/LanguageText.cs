using System;
using UnityEngine;
using TMPro;

namespace Enfity.UsefulUnitySystems
{
    /// <summary>
    /// This script allows you to create a simple text translation system for other languages.
    /// </summary>
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class LanguageText : MonoBehaviour
    {
        [SerializeField] private string[] textArray;
        private TextMeshProUGUI textField;

        private const int defaultLanguageIndex = 0;
        private const string languageKey = "LanguageIndex";

        private static event Action<int> OnLanguageChanged;

        private void Awake()
        {
            textField = GetComponent<TextMeshProUGUI>();
        }

        private void OnEnable()
        {
            // Subscribe on OnLanguageChanged action for
            // automatic update all existing instances
            OnLanguageChanged += UpdateLanguageText;

            UpdateLanguageText(GetCurrentLanguage());
        }

        private void OnDisable()
        {
            OnLanguageChanged -= UpdateLanguageText;
        }

        /// <summary>
        /// Sets translations for all texts in the language of the specified index.
        /// </summary>
        public static void SetLanguage(int languageIndex)
        {
            PlayerPrefs.SetInt(languageKey, languageIndex);
            OnLanguageChanged?.Invoke(languageIndex);
        }

        private static int GetCurrentLanguage()
        {
            return PlayerPrefs.GetInt(languageKey, defaultLanguageIndex);
        }

        private void UpdateLanguageText(int languageIndex)
        {
            if ((textArray == null) || (textArray.Length == 0))
            {
                Debug.LogError($"'{nameof(textArray)}' is empty on {gameObject.name}. Language won't be applied.");
                return;
            }

            if ((languageIndex < 0) || (languageIndex >= textArray.Length))
            {
                Debug.LogError($"Language index {languageIndex} is out of range for {gameObject.name}. Language won't be applied.");
                return;
            }

            textField.text = textArray[languageIndex];
        }
    }
}



/*

How to use:
1. Attach this script to TextMeshPro game object.
2. Add text elements to the "textArray" field in the Inspector window.
   (These elements are translations of the source text into other languages)
3. When the player changes the language (for example, by clicking on a button in a menu), just call the SetLanguage() method.

*/