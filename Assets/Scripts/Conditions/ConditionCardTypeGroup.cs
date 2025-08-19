using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TcgEngine
{
    /// <summary>
    /// Condition that checks the type, team and traits of a card
    /// </summary>

    [CreateAssetMenu(fileName = "condition", menuName = "TcgEngine/Condition/CardTypeGroup", order = 10)]
    public class ConditionCardTypeGroup : ConditionData
    {
        [Header("Card is of type")]
        public CardType has_type1;
        public CardType has_type2;
		public CardType has_type3;
		public CardType has_type4;
		public CardType has_type5;

		public ConditionOperatorBool oper;

        public override bool IsTargetConditionMet(Game data, AbilityData ability, Card caster, Card target)
        {
            return CompareBool(IsTrait(target), oper);
        }

        public override bool IsTargetConditionMet(Game data, AbilityData ability, Card caster, CardData target)
        {
            bool is_type1 = target.type == has_type1 || has_type1 == CardType.None;
            bool is_type2 = target.type == has_type2 || has_type2 == CardType.None;
			bool is_type3 = target.type == has_type3 || has_type3 == CardType.None;
			bool is_type4 = target.type == has_type4 || has_type4 == CardType.None;
			bool is_type5 = target.type == has_type5 || has_type5 == CardType.None;
			return (is_type1 && is_type2 && is_type3 && is_type4 && is_type5);
        }

        private bool IsTrait(Card card)
        {
            bool is_type1 = card.CardData.type == has_type1 || has_type1 == CardType.None;
			bool is_type2 = card.CardData.type == has_type2 || has_type2 == CardType.None;
			bool is_type3 = card.CardData.type == has_type3 || has_type3 == CardType.None;
			bool is_type4 = card.CardData.type == has_type4 || has_type4 == CardType.None;
			bool is_type5 = card.CardData.type == has_type5 || has_type5 == CardType.None;
			return (is_type1 && is_type2 && is_type3 && is_type4 && is_type5);
		}
    }
}