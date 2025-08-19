using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TcgEngine.Gameplay;

namespace TcgEngine
{
    /// <summary>
    /// Effect to discard cards from hand
    /// </summary>

    [CreateAssetMenu(fileName = "effect", menuName = "TcgEngine/Effect/Limbo", order = 10)]
    public class EffectLimbo : EffectData
    {

        public override void DoEffect(GameLogic logic, AbilityData ability, Card caster, Card target)
        {
			// Check if the target is on the board
			if (logic.GameData.IsOnBoard(target))
			{
				logic.LimboCard(target); // Kill the card if it's on the board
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