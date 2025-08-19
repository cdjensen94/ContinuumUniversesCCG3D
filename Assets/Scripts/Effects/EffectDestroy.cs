using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TcgEngine.Gameplay;

namespace TcgEngine
{
	[CreateAssetMenu(fileName = "effect", menuName = "TcgEngine/Effect/Destroy", order = 10)]
	public class EffectDestroy : EffectData
	{
		public override void DoEffect(GameLogic logic, AbilityData ability, Card caster, Card target)
		{
			// Check if the target is on the board
			if (logic.GameData.IsOnBoard(target))
			{
				logic.KillCard(caster, target); // Kill the card if it's on the board
			}
			else
			{
				// Iterate over equipped cards and safely discard them
				foreach (var equipEntry in target.equipped_uids)
				{
					Card equippedCard = logic.GameData.GetCard(equipEntry.Value);
					if (equippedCard != null)
					{
						logic.DiscardCard(equippedCard);
					}
				}

				// Clear the equipped cards from the target after discarding
				target.equipped_uids.Clear();
			}
		}
	}
}
