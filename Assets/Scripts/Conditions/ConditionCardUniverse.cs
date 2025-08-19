using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TcgEngine
{
    /// <summary>
    /// Condition that checks the type, team and traits of a card
    /// </summary>

    [CreateAssetMenu(fileName = "condition", menuName = "TcgEngine/Condition/CardUniverse", order = 10)]
    public class ConditionCardUniverse : ConditionData
    {
        [Header("Card is of type")]
        public UniverseData has_universe;

		public ConditionOperatorBool oper;

        public override bool IsTargetConditionMet(Game data, AbilityData ability, Card caster, Card target)
        {
            return CompareBool(IsTrait(target), oper);
        }

        public override bool IsTargetConditionMet(Game data, AbilityData ability, Card caster, Player target)
        {
            return false; //Not a card
        }

        public override bool IsTargetConditionMet(Game data, AbilityData ability, Card caster, Slot target)
        {
            return false; //Not a card
        }

        public override bool IsTargetConditionMet(Game data, AbilityData ability, Card caster, CardData target)
        {
			bool is_universe = target.universe == has_universe || has_universe == null;
			return (is_universe);
        }

        private bool IsTrait(Card card)
        {

			bool is_universe = card.CardData.universe == has_universe || has_universe == null;
			return (is_universe);
        }
    }
}