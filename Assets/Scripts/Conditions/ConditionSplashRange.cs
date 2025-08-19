using System.Collections.Generic;
using UnityEngine;

namespace TcgEngine
{
	[CreateAssetMenu(fileName = "condition", menuName = "TcgEngine/Condition/SplashRange", order = 11)]
	public class ConditionSplashRange : ConditionData
	{
		public int range; // The range to check (e.g., 2 spaces)

		// Constructor to set the range
		public ConditionSplashRange(int range)
		{
			this.range = range;
		}

		// Check if the target card is within the specified range of the given card
		public override bool IsTargetConditionMet(Game data, AbilityData ability, Card caster, Card target)
		{
			// Ensure the target is not null
			if (target == null) return false;

			// Get all valid slots of the player's board
			List<Slot> validSlots = Slot.GetAll(caster.player_id);

			// Loop through the slots and check if any card is within range of the target card
			foreach (Slot slot in validSlots)
			{
				Card cardInSlot = data.GetSlotCard(slot);
				if (cardInSlot != null && cardInSlot != target)
				{
					// Calculate if the card is within range of the target
					if (slot.IsInDistance(target.slot, range))
					{
						return true; // If a card is within the range, the condition is met
					}
				}
			}

			// No cards were found within range
			return false;
		}

		// Optionally, you can implement a method for checking the condition when targeting a player
		public override bool IsTargetConditionMet(Game data, AbilityData ability, Card caster, Player targetPlayer)
		{
			// For this specific condition, we are interested in cards, not players
			return false;
		}
	}
}
