using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TcgEngine
{
	/// <summary>
	/// Defines all factions data
	/// </summary>

	[CreateAssetMenu(fileName = "CrownData", menuName = "TcgEngine/CrownData", order = 1)]
	public class CrownData : ScriptableObject
	{
		public string id;
		public string title;
		public Sprite crown;
		public Color color;

		public static List<CrownData> crown_list = new List<CrownData>();

		public static void Load(string folder = "")
		{
			if (crown_list.Count == 0)
				crown_list.AddRange(Resources.LoadAll<CrownData>(folder));
		}

		public static CrownData Get(string id)
		{
			foreach (CrownData crown in GetAll())
			{
				if (crown.id == id)
					return crown;
			}
			return null;
		}

		public static List<CrownData> GetAll()
		{
			return crown_list;
		}
	}
}