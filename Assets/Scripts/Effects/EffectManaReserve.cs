using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TcgEngine.Gameplay;

namespace TcgEngine
{
    /// <summary>
    /// Effect to gain/lose mana (player)
    /// </summary>

    [CreateAssetMenu(fileName = "effect", menuName = "TcgEngine/Effect/ManaReserve", order = 10)]
    public class EffectManaReserve : EffectData
    {

        public override void DoEffect(GameLogic logic, AbilityData ability, Card caster, Player target)
        {
               target.mana_max += ability.value;
        }
		public override void DoOngoingEffect(GameLogic logic, AbilityData ability, Card caster, Player target)
		{
			target.mana_max += ability.value;
		}

	}
}