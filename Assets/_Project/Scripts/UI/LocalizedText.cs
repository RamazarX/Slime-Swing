using UnityEngine;
using TMPro;
using SlimeSwing.Core;

namespace SlimeSwing.UI
{
    [RequireComponent(typeof(TextMeshProUGUI))]
    public class LocalizedText : MonoBehaviour
    {
        [SerializeField] private string key;
        private TextMeshProUGUI tmp;

        private void Awake() => tmp = GetComponent<TextMeshProUGUI>();

        private void OnEnable()
        {
            LocalizationManager.OnLanguageChanged += UpdateText;
            UpdateText();
        }

        private void OnDisable() => LocalizationManager.OnLanguageChanged -= UpdateText;

        public void SetKey(string newKey)
        {
            key = newKey;
            UpdateText();
        }

        public void UpdateText()
        {
            if (tmp == null) tmp = GetComponent<TextMeshProUGUI>();
            if (tmp != null && !string.IsNullOrEmpty(key))
                tmp.text = LocalizationManager.Get(key);
        }
    }
}
