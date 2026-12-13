using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SlimeSwing.Core;

namespace SlimeSwing.UI
{
    public class ShopUIController : MonoBehaviour
    {
        private const int PRICE_SHIELD = 150;
        private const int PRICE_TONGUE = 150;
        private const int PRICE_GRAVITY = 150;

        [SerializeField] private Button buyShieldBtn;
        [SerializeField] private Button buyTongueBtn;
        [SerializeField] private Button buyGravityBtn;
        [SerializeField] private Button[] skinButtons;

        private void OnEnable()
        {
            RefreshShop();
            if (SkinManager.Instance != null) SkinManager.Instance.OnSkinsChanged += RefreshShop;
            if (BoosterManager.Instance != null) BoosterManager.Instance.OnBoostersChanged += RefreshShop;
            LocalizationManager.OnLanguageChanged += RefreshShop;
        }

        private void OnDisable()
        {
            if (SkinManager.Instance != null) SkinManager.Instance.OnSkinsChanged -= RefreshShop;
            if (BoosterManager.Instance != null) BoosterManager.Instance.OnBoostersChanged -= RefreshShop;
            LocalizationManager.OnLanguageChanged -= RefreshShop;
        }

        private void Start()
        {
            if (buyShieldBtn) buyShieldBtn.onClick.AddListener(() => BuyBooster(0));
            if (buyTongueBtn) buyTongueBtn.onClick.AddListener(() => BuyBooster(1));
            if (buyGravityBtn) buyGravityBtn.onClick.AddListener(() => BuyBooster(2));

            if (skinButtons != null)
            {
                for (int i = 0; i < skinButtons.Length; i++)
                {
                    int idx = i;
                    if (skinButtons[i] != null)
                        skinButtons[i].onClick.AddListener(() => SkinManager.Instance?.BuyOrEquip(idx));
                }
            }
            RefreshShop();
        }

        private void BuyBooster(int type)
        {
            if (WinstreakManager.Instance == null || BoosterManager.Instance == null) return;
            int price = type == 0 ? PRICE_SHIELD : (type == 1 ? PRICE_TONGUE : PRICE_GRAVITY);
            if (!WinstreakManager.Instance.SpendCoins(price)) return;

            if (type == 0) BoosterManager.Instance.AddShield(1);
            else if (type == 1) BoosterManager.Instance.AddLongTongue(1);
            else BoosterManager.Instance.AddLowGravity(1);
        }

        public void RefreshShop()
        {
            string buy = LocalizationManager.Get("BUY");
            if (BoosterManager.Instance != null)
            {
                SetBtnText(buyShieldBtn, $"{LocalizationManager.Get("SHIELD")} ({BoosterManager.Instance.ShieldCount})\n{buy} {PRICE_SHIELD}");
                SetBtnText(buyTongueBtn, $"{LocalizationManager.Get("TONGUE")} ({BoosterManager.Instance.LongTongueCount})\n{buy} {PRICE_TONGUE}");
                SetBtnText(buyGravityBtn, $"{LocalizationManager.Get("GRAVITY")} ({BoosterManager.Instance.LowGravityCount})\n{buy} {PRICE_GRAVITY}");
            }

            if (SkinManager.Instance != null && skinButtons != null)
            {
                var skins = SkinManager.Instance.Skins;
                for (int i = 0; i < skinButtons.Length && i < skins.Length; i++)
                {
                    var s = skins[i];
                    string status = SkinManager.Instance.EquippedSkinId == s.id
                        ? LocalizationManager.Get("EQUIPPED")
                        : (SkinManager.Instance.IsUnlocked(s.id) ? LocalizationManager.Get("EQUIP") : $"{buy} {s.price}");
                    SetBtnText(skinButtons[i], $"{s.displayName}\n{status}");
                }
            }
        }

        private void SetBtnText(Button btn, string text)
        {
            if (btn == null) return;
            var tmp = btn.GetComponentInChildren<TextMeshProUGUI>();
            if (tmp != null) tmp.text = text;
        }

        public void Setup(Button shd, Button tng, Button grv, Button[] skins)
        {
            buyShieldBtn = shd; buyTongueBtn = tng; buyGravityBtn = grv; skinButtons = skins;
        }
    }
}
