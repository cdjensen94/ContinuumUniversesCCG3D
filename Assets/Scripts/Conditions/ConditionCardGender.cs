using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TcgEngine
{
    /// <summary>
    /// Condition that checks the type, team and traits of a card
    /// </summary>

    [CreateAssetMenu(fileName = "condition", menuName = "TcgEngine/Condition/CardGender", order = 10)]
    public class ConditionCardGender : ConditionData
    {
        [Header("Card is of type")]
        public GenderData has_gender;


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
            bool is_gender = target.gender == has_gender || has_gender == null;;
			return (is_gender);
		}

        private bool IsTrait(Card card)
        {
            bool is_gender = card.CardData.gender == has_gender || has_gender == null;
			return (is_gender);
        }
    }
}