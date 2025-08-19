using UnityEngine;
using TcgEngine.Gameplay;


namespace TcgEngine.FX
{
	[CreateAssetMenu(fileName = "effect_play_last_card_again", menuName = "TcgEngine/Effect/EffectPlayLastCardAgain", order = 11)]
	public class EffectPlayLastCardAgain : EffectData
	{

		public override void DoEffect(GameLogic logic, AbilityData ability, Card caster, Card target)
		{
			Game game = logic.GetGameData();
			Player player = game.GetPlayer(caster.player_id);
			Slot slot = player.GetRandomEmptySlot(logic.GetRandom());
			// Check if something has died and only then perform the effect
			if (player.hasSomethingDied)
			{
				if (slot != Slot.None)
				{

					logic.TriggerCardAbilityType(AbilityTrigger.OnPlay, caster);

				}
				//Reset creature death during abilities flag. 
				player.hasSomethingDied = false;
			}
		}

	}
}