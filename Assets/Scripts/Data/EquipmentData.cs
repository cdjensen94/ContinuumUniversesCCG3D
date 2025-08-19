using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

namespace TcgEngine
{

    /// <summary>
    /// Defines all card data
    /// </summary>

    [CreateAssetMenu(fileName = "card", menuName = "TcgEngine/EquipmentData", order = 5)]
    public class EquipmentData : ScriptableObject
    {
        public string id;
		public EquipmentType type;

		[Header("Display")]
        public string title;
        public Sprite icon;

        //[Header("Keywords")]
		//public KeywordData[] keywords;

        [Header("Description")]
        [TextArea(1, 5)]
        public string desc;

        public static List<EquipmentData> equipment_list = new List<EquipmentData>();                            //Faster access in loops

		
    }

}