using System;
using UnityEngine;
using SlimeSwing.Player;

namespace SlimeSwing.Core
{
    [Serializable]
    public struct SkinData
    {
        public string id;
        public string displayName;
        public int price;
        public Color baseColor;
        public Color emissionColor;
    }

    public class SkinManager : MonoBehaviour
    {
        private const string KEY_EQUIPPED = "SlimeSwing_EquippedSkin";
        private const string KEY_UNLOCKED_PREFIX = "SlimeSwing_SkinUnlocked_";

        public static SkinManager Instance { get; private set; }

        public SkinData[] Skins { get; private set; } = new SkinData[]
        {
            new SkinData { id = "neon_green", displayName = "NEON SLIME", price = 0, baseColor = new Color(0.2f, 1f, 0.35f), emissionColor = new Color(0.1f, 0.6f, 0.2f) },
            new SkinData { id = "cyber_cyan", displayName = "CYBER CYAN", price = 300, baseColor = new Color(0.1f, 0.9f, 1f), emissionColor = new Color(0.05f, 0.5f, 0.7f) },
            new SkinData { id = "lava_core", displayName = "LAVA CORE", price = 600, baseColor = new Color(1f, 0.3f, 0.1f), emissionColor = new Color(0.8f, 0.15f, 0.05f) },
            new SkinData { id = "golden_king", displayName = "GOLD KING", price = 1200, baseColor = new Color(1f, 0.85f, 0.15f), emissionColor = new Color(0.7f, 0.55f, 0.05f) }
        };

        public string EquippedSkinId { get; private set; }
        public event Action OnSkinsChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            EquippedSkinId = PlayerPrefs.GetString(KEY_EQUIPPED, Skins[0].id);
        }

        private void Start()
        {
            ApplyEquippedSkin();
        }

        public bool IsUnlocked(string skinId)
        {
            if (skinId == Skins[0].id) return true;
            return PlayerPrefs.GetInt(KEY_UNLOCKED_PREFIX + skinId, 0) == 1;
        }

        public bool BuyOrEquip(int index)
        {
            if (index < 0 || index >= Skins.Length) return false;
            var skin = Skins[index];

            if (IsUnlocked(skin.id))
            {
                Equip(skin.id);
                return true;
            }

            if (WinstreakManager.Instance != null && WinstreakManager.Instance.SpendCoins(skin.price))
            {
                PlayerPrefs.SetInt(KEY_UNLOCKED_PREFIX + skin.id, 1);
                Equip(skin.id);
                return true;
            }
            return false;
        }

        public void Equip(string skinId)
        {
            EquippedSkinId = skinId;
            PlayerPrefs.SetString(KEY_EQUIPPED, skinId);
            PlayerPrefs.Save();
            ApplyEquippedSkin();
            OnSkinsChanged?.Invoke();
        }

        public void ApplyEquippedSkin()
        {
            var player = FindFirstObjectByType<ChameleonController>();
            if (player == null) return;

            Transform body = player.transform.Find("Visual/Body");
            MeshRenderer rend = body != null ? body.GetComponent<MeshRenderer>() : player.GetComponentInChildren<MeshRenderer>();
            if (rend == null) return;

            foreach (var s in Skins)
            {
                if (s.id == EquippedSkinId)
                {
                    Material mat = new Material(rend.sharedMaterial);
                    mat.color = s.baseColor;
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor("_EmissionColor", s.emissionColor);
                    rend.material = mat;
                    break;
                }
            }
        }
    }
}
