using System.Collections.Generic;
using UnityEngine;

namespace TcgEngine
{
	/// <summary>
	/// Enum for different types of equipment in the game.
	/// Each equipment type is assigned an incrementing number for identification.
	/// </summary>
	public enum EquipmentType
	{
		None = 0,          // No equipment type
		Weapon = 10,       // Weapon slot
		Sidearm = 20,      // Sidearm slot (secondary weapon)
		Armor = 30,        // Armor slot (for body armor)
		Shield = 40,       // Shield slot
		Clothing = 50,     // Clothing slot (other clothing)
		Cloak = 55,
		Accessory = 60,    // Accessory slot (rings, amulets, etc.)
		Helmet = 70,       // Helmet slot
		Gauntlet = 80,     // Gauntlet slot
		Boots = 90         // Boots slot
	}
}
