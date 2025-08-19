using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TcgEngine
{
    /// <summary>
    /// Condition that checks the type, team and traits of a card
    /// </summary>

    [CreateAssetMenu(fileName = "condition", menuName = "TcgEngine/Condition/CardType", order = 10)]
    public class ConditionCardType : ConditionData
    {
        [Header("Card is of type")]
        public CardType has_type;
        public TeamData has_team;
        public TraitData has_trait;
        public SetData has_set;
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
            bool is_type = target.type == has_type || has_type == CardType.None;
            bool is_team = target.team == has_team || has_team == null;
            bool is_trait = target.HasTrait(has_trait) || has_trait == null;
			bool is_set = target.set == has_set || has_set == null;
			bool is_universe = target.universe == has_universe || has_universe == null;
			return (is_type && is_team && is_trait && is_set && is_universe);
        }

        private bool IsTrait(Card card)
        {
            bool is_type = card.CardData.type == has_type || has_type == CardType.None;
            bool is_team = card.CardData.team == has_team || has_team == null;
            bool is_trait = card.HasTrait(has_trait) || has_trait == null;
			bool is_set = card.CardData.set == has_set || has_set == null;
			bool is_universe = card.CardData.universe == has_universe || has_universe == null;
			return (is_type && is_team && is_trait && is_set && is_universe);
        }
    }
}