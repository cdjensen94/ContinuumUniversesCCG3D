using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections.LowLevel.Unsafe;
using Unity.VisualScripting;
using UnityEngine;

namespace TcgEngine
{
    public enum CardType
    {
        None = 0,
        Unit = 10,
        Hero = 11,
        Titan = 12,
        Action = 20,
        Instant = 21,
        Effect = 22,
        Vehicle = 24,
        Item = 30,
        Equipment = 31,
        Modification = 32,
        Overhaul = 33,
        Location = 40,
        Event = 50,
        Quest = 51,
        Cheat = 52,
        Secret = 80,
    }

    /// <summary>
    /// Defines all card data
    /// </summary>

    [CreateAssetMenu(fileName = "card", menuName = "TcgEngine/CardData", order = 5)]
    public class CardData : ScriptableObject
    {
        public string id;

        [Header("Display")]
        public string title;
        public Sprite art_full;
        public Sprite art_board;
        public Material customMaterial; // Assign this in the inspector for cards with custom looks
        public Sprite theme;
        public Sprite border;
        public Sprite icon;
        [Header("Parameters")]
        public bool standOnBoard = false;

        [Header("Stats")]
        public CardType type;
        public Card card;
        public TeamData team;
        public ColorData color;
		public RarityData rarity;
        public SetData set;
        public UniverseData universe;
        public GenderData gender;
		public int mana
		{
			get
			{
				return manas.Sum(mana => mana.quantity);
			}
		}

		public CardManaData[] manas;
		public int attack;
        public int hp;
        public int speed = 1;
        public int range = 1;
        public int move = 1;
        public int power = 0;
        public int armor = 0;

        [Header("Species")]
        public EntityClassData[] entityclass;
		public SubSpeciesData subspecies;
		public SpeciesData species;

        [Header("Equipment Type")]
		public EquipmentType equipType;

		[Header("Traits")]
        public TraitData[] traits;
        public TraitStat[] stats;

		//[Header("Keywords")]
		//public KeywordData[] keywords;

		[Header("Abilities")]
		public AbilityData[] abilities; // Card-specific abilities

		private Dictionary<string, Card> cardUIDMap = new Dictionary<string, Card>();

		public int limboDuration = 0; // Default to 0 (not eligible for limbo)

		/*
        public List<AbilityData> GetAllAbilities()
        {
			List<AbilityData> allabilities = new List<AbilityData>();
			if (abilities != null)
            {
                allabilities.AddRange(abilities);
            }

            if ( species != null && species.species_abilities != null)
            {
                allabilities.AddRange(species.species_abilities);
            }
            if (subspecies != null && subspecies.abilities != null)
			{
				allabilities.AddRange(subspecies.abilities);
			}
			return allabilities;
		}
        public List<TraitStat> GetAllStats()
        {
            List<TraitStat> stats = new List<TraitStat>();
			if (stats != null)
			{
				stats.AddRange(stats);
			}
			if (species != null && species.stats != null)
			{
				stats.AddRange(species.stats);
			}
			if (subspecies != null && subspecies.stats != null)
			{
				stats.AddRange(subspecies.stats);
			}
			return stats;
		}
        public List<TraitData> GetAllTraits()
		{
			List<TraitData> traits = new List<TraitData>();
			if (traits != null)
			{
				traits.AddRange(traits);
			}
			if (species != null && species.traits != null)
			{
				traits.AddRange(species.traits);
			}
			if (subspecies != null && subspecies.traits != null)
			{
				traits.AddRange(subspecies.traits);
			}
			return traits;
		}*/
		// Reference to SpeciesData

		// Method to get combined abilities from CardData and SpeciesData
		public AbilityData[] GetAllAbilitiesData()
		{
			List<AbilityData> allabilities = new List<AbilityData>();
			if (abilities != null)
			{
				allabilities.AddRange(abilities);
			}
			if (species != null && species.species_abilities != null)
			{
				allabilities.AddRange(species.species_abilities);
			}
			if (subspecies != null && subspecies.abilities != null)
			{
				allabilities.AddRange(subspecies.abilities);
			}
			return allabilities.ToArray();
		}
        public TraitStat[] GetAllStatsData()
		{
			List<TraitStat> stats = new List<TraitStat>();
			if (stats != null)
			{
				stats.AddRange(stats);
			}
			if (species != null && species.stats != null)
			{
				stats.AddRange(species.stats);
			}
			if (subspecies != null && subspecies.stats != null)
			{
				stats.AddRange(subspecies.stats);
			}
			return stats.ToArray();
		}
		public TraitData[] GetAllTraitsData()
		{
			List<TraitData> traits = new List<TraitData>();
			if (traits != null)
			{
				traits.AddRange(traits);
			}
			if (species != null && species.traits != null)
			{
				traits.AddRange(species.traits);
			}
			if (subspecies != null && subspecies.traits != null)
			{
				traits.AddRange(subspecies.traits);
			}
			return traits.ToArray();
		}
		

		public void RegisterCard(Card card)
		{
			cardUIDMap[card.uid] = card;
		}

		public Card GetCardByUID(string uid)
		{
			if (cardUIDMap.TryGetValue(uid, out Card card))
				return card;
			return null;
		}

		public void SetLine(string description)
		{
			// Logic to set the text in the UI
		}
		public SpeciesData GetSpecies()
		{
			return species;
		}
		public SubSpeciesData GetSubSpecies()
		{
			return subspecies;
		}
		public SpeciesData Species { get; set; }

		public SpeciesClassData GetSpeciesClass()
		{
			if (Species == null)
			{
				return null;
			}

			return Species.SpeciesClass;
		}
		public UniverseData GetUniverse()
		{
			return universe;
		}

		[Header("Card Text")]
        [TextArea(3, 5)]
        public string text;

        [Header("Flavor Text")]
        [TextArea(5, 10)]
        public string flavor;

        [Header("Description")]
        [TextArea(10, 15)]
        public string desc;

        [Header("FX")]
        public GameObject spawn_fx;
        public GameObject death_fx;
        public GameObject attack_fx;
        public GameObject damage_fx;
        public GameObject idle_fx;
        public AudioClip spawn_audio;
        public AudioClip death_audio;
        public AudioClip attack_audio;
        public AudioClip damage_audio;

        [Header("Availability")]
        public bool deckbuilding = false;
        public int cost = 100;
        public PackData[] packs;

        
        public static List<CardData> card_list = new List<CardData>();                              //Faster access in loops
        public static Dictionary<string, CardData> card_dict = new Dictionary<string, CardData>();    //Faster access in Get(id)

        public static void Load(string folder = "")
        {
            if (card_list.Count == 0)
            {
                card_list.AddRange(Resources.LoadAll<CardData>(folder));

                foreach (CardData card in card_list)
                    card_dict.Add(card.id, card);
            }
        }

        public Sprite GetBoardArt(VariantData variant)
        {
            return art_board;
        }

        public Sprite GetFullArt(VariantData variant)
        {
            return art_full;
        }

        public Sprite GetThemeArt(VariantData variant)
        {
            return theme;
        }
        public Sprite GetBorderArt(VariantData variant)
        {
            return border;
        }

        public string GetTitle()
        {
            return title;
        }

        public string GetText()
        {
            return text;
        }

        public string GetDesc()
        {
            return desc;
        }

        public string GetTypeId()
        {
            if (type == CardType.Unit)
                return "unit";
            if (type == CardType.Hero)
                return "hero";
            if (type == CardType.Titan)
                return "titan";
            if (type == CardType.Item)
                return "item";
            if (type == CardType.Vehicle)
                return "vehicle";
            if (type == CardType.Action)
                return "action";
            if (type == CardType.Location)
                return "location";
            if (type == CardType.Event)
                return "event";
            if (type == CardType.Quest)
                return "quest";
            if (type == CardType.Cheat)
                return "cheat";
            if (type == CardType.Instant)
                return "instant";
            if (type == CardType.Modification)
                return "modification";
            if (type == CardType.Overhaul)
                return "overhaul";
            if (type == CardType.Secret)
                return "secret";
            if (type == CardType.Equipment)
                return "equipment";
            return "";
        }
        
        public string GetAbilitiesDesc()
        {
            string txt = "";
            foreach (AbilityData ability in abilities)
			{
                if (!string.IsNullOrWhiteSpace(ability.desc))
                    txt += "<b>" + ability.GetTitle() + ":</b> " + ability.GetDesc(this) + "\n";
            }
            return txt;
        }
		public static List<CardData> GetCardsBySet(SetData set)
		{
			if (set == null) return new List<CardData>();

			// Load all CardData objects and filter by set
			CardData[] allCards = Resources.LoadAll<CardData>("Cards");
			List<CardData> filteredCards = new List<CardData>();

			foreach (var card in allCards)
			{
				if (card.set == set) // Compare the assigned SetData
				{
					filteredCards.Add(card);
				}
			}

			return filteredCards;
		}

		public bool IsCharacter()
        {
            return type == CardType.Unit || type == CardType.Hero;
        }

        public bool IsUnit()
        {
            return type == CardType.Unit;
        }

        public bool IsHero()
        {
            return type == CardType.Hero;
        }

        public bool IsTitan()
        {
            return type == CardType.Titan;
        }
        public bool IsSpecialCard()
        { 
            return type == CardType.Cheat || type == CardType.Titan;
        }
        public bool IsStoryCard()
		{ 
            return type == CardType.Event || type == CardType.Quest;
        }
		public bool IsItem()
        {
            return type == CardType.Item;
        }

        public bool IsVehicle()
        {
            return type == CardType.Vehicle;
        }

        public bool IsAction()
        {
            return type == CardType.Action;
        }

        public bool IsLocation()
        {
            return type == CardType.Location;
        }

        public bool IsEternal()
		{
            return type == CardType.Location || type == CardType.Event || type == CardType.Quest || type == CardType.Titan;
		}
		public bool IsEvent()
        {
            return type == CardType.Event;
        }

        public bool IsQuest()
        {
            return type == CardType.Quest;
        }

        public bool IsCheat()
        {
            return type == CardType.Cheat;
        }

        public bool IsInstant()
        {
            return type == CardType.Instant;
        }

        public bool IsModification()
        {
            return type == CardType.Modification;
        }

        public bool IsOverhaul()
        {
            return type == CardType.Overhaul;
        }

        public bool IsSecret()
        {
            return type == CardType.Secret;
        }
		// Get the color of the card
		public ColorData GetColor()
		{
			return color;
		}
		public bool IsSpecialBoardCard()
        {
            return type == CardType.Quest || type == CardType.Event || type == CardType.Cheat || type == CardType.Titan || type == CardType.Location;
		}
        public bool IsBoardCard()
        {
            return type == CardType.Hero || type == CardType.Unit || type == CardType.Item || type == CardType.Vehicle || type == CardType.Quest || type == CardType.Event || type == CardType.Cheat || type == CardType.Titan || type == CardType.Location;
        }

        public bool IsEntityCard()
        {
            return type == CardType.Hero || type == CardType.Titan || type == CardType.Unit;
        }

        public bool IsRequireTarget()
        {
            return type == CardType.Equipment || IsRequireTargetSpell();
        }

        public bool IsRequireTargetSpell()
        {
            return type == CardType.Action && HasAbility(AbilityTrigger.OnPlay, AbilityTarget.PlayTarget);
        }

        public bool IsRequireTargetItem()
        {
            return type == CardType.Item && HasAbility(AbilityTrigger.OnPlay, AbilityTarget.PlayTarget);
        }
        public bool IsRequireTargetVehicle()
        {
            return type == CardType.Vehicle && HasAbility(AbilityTrigger.OnPlay, AbilityTarget.PlayTarget);
        }
        public bool IsRequireTargetAction()
        {
            return type == CardType.Action && HasAbility(AbilityTrigger.OnPlay, AbilityTarget.PlayTarget);
        }
        public bool IsRequireTargetInstant()
        {
            return type == CardType.Instant && HasAbility(AbilityTrigger.OnPlay, AbilityTarget.PlayTarget);
        }
        public bool IsRequireTargetModification()
        {
            return type == CardType.Modification && HasAbility(AbilityTrigger.OnPlay, AbilityTarget.PlayTarget);
        }
        public bool IsRequireTargetOverhaul()
        {
            return type == CardType.Overhaul && HasAbility(AbilityTrigger.OnPlay, AbilityTarget.PlayTarget);
        }
		public bool IsEquipment()
		{
			return equipType != EquipmentType.None; // Assuming 'None' is the default for non-equipment
		}


		public bool IsDynamicManaCost()
        {
            return mana > 10;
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
        public bool HasEntityClass(string entityclasses)
		{
			foreach (EntityClassData t in entityclass)
			{
				if (t.id == entityclasses)
					return true;
			}
			return false;
		}
		public virtual int GetMana()
		{
            return Mathf.Max(mana + card.mana_ongoing, 0);
		}
        public virtual int GetAttack()
		{
			return Mathf.Max(attack + species.attack + card.attack_ongoing, 0);
		}
		public virtual int GetHP()
		{
			return Mathf.Max(hp + species.hp + card.hp_ongoing, 0);
		}
        public virtual int GetSpeed()
		{
			return Mathf.Max(speed + species.speed + card.speed_ongoing, 0);
		}
		public virtual int GetRange()
		{
			return Mathf.Max(range + species.range + card.range_ongoing, 0);
		}
		public virtual int GetMove()
		{
			return Mathf.Max(move + species.move + card.move_ongoing, 0);
		}
		public virtual int GetPower()
		{
			return Mathf.Max(power + species.power + card.power_ongoing, 0);
		}
        public virtual int GetArmor()
        {
            return Mathf.Max(armor + species.armor + card.armor_ongoing, 0);
        }


        public bool HasTrait(TraitData trait)
        {
            if (trait != null)
                return HasTrait(trait.id);
            return false;
        }
        public bool HasEntityClass(EntityClassData entityclass)
		{
			if (entityclass != null)
                return HasEntityClass(entityclass.id);
			return false;
		}

		public bool HasStat(string trait)
        {
            if (stats == null)
                return false;

            foreach (TraitStat stat in stats)
            {
                if (stat.trait.id == trait)
                    return true;
            }
            return false;
        }

        public bool HasStat(TraitData trait)
        {
            if (trait != null)
                return HasStat(trait.id);
            return false;
        }

        public int GetStat(string trait_id)
        {
            if (stats == null)
                return 0;

            foreach (TraitStat stat in stats)
            {
                if (stat.trait.id == trait_id)
                    return stat.value;
            }
            return 0;
        }

        public int GetStat(TraitData trait)
        {
            if (trait != null)
                return GetStat(trait.id);
            return 0;
        }

        public bool HasAbility(AbilityData tability)
        {
            AbilityData[] allAbilities = GetAllAbilitiesData();
			foreach (AbilityData ability in allAbilities)
            {
                if (ability && ability.id == tability.id)
                    return true;
            }
            return false;
        }

        public bool HasAbility(AbilityTrigger trigger)
        {
			AbilityData[] allAbilities = GetAllAbilitiesData();
			foreach (AbilityData ability in allAbilities)
            {
                if (ability && ability.trigger == trigger)
                    return true;
            }
            return false;
        }

        public bool HasAbility(AbilityTrigger trigger, AbilityTarget target)
        {
			AbilityData[] allAbilities = GetAllAbilitiesData();
			foreach (AbilityData ability in allAbilities)
            {
                if (ability && ability.trigger == trigger && ability.target == target)
                    return true;
            }
            return false;
        }

        public AbilityData GetAbility(AbilityTrigger trigger)
        {
			AbilityData[] allAbilities = GetAllAbilitiesData();
			foreach (AbilityData ability in allAbilities)
			{
				if (ability && ability.trigger == trigger)
					return ability;
			}
			return null;
        }
		public bool HasPack(PackData pack)
        {
            foreach (PackData apack in packs)
            {
                if (apack == pack)
                    return true;
            }
            return false;
        }

        public static CardData Get(string id)
        {
            if (id == null)
                return null;
            bool success = card_dict.TryGetValue(id, out CardData card);
            if (success)
                return card;
            return null;
        }

        public static List<CardData> GetAllDeckbuilding()
        {
            List<CardData> multi_list = new List<CardData>();
            foreach (CardData acard in GetAll())
            {
                if (acard.deckbuilding)
                    multi_list.Add(acard);
            }
            return multi_list;
        }

        public static List<CardData> GetAll(PackData pack)
        {
            List<CardData> multi_list = new List<CardData>();
            foreach (CardData acard in GetAll())
            {
                if (acard.HasPack(pack))
                    multi_list.Add(acard);
            }
            return multi_list;
        }

        public static List<CardData> GetAll()
        {
            return card_list;
        }
    }
	[Serializable]
	public class CardManaData
	{
		public ManaData mana;
		public int quantity;
	}
}