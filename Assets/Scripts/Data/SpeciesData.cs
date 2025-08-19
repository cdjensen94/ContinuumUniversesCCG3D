using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;

namespace TcgEngine
{

    /// <summary>
    /// Defines all card data
    /// </summary>

    [CreateAssetMenu(fileName = "card", menuName = "TcgEngine/SpeciesData", order = 5)]
    public class SpeciesData : ScriptableObject
    {
        public string id;

        [Header("Display")]
        public string title;
        public Sprite icon;

        [Header("Stats")]
		public SpeciesClassData speciesclass;
		public UniverseData universe;
		[Header("Traits")]
        public TraitData[] traits;
        public TraitStat[] stats;

		public int hp;
		public int attack;
		public int speed;
		public int range;
		public int armor;
		public int power;
		public int move;
		//[Header("Keywords")]
		//public KeywordData[] keywords;

		[Header("Abilities")]
        public AbilityData[] species_abilities;


        [Header("Description")]
        [TextArea(1, 5)]
        public string desc;

        public static List<SpeciesData> species_list = new List<SpeciesData>();                            //Faster access in loops

		public List<AbilityData> GetAbilities()
		{
			List<AbilityData> abilities = new List<AbilityData>();
			if (species_abilities != null)
			{
				abilities.AddRange(species_abilities);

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

		public SpeciesClassData SpeciesClass { get; set; }
		public static List<SpeciesData> GetAll()
		{
			return species_list;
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
			foreach (AbilityData ability in species_abilities)
			{
				if (ability && ability.id == tability.id)
					return true;
			}
			return false;
		}

		public bool HasAbility(AbilityTrigger trigger)
		{
			foreach (AbilityData ability in species_abilities)
			{
				if (ability && ability.trigger == trigger)
					return true;
			}
			return false;
		}

		public bool HasAbility(AbilityTrigger trigger, AbilityTarget target)
		{
			foreach (AbilityData ability in species_abilities)
			{
				if (ability && ability.trigger == trigger && ability.target == target)
					return true;
			}
			return false;
		}

		public AbilityData GetAbility(AbilityTrigger trigger)
		{
			foreach (AbilityData ability in species_abilities)
			{
				if (ability && ability.trigger == trigger)
					return ability;
			}
			return null;
		}
		public string GetSpeciesClass()
		{
			return speciesclass.GetTitle();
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