using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

namespace TcgEngine
{

    /// <summary>
    /// Defines all card data
    /// </summary>

    [CreateAssetMenu(fileName = "card", menuName = "TcgEngine/GenderData", order = 5)]
	public class GenderData : ScriptableObject
	{
		public string id;
		public string title;
		public Sprite icon;
		public Color color;

		public static List<GenderData> Gender_list = new List<GenderData>();

		public static void Load(string folder = "")
		{
			if (Gender_list.Count == 0)
				Gender_list.AddRange(Resources.LoadAll<GenderData>(folder));
		}

		public static GenderData Get(string id)
		{
			foreach (GenderData Gender in GetAll())
			{
				if (Gender.id == id)
					return Gender;
			}
			return null;
		}

		public static List<GenderData> GetAll()
		{
			return Gender_list;
		}
	}
}