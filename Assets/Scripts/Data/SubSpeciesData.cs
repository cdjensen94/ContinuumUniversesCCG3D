using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

namespace TcgEngine
{

    /// <summary>
    /// Defines all card data
    /// </summary>

    [CreateAssetMenu(fileName = "card", menuName = "TcgEngine/SubSpeciesData", order = 5)]
    public class SubSpeciesData : ScriptableObject
    {
        public string id;

        [Header("Display")]
        public string title;

		[Header("Traits")]
        public TraitData[] traits;
        public TraitStat[] stats;

        //[Header("Keywords")]
        //public KeywordData[] keywords;

        [Header("Abilities")]
        public AbilityData[] abilities;

        [Header("Description")]
        [TextArea(1, 5)]
        public string desc;

        public static List<SubSpeciesData> subspecies_list = new List<SubSpeciesData>();                              //Faster access in loops

		public List<AbilityData> GetAbilities()
		{
			List<AbilityData> abilities = new List<AbilityData>();
			if (abilities != null)
			{
				abilities.AddRange(abilities);

			}
			return abilities;
		}
		public List<TraitStat> GetStats()
		{
			List<TraitStat> stats = new List<TraitStat>();
			if (stats != null)
			{
				stats.AddRange(stats);
			}
			return stats;
		}
		public List<TraitData> GetTraits()
		{
			List<TraitData> traits = new List<TraitData>();
			if (traits != null)
			{
				traits.AddRange(traits);
			}
			return traits;
		}
		public static SubSpeciesData Get(string id)
		{
			foreach (SubSpeciesData subspecies in GetAll())
			{
				if (subspecies.id == id)
					return subspecies;
			}
			return null;
		}

		public bool HasTrait(string trait)
		{
			foreach (TraitData t in traits)
			{
				if (t.id == trait)
					return true;
			}
			return false;
		}

		public bool HasTrait(TraitData trait)
		{
			if (trait != null)
				return HasTrait(trait.id);
			return false;
		}
		public bool HasAbility(AbilityData tability)
		{
			foreach (AbilityData ability in abilities)
			{
				if (ability && ability.id == tability.id)
					return true;
			}
			return false;
		}

		public bool HasAbility(AbilityTrigger trigger)
		{
			foreach (AbilityData ability in abilities)
			{
				if (ability && ability.trigger == trigger)
					return true;
			}
			return false;
		}

		public bool HasAbility(AbilityTrigger trigger, AbilityTarget target)
		{
			foreach (AbilityData ability in abilities)
			{
				if (ability && ability.trigger == trigger && ability.target == target)
					return true;
			}
			return false;
		}

		public AbilityData GetAbility(AbilityTrigger trigger)
		{
			foreach (AbilityData ability in abilities)
			{
				if (ability && ability.trigger == trigger)
					return ability;
			}
			return null;
		}
		public static List<SubSpeciesData> GetAll()
		{
			return subspecies_list;
		}

		public string GetTitle()
        {
            return title;
        }

        public string GetDesc()
        {
            return desc;
        }
    }
}