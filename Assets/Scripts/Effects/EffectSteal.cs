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
    [CreateAssetMenu(fileName = "effect", menuName = "TcgEngine/Effect/StealCard", order = 10)]
    public class EffectSteal : EffectData
    {
        public override void DoEffect(GameLogic logic, AbilityData ability, Card caster, Card target)
        {
            Player cplayer = logic.GameData.GetPlayer(caster.player_id);
			Player tplayer = logic.GameData.GetPlayer(target.player_id);
			tplayer.cards_hand.Remove(target);
			cplayer.cards_hand.Add(target);
            logic.ChangeOwner(target, cplayer);
		}
	}
}