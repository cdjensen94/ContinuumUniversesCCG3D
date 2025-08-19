using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TcgEngine
{
    /// <summary>
    /// Condition that checks the type, team and traits of a card
    /// </summary>

    [CreateAssetMenu(fileName = "condition", menuName = "TcgEngine/Condition/CardSubSpecies", order = 10)]
    public class ConditionCardSubSpecies : ConditionData
    {
        [Header("Card is of type")]
		public SubSpeciesData has_subspecies;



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
			bool is_subspecies = target.GetSubSpecies() == has_subspecies || has_subspecies == null;
			return (is_subspecies);
		}
		private bool IsTrait(Card card)
		{
			if (card == null || card.CardData == null)
				return false;

			bool is_subspecies = card.CardData.GetSubSpecies() == has_subspecies || has_subspecies == null;
			return (is_subspecies);
		}

	}
}