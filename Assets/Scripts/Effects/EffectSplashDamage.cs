using System.Collections.Generic;
using UnityEngine;
using TcgEngine.Gameplay;
using JetBrains.Annotations;

namespace TcgEngine
{
	[CreateAssetMenu(fileName = "effect", menuName = "TcgEngine/Effect/SplashDamage", order = 10)]
	public class EffectDamageAdjacent : EffectData
	{
		Game game_data;

		public override void DoEffect(GameLogic logic, AbilityData ability, Card caster, Card target)
		{
			// Ensure the target is valid and not a player
			if (target == null || target.CardData.type == CardType.Hero || target.CardData.type == CardType.Unit)
			{
				int damage = caster.CardData.attack;
				// Get all adjacent slots (orthogonal + diagonal)
				List<Slot> adjacentSlots = GetAdjacentSlots(target.slot);

				// Deal damage to cards in adjacent slots
				foreach (Slot slot in adjacentSlots)
				{
					Card adjacentCard = game_data.GetSlotCard(slot);
					if (adjacentCard != null)
					{
						logic.DamageCard(adjacentCard, damage);
						Debug.Log($"{caster.CardData.title} dealt {damage} damage to {adjacentCard.CardData.title} (adjacent).");
					}
				}
			}
		}

		// Helper function to find adjacent slots (including diagonals)
		private List<Slot> GetAdjacentSlots(Slot slot)
		{
			List<Slot> adjacentSlots = new List<Slot>();

			// Orthogonal directions (up, down, left, right)
			adjacentSlots.Add(new Slot(slot.x + 1, slot.y, slot.p)); // Right
			adjacentSlots.Add(new Slot(slot.x - 1, slot.y, slot.p)); // Left
			adjacentSlots.Add(new Slot(slot.x, slot.y + 1, slot.p)); // Up
			adjacentSlots.Add(new Slot(slot.x, slot.y - 1, slot.p)); // Down

			// Diagonal directions
			adjacentSlots.Add(new Slot(slot.x + 1, slot.y + 1, slot.p)); // Up-Right
			adjacentSlots.Add(new Slot(slot.x - 1, slot.y + 1, slot.p)); // Up-Left
			adjacentSlots.Add(new Slot(slot.x + 1, slot.y - 1, slot.p)); // Down-Right
			adjacentSlots.Add(new Slot(slot.x - 1, slot.y - 1, slot.p)); // Down-Left
			// Only return valid slots
			adjacentSlots.RemoveAll(s => !s.IsValid());
			return adjacentSlots;
		}
	}
}
