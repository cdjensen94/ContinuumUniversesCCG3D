using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TcgEngine
{
    /// <summary>
    /// Compares basic player stats such as attack/hp/mana
    /// </summary>

    [CreateAssetMenu(fileName = "condition", menuName = "TcgEngine/Condition/PlayerStat", order = 10)]
    public class ConditionPlayerStat : ConditionData
    {
        [Header("Card stat is")]
        public ConditionStatType type;
        public ConditionOperatorInt oper;
        public int value;
		public ManaData mana_data;

		public override bool IsTargetConditionMet(Game data, AbilityData ability, Card caster, Card target)
        {
            Player ptarget = data.GetPlayer(target.player_id);
            return IsTargetConditionMet(data, ability, caster, ptarget);
        }

        public override bool IsTargetConditionMet(Game data, AbilityData ability, Card caster, Player target)
        {
            if (type == ConditionStatType.HP)
            {
                return CompareInt(target.hp, oper, value);
            }

			if (type == ConditionStatType.Mana)
			{
				var mana_key = target.MainMana(mana_data);
				return CompareInt(target.manas[mana_key], oper, value);
			}

			return false;
        }
    }
}