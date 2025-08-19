using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TcgEngine
{
    [CreateAssetMenu(fileName = "SetData", menuName = "TcgEngine/SetData", order = 5)]
    public class SetData : ScriptableObject
    {
        public string id;

        [Header("Content")]
        public string title;
        public Sprite icon;
        public string desc;

        public PackData[] packs;

        public static List<SetData> set_list = new List<SetData>();

        public static void Load(string folder = "")
        {
            if (set_list.Count == 0)
                set_list.AddRange(Resources.LoadAll<SetData>(folder));
        }

        public string GetTitle()
        {
            return title;
        }

        public string GetDesc()
        {
            return desc;
        }

        public static List<SetData> GetAll()
        {
            return set_list;
        }

        public static SetData Get(string id)
        {
            foreach (SetData set in GetAll())
            {
                if (set.id == id)
                    return set;
            }
            return null;
        }
		public bool HasPack(PackData pack)
		{
			foreach (PackData apack in packs)
			{
				if (apack == pack)
					return true;
			}
			return false;
		}
	}
}
