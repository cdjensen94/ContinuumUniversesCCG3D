using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TcgEngine
{
    [CreateAssetMenu(fileName = "ManaData", menuName = "TcgEngine/ManaData", order = 6)]
    public class ManaData : ScriptableObject
    {
		public string id; // e.g., "blue", "green", "dynamic"
		public Sprite icon; // The sprite for this mana type
        public Sprite empty;

		public static List<ManaData> mana_list = new List<ManaData>();

		public static void Load(string folder = "")
		{
			if (mana_list.Count == 0)
				mana_list.AddRange(Resources.LoadAll<ManaData>(folder));
		}

		public static ManaData Get(string id)
		{
			foreach (ManaData mana in mana_list)
			{
				if (mana.id == id)
					return mana;
			}
			return null; // Return null if no matching ID is found
		}

	}

	[System.Serializable]
    public class Mana
    {
        public string mana_id;
        public string uid;
        public bool in_deck;
        public int quantity;

        public Mana(string mana_id, string uid, bool in_deck, int quantity = 1)
        {
            this.mana_id = mana_id;
            this.uid = uid;
            this.in_deck = in_deck;
            this.quantity = quantity;
        }

        public static Mana Create(ManaData imana, bool in_deck, int quantity = 1)
        {
            return Create(imana, GameTool.GenerateRandomID(11, 15), in_deck, quantity);
        }

        public static Mana Create(ManaData imana, string uid, bool in_deck, int quantity = 1)
        {
            Mana mana = new Mana(imana.id, uid, in_deck, quantity);
            return mana;
        }
    }
}