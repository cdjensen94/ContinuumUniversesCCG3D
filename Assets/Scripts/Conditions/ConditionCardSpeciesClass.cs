using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TcgEngine
{
    /// <summary>
    /// Condition that checks the type, team and traits of a card
    /// </summary>

    [CreateAssetMenu(fileName = "condition", menuName = "TcgEngine/Condition/CardSpeciesClass", order = 10)]
    public class ConditionCardSpeciesClass : ConditionData
    {
        [Header("Card is of type")]
		public SpeciesClassData has_speciesclass;

		public ConditionOperatorBool oper;

        public override bool IsTargetConditionMet(Game data, AbilityData ability, Card caster, Card target)
        {
			if (target == null)
			{
				Debug.LogError("Target card is null");
				return false;
			}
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
			bool is_speciesclass = target.GetSpeciesClass() == has_speciesclass || has_speciesclass == null;
			return (is_speciesclass);
		}
		private bool IsTrait(Card card)
		{
			if (card == null)
			{
				//Debug.LogError("Card is null");
				return false;
			}

			if (card.CardData == null)
			{
				//Debug.LogError("CardData is null");
				return false;
			}

			var speciesClass = card.CardData.GetSpeciesClass();
			if (speciesClass == null)
			{
				//Debug.LogError("SpeciesClass is null");
				return false;
			}

			bool is_speciesclass = speciesClass == has_speciesclass || has_speciesclass == null;
			return is_speciesclass;
		}
	}
}