using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

namespace TcgEngine
{

    /// <summary>
    /// Defines all card data
    /// </summary>

    [CreateAssetMenu(fileName = "card", menuName = "TcgEngine/SpeciesClassData", order = 5)]
    public class SpeciesClassData : ScriptableObject
    {
        public string id;
        [Header("Display")]
        public string title;

        //[Header("Keywords")]
        //public KeywordData[] keywords;

        [Header("Description")]
        [TextArea(1, 5)]
        public string desc;

        public static List<SpeciesClassData> speciesclass_list = new List<SpeciesClassData>();                              //Faster access in loops

		public static SpeciesClassData Get(string id)
		{
            foreach (SpeciesClassData speciesclass in GetAll())
			{
                if (speciesclass.id == id)
					return speciesclass;
			}
			return null;
		}

		public static List<SpeciesClassData> GetAll()
		{
			return speciesclass_list;
		}

		public string GetTitle()
        {
            return title;
        }

        public string GetDesc()
        {
            return desc;
        }
    }
}