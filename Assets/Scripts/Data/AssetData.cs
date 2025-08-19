using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TcgEngine
{
    //Default fx and audio, some can be overrided on each individual card

    [CreateAssetMenu(fileName = "AssetData", menuName = "TcgEngine/AssetData", order = 0)]
    public class AssetData : ScriptableObject
    {
        [Header("FX")]
        public GameObject card_spawn_fx;
        public GameObject card_destroy_fx;
        public GameObject card_attack_fx;
        public GameObject card_damage_fx;
        public GameObject card_exhausted_fx;
        public GameObject player_damage_fx;
        public GameObject damage_fx;
        public GameObject play_card_fx;
        public GameObject play_card_other_fx;
        public GameObject play_secret_fx;
        public GameObject play_secret_other_fx;
        public GameObject dice_roll_fx;
        public GameObject hover_text_box;
        public GameObject new_turn_fx;
        public GameObject win_fx;
        public GameObject lose_fx;
        public GameObject tied_fx;

        [Header("Audio")]
        public AudioClip card_spawn_audio;
        public AudioClip card_destroy_audio;
        public AudioClip card_attack_audio;
        public AudioClip card_move_audio;
        public AudioClip card_damage_audio;
        public AudioClip player_damage_audio;
        public AudioClip hand_card_click_audio;
        public AudioClip new_turn_audio;
        public AudioClip win_audio;
        public AudioClip defeat_audio;
        public AudioClip win_music;
        public AudioClip defeat_music;

        [Header("UI")]
        public Sprite default_equip_icon;

		public static AssetData Get()
        {
            return DataLoader.Get().assets;
        }
		private static AssetData instance;

		public static AssetData Instance
		{
			get
			{
				if (instance == null)
				{
					instance = new AssetData();
				}
				return instance;
			}
		}
		

		// Add this new field to the AssetData script
		[Header("Equipment Icons")]
		public EquipmentIconData[] equipmentIcons;

		// Add a dictionary for quick lookups
		private Dictionary<EquipmentType, Sprite> equipmentIconLookup;

		// Initialize the lookup dictionary
		private void OnEnable()
		{
			InitializeEquipmentIcons();
		}

		private void InitializeEquipmentIcons()
		{
			equipmentIconLookup = new Dictionary<EquipmentType, Sprite>();
			foreach (var iconData in equipmentIcons)
			{
				equipmentIconLookup[iconData.equipType] = iconData.defaultIcon;
			}
		}

		// Add this new method to get default icons
		public Sprite GetDefaultIcon(EquipmentType equipType)
		{
			if (equipmentIconLookup == null)
			{
				InitializeEquipmentIcons();
			}

			if (equipmentIconLookup.TryGetValue(equipType, out Sprite icon))
			{
				return icon;
			}
			else
			{
				Debug.LogWarning($"No default icon found for equipment type: {equipType}");
				return null;
			}
		}
		[System.Serializable]
		public class EquipmentIconData
		{
			public EquipmentType equipType;
			public Sprite defaultIcon;
		}
	}
}
