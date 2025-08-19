using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TcgEngine
{
	/// <summary>
	/// Condition that checks if the card is equipped with an equipment card, optionally filtering by specific types.
	/// </summary>
	[CreateAssetMenu(fileName = "condition", menuName = "TcgEngine/Condition/CardEquipped", order = 10)]
	public class ConditionEquipped : ConditionData
	{
		[Header("Target is equipped")]
		public ConditionOperatorBool oper;

		[Header("Optional Equipment Types (Leave empty for any type)")]
		public List<EquipmentType> requiredTypes;

		public override bool IsTargetConditionMet(Game data, AbilityData ability, Card caster, Card target)
		{
			// If no equipment, condition fails immediately
			if (target.equipped_uids.Count == 0)
				return CompareBool(false, oper);

			// If specific equipment types are required, check them
			if (requiredTypes != null && requiredTypes.Count > 0)
			{
				foreach (var equipUID in target.equipped_uids.Values)
				{
					Card equip = data.GetCard(equipUID);
					if (equip != null && requiredTypes.Contains(equip.CardData.equipType))
						return CompareBool(true, oper); // Found a matching equipment type
				}
				return CompareBool(false, oper); // No matching equipment found
			}

			// No specific type required, simply check if equipped
			return CompareBool(true, oper);
		}

		public override bool IsTargetConditionMet(Game data, AbilityData ability, Card caster, Player target)
		{
			return false;
		}

		public override bool IsTargetConditionMet(Game data, AbilityData ability, Card caster, Slot target)
		{
			return false;
		}
	}
}
