using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TcgEngine
{
    /// <summary>
    /// Condition that checks the type, team and traits of a card
    /// </summary>

    [CreateAssetMenu(fileName = "condition", menuName = "TcgEngine/Condition/CardSpecies", order = 10)]
    public class ConditionCardSpecies : ConditionData
    {
        [Header("Card is of type")]
        public SpeciesData has_species;
		public SubSpeciesData has_subspecies;
		public SpeciesClassData has_speciesclass;
        public TraitData has_trait;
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
			bool is_species = target.GetSpecies() == has_species || has_species == null;
			return (is_species);
		}
		private bool IsTrait(Card card)
		{
			if (card == null || card.CardData == null)
				return false;

			bool is_species = card.CardData.GetSpecies() == has_species || has_species == null;
			return (is_species);
		}

	}
}