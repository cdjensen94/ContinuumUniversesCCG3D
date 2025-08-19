using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TcgEngine.Gameplay;

namespace TcgEngine
{
    /// <summary>
    /// Effects that heals a card or player (hp)
    /// It cannot restore more than the original hp, use AddStats to go beyond original
    /// </summary>

    [CreateAssetMenu(fileName = "effect", menuName = "TcgEngine/Effect/Heal", order = 10)]
    public class EffectHeal : EffectData
    {
		public bool ignoreDeathCheck;

		public override void DoEffect(GameLogic logic, AbilityData ability, Card caster, Player target)
        {
			Game game = logic.GetGameData();
			Player player = game.GetPlayer(caster.player_id);
			if (player.hasSomethingDied || ignoreDeathCheck)
			{
				logic.HealPlayer(target, ability.value);
			}
		}

        public override void DoEffect(GameLogic logic, AbilityData ability, Card caster, Card target)
        {
			Game game = logic.GetGameData();
			Player player = game.GetPlayer(caster.player_id);
			if (player.hasSomethingDied || ignoreDeathCheck)
			{
				logic.HealCard(target, ability.value);
			}
		}

    }
}