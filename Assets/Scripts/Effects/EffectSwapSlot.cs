using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TcgEngine.Gameplay;

namespace TcgEngine
{
	/// <summary>
	/// Swaps the location of a card being played with a target card on the board you control.
	/// The target card on the board is returned to your hand.
	/// </summary>

	[CreateAssetMenu(fileName = "effect", menuName = "TcgEngine/Effect/SwapSlot", order = 10)]
	public class EffectSwapSlot : EffectData
	{


		public override void DoEffect(GameLogic logic, AbilityData ability, Card caster, Card target)
		{
			Game data = logic.GetGameData();
			Player player = data.GetPlayer(target.player_id);

			if (target != null && caster != null)
			{
				player.RemoveCardFromAllGroups(target);
				player.cards_hand.Add(target);
				target.Clear();

				logic.PlayCard(caster, target.slot);
			}
		}
	}
}