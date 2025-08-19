using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TcgEngine;
using TcgEngine.Gameplay;

namespace TcgEngine
{
    /// <summary>
    /// Effect to discard cards from hand
    /// </summary>

    [CreateAssetMenu(fileName = "effect", menuName = "TcgEngine/Effect/LifeSteal", order = 10)]
    public class EffectLifeSteal : EffectData
    {
		public override void DoEffect(GameLogic logic, AbilityData ability, Card caster, Player target)
		{
			Player cplayer = logic.GameData.GetPlayer(caster.player_id);
			target.hp -= ability.value;
			cplayer.hp += ability.value;
		}
	}
}