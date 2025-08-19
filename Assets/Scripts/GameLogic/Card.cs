using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TcgEngine
{
	/// <summary>
	/// Represents the current state of a card during the game, including stats, traits, abilities, and equipment.
	/// </summary>
	[System.Serializable]
	public class Card
	{
		// Basic card information
		public string card_id;
		public string uid;
		public int player_id;
		public string variant_id;
		public string species_class_id;
		public string species_id;
		public string sub_species_id;
		public Slot slot;
		public bool exhausted;
		public int damage = 0;

		// Base stats
		public int mana = 0;
		public int attack = 0;
		public int hp = 0;
		public int speed = 0;
		public int range = 0;
		public int power = 0;
		public int move = 0;
		public int armor = 0;

		// Ongoing effects
		public int mana_ongoing = 0;
		public int attack_ongoing = 0;
		public int hp_ongoing = 0;
		public int speed_ongoing = 0;
		public int range_ongoing = 0;
		public int power_ongoing = 0;
		public int move_ongoing = 0;
		public int armor_ongoing = 0;
		public int cost_ongoing = 0;
		public int limboDuration = 3;
		// Updated equipment system: maintains equipped items by type
		public Dictionary<EquipmentType, string> equipped_uids = new Dictionary<EquipmentType, string>();

		// Traits, abilities, and statuses
		public List<CardTrait> traits = new List<CardTrait>();
		public List<CardTrait> ongoing_traits = new List<CardTrait>();
		public List<string> abilities = new List<string>();
		public List<string> abilities_ongoing = new List<string>();
		public List<CardStatus> status = new List<CardStatus>();
		public List<CardStatus> ongoing_status = new List<CardStatus>();

		// Non-serialized fields for runtime use
		[System.NonSerialized] private int hash = 0;
		[System.NonSerialized] private CardData data = null;
		[System.NonSerialized] private VariantData vdata = null;
		[System.NonSerialized] private List<AbilityData> abilities_data = null;

		public List<CardMana> manas = new List<CardMana>();
		public List<CardMana> manas_ongoing = new List<CardMana>();

		// Constructor
		public Card(string card_id, string uid, int player_id)
		{
			this.card_id = card_id;
			this.uid = uid;
			this.player_id = player_id;
		}


		// Refresh card status to reset any temporary states
		public virtual void Refresh()
		{
			exhausted = false;
		}

		// Clear ongoing effects and reset all temporary stat modifications
		public virtual void ClearOngoing()
		{
			ongoing_status.Clear();
			ongoing_traits.Clear();
			ClearOngoingAbility();
			attack_ongoing = 0;
			hp_ongoing = 0;
			mana_ongoing = 0;
			speed_ongoing = 0;
			range_ongoing = 0;
			power_ongoing = 0;
			move_ongoing = 0;
			armor_ongoing = 0;
			cost_ongoing = 0;
			manas_ongoing.Clear();
		}
		/*
		public void EquipItem(Card equipment)
		{
			EquipmentType type = equipment.CardData.equipType;

			if (equipped_uids.ContainsKey(type))
			{
				Debug.LogError($"EquipItem failed: Slot {type} is already occupied.");
				return;
			}

			equipped_uids[type] = equipment.uid;

			// Apply the equipment's stats
			hp_ongoing += equipment.CardData.hp;
			attack_ongoing += equipment.CardData.attack;
			speed_ongoing += equipment.CardData.speed;
			range_ongoing += equipment.CardData.range;
			power_ongoing += equipment.CardData.power;
			move_ongoing += equipment.CardData.move;
			armor_ongoing += equipment.CardData.armor;

			Debug.Log($"[DEBUG] {equipment.CardData.title} added stats to {CardData.title}: Attack +{equipment.CardData.attack}, HP +{equipment.CardData.hp}.");
		}

		public void UnequipItem(EquipmentType type)
		{
			if (!equipped_uids.ContainsKey(type))
			{
				Debug.LogWarning($"UnequipItem failed: Slot {type} is empty.");
				return;
			}

			string equipmentUID = equipped_uids[type];
			Card equipment = game_data.Get().GetGameData().GetCard(equipmentUID);

			// Remove the equipment's stats
			hp_ongoing -= equipment.CardData.hp;
			attack_ongoing -= equipment.CardData.attack;
			speed_ongoing -= equipment.CardData.speed;
			range_ongoing -= equipment.CardData .range;
			power_ongoing -= equipment.CardData.power;
			move_ongoing -= equipment.CardData.move;
			armor_ongoing -= equipment.CardData.armor;

			Debug.Log($"[DEBUG] {equipment.CardData.title} removed stats from {CardData.title}: Attack -{equipment.CardData.attack}, HP -{equipment.CardData.hp}.");

			equipped_uids.Remove(type);
		}
		public List<Card> GetAllEquippedItems()
		{
			return equipped_uids.Values
				.Select(uid => GameClient.Get().GetGameData().GetCard(uid))
				.Where(card => card != null)
				.ToList();
		}
		*/
		public void ResetStats()
		{
			// Reset base stats from CardData
			this.hp = this.CardData.hp;
			this.attack = this.CardData.attack;
			this.mana = this.CardData.mana;
			this.speed = this.CardData.speed;
			this.range = this.CardData.range;
			this.move = this.CardData.move;
			this.power = this.CardData.power;
			this.armor = this.CardData.armor;
			// Clear dynamic state
			this.damage = 0; // Remove any accumulated damage
			this.ClearOngoing(); // Optional: Reset abilities if needed

			Debug.Log($"{this.CardData.title} stats have been reset.");
		}
		// Reset the card to its initial state, clearing statuses, traits, and equipped items
		public virtual void Clear()
		{
			ClearOngoing();
			Refresh();
			damage = 0;
			status.Clear();
			traits.Clear();
			equipped_uids.Clear(); // Clear all equipped items
			SetCard(CardData, VariantData);
		}

		// Stat getter methods to ensure stats are non-negative after modifications
		public virtual int GetAttack() { return Mathf.Max(attack + attack_ongoing, 0); }
		public virtual int GetHP() { return Mathf.Max(hp + hp_ongoing - damage, 0); }
		public virtual int GetHP(int offset) { return Mathf.Max(hp + hp_ongoing - damage + offset, 0); }
		public virtual int GetHPMax() { return Mathf.Max(hp + hp_ongoing, 0); }
		public virtual int GetSpeed() { return Mathf.Max(speed + speed_ongoing, 0); }
		public virtual int GetRange() { return Mathf.Max(range + range_ongoing, 0); }
		public virtual int GetMove() { return Mathf.Max(move + move_ongoing, 0); }
		public virtual int GetPower() { return Mathf.Max(power + power_ongoing, 0); }
		public virtual int GetArmor() { return Mathf.Max(armor + armor_ongoing, 0); }
		public virtual int GetGenericMana()
		{
			int total = 0;

			foreach (var mana in manas)
			{
				if (mana.id == "")
					total += GetMana(mana.id);
			}

			return Mathf.Max(total, 0);
		}

		public virtual int GetMana()
		{
			int total = 0;

			foreach (var mana in manas)
			{
				total += GetMana(mana.id);
			}

			return Mathf.Max(total, 0);
		}

		public virtual int GetMana(string mana_id)
		{
			var mana = manas.FirstOrDefault(mana => mana.id == mana_id)?.quantity ?? 0;
			var mana_ongoing = manas_ongoing.FirstOrDefault(mana => mana.id == mana_id)?.quantity ?? 0;
			return Mathf.Max(mana + mana_ongoing, 0);
		}
		// Set initial card data, including updated handling for equipment and UID management
		public virtual void SetCard(CardData icard, VariantData cvariant)
		{
			if (icard == null) return; // Ensure icard is valid to prevent null references
			data = icard;
			card_id = icard.id;
			variant_id = cvariant.id;
			attack = icard.attack;
			hp = icard.hp;
			mana = icard.mana;
			speed = icard.speed;
			range = icard.range;
			move = icard.move;
			power = icard.power;
			armor = icard.armor;

			// Initialize traits and abilities for the card
			SetTraits(icard);
			SetAbilities(icard);
			SetManas(icard);
			// Re-initialize equipped_uids to align with the overhaul
			equipped_uids.Clear();
		}
		public bool IsImmortal()
		{
			// Example: Check if the card has the "Immortal" trait or status effect.
			Debug.Log($"Checking immortality for card: {this.uid}");
			return this.HasStatus(StatusType.Immortal);
		}
		public void SetManas(CardData icard)
		{
			manas.Clear();
			foreach (CardManaData mana in icard.manas)
			{
				var cmana = new CardMana(mana?.mana?.id ?? "", mana.quantity);
				manas.Add(cmana);
			}
		}

		public string MainMana(ManaData mana_data)
		{
			return mana_data != null ? mana_data.id : manas.FirstOrDefault()?.id;
		}

		public void AddMana(ManaData mana_data, int value, bool add = true)
		{
			var mana_key = MainMana(mana_data); // Get the main key
			if (mana_key == null) return;

			var mana_index = manas.FindIndex(mana => mana.id == mana_key);

			if (mana_index == -1)
			{
				// Create a new CardMana entry when not found
				string manaId = mana_data != null && mana_data.id != null ? mana_data.id : "";
				manas.Add(new CardMana(manaId, value));
			}
			else
			{
				// Update existing mana quantity
				if (add)
					manas[mana_index].quantity += value;
				else
					manas[mana_index].quantity = value;

				manas[mana_index].quantity = Mathf.Max(manas[mana_index].quantity, 0); // Ensure non-negative values
			}
		}


		public void AddOngoingMana(ManaData mana_data, int value, bool add = true)
		{
			var mana_key = MainMana(mana_data); // Get the main mana key
			if (mana_key == null) return;

			var mana_index = manas_ongoing.FindIndex(mana => mana.id == mana_key);

			if (mana_index == -1)
			{
				// Add a new CardMana if not found
				string manaId = mana_data != null && mana_data.id != null ? mana_data.id : "";
				manas_ongoing.Add(new CardMana(manaId, value));
			}
			else
			{
				// Update the existing quantity
				if (add)
					manas_ongoing[mana_index].quantity += value;
				else
					manas_ongoing[mana_index].quantity = value;

				// Ensure quantity is non-negative
				manas_ongoing[mana_index].quantity = Mathf.Max(manas_ongoing[mana_index].quantity, 0);
			}
		}

		/*
		public Dictionary<EquipmentType, Card> GetEquipmentSlots(Game gameData)
		{
			Dictionary<EquipmentType, Card> equipmentSlots = new Dictionary<EquipmentType, Card>();

			if (gameData != null)
			{
				foreach (var equipEntry in equipped_uids)
				{
					Card equippedCard = gameData.GetCard(equipEntry.Value); // Retrieve card by UID from the provided game data
					if (equippedCard != null)
					{
						equipmentSlots.Add(equipEntry.Key, equippedCard);
					}
				}
			}

			return equipmentSlots;
		}*/

		// Traits management
		public void SetTraits(CardData icard)
		{
			// Clear existing traits
			traits.Clear();

			// Add traits from the card data
			foreach (TraitData trait in icard.GetAllTraitsData())
			{
				SetTrait(trait.id, 0);
			}

			// Add additional stats as traits if present in the card data
			if (icard.stats != null)
			{
				foreach (TraitStat stat in icard.GetAllStatsData())
				{
					SetTrait(stat.trait.id, stat.value);
				}
			}
		}

		public void SetTrait(string id, int value)
		{
			// Check if the trait already exists
			CardTrait trait = GetTrait(id);
			if (trait != null)
			{
				// Update the value of the existing trait
				trait.value = value;
			}
			else
			{
				// Create and add a new trait if it does not exist
				traits.Add(new CardTrait(id, value));
			}
		}

		public CardTrait GetTrait(string id)
		{
			// Iterate through the traits to find and return the matching trait
			foreach (CardTrait trait in traits)
			{
				if (trait.id == id)
					return trait;
			}
			return null; // Return null if not found
		}

		//------ Custom Traits/Stats ---------


		// Adds a trait to the card or updates its value if it already exists
		public void AddTrait(string id, int value)
		{
			CardTrait trait = GetTrait(id);
			if (trait != null)
				trait.value += value; // Update existing trait
			else
				SetTrait(id, value); // Add new trait
		}

		// Adds an ongoing trait or updates its value if it already exists
		public void AddOngoingTrait(string id, int value)
		{
			CardTrait trait = GetOngoingTrait(id);
			if (trait != null)
			{
				trait.value += value; // Update existing ongoing trait
			}
			else
			{
				trait = new CardTrait(id, value); // Create new ongoing trait
				ongoing_traits.Add(trait);
			}
		}

		// Removes a trait from the card based on its ID
		public void RemoveTrait(string id)
		{
			for (int i = traits.Count - 1; i >= 0; i--)
			{
				if (traits[i].id == id)
					traits.RemoveAt(i);
			}
		}

		// Retrieves an ongoing trait based on its ID
		public CardTrait GetOngoingTrait(string id)
		{
			foreach (CardTrait trait in ongoing_traits)
			{
				if (trait.id == id)
					return trait;
			}
			return null; // Return null if not found
		}

		// Gets the total value of a trait, including ongoing traits
		public int GetTraitValue(TraitData trait)
		{
			if (trait != null)
				return GetTraitValue(trait.id);
			return 0; // Return 0 if the trait data is null
		}

		public virtual int GetTraitValue(string id)
		{
			int val = 0;
			CardTrait stat1 = GetTrait(id);
			CardTrait stat2 = GetOngoingTrait(id);
			if (stat1 != null)
				val += stat1.value; // Add value from regular traits
			if (stat2 != null)
				val += stat2.value; // Add value from ongoing traits
			return val;
		}

		// Checks if a trait exists on the card
		public bool HasTrait(TraitData trait)
		{
			if (trait != null)
				return HasTrait(trait.id);
			return false; // Return false if the trait data is null
		}

		public bool HasTrait(string id)
		{
			return GetTrait(id) != null || GetOngoingTrait(id) != null;
		}

		// Retrieves all traits, combining regular and ongoing traits
		public List<CardTrait> GetAllTraits()
		{
			List<CardTrait> all_traits = new List<CardTrait>();
			all_traits.AddRange(traits);
			all_traits.AddRange(ongoing_traits);
			return all_traits;
		}

		// Alternate method names for using traits as stats
		public void SetStat(string id, int value) => SetTrait(id, value);
		public void AddStat(string id, int value) => AddTrait(id, value);
		public void AddOngoingStat(string id, int value) => AddOngoingTrait(id, value);
		public void RemoveStat(string id) => RemoveTrait(id);
		public int GetStatValue(TraitData trait) => GetTraitValue(trait);
		public int GetStatValue(string id) => GetTraitValue(id);
		public bool HasStat(TraitData trait) => HasTrait(trait);
		public bool HasStat(string id) => HasTrait(id);
		public List<CardTrait> GetAllStats() => GetAllTraits();



		// ------ Status Effects --------- 

		// Adds a status effect to the card by StatusData, delegating to AddStatus(StatusType, int, int)
		public void AddStatus(StatusData status, int value, int duration)
		{
			if (status != null)
				AddStatus(status.effect, value, duration);
		}

		// Adds an ongoing status effect to the card by StatusData, delegating to AddOngoingStatus(StatusType, int)
		public void AddOngoingStatus(StatusData status, int value)
		{
			if (status != null)
			{
				AddOngoingStatus(status.effect, value);
			}
		}


		// Status management

		// Adds a status to the card or updates the value and duration of an existing one
		public void AddStatus(StatusType type, int value, int duration)
		{
			if (type != StatusType.None)
			{
				CardStatus status = GetStatus(type);
				if (status == null)
				{
					// Create a new status and add it to the status list
					status = new CardStatus(type, value, duration);
					this.status.Add(status);
				}
				else
				{
					// Update the value and duration of the existing status
					status.value += value;
					status.duration = Mathf.Max(status.duration, duration);
					status.permanent = status.permanent || duration == 0;
				}
			}
		}


		// Adds an ongoing status to the card or updates its value
		public void AddOngoingStatus(StatusType type, int value)
		{
			if (type != StatusType.None)
			{
				// Use the Get method to convert StatusType to StatusData
				StatusData statusData = StatusData.Get(type);
				if (statusData != null)
				{
					CardStatus status = GetOngoingStatus(type);
					if (status == null)
					{
						status = new CardStatus(type, value, 0);
						ongoing_status.Add(status);
					}
					else
					{
						status.value += value;
					}
				}
			}
		}

		// Removes a status from the card
		public void RemoveStatus(StatusType type)
		{
			for (int i = status.Count - 1; i >= 0; i--)
			{
				if (status[i].type == type)
					status.RemoveAt(i);
			}
		}


		// Retrieves all statuses on the card, including ongoing statuses
		public List<CardStatus> GetAllStatus()
		{
			List<CardStatus> all_statuses = new List<CardStatus>();
			all_statuses.AddRange(status);
			all_statuses.AddRange(ongoing_status);
			return all_statuses;
		}

		// Checks if the card has a specific status
		public bool HasStatus(StatusType type)
		{
			return GetStatus(type) != null || GetOngoingStatus(type) != null;
		}

		// Retrieves a status based on its type
		public CardStatus GetStatus(StatusType type)
		{
			foreach (CardStatus status in this.status)
			{
				if (status.type == type)
					return status;
			}
			return null; // Return null if not found
		}

		// Retrieves an ongoing status based on its type
		public CardStatus GetOngoingStatus(StatusType type)
		{
			foreach (CardStatus status in ongoing_status)
			{
				if (status.type == type)
					return status;
			}
			return null; // Return null if not found
		}


		// Retrieves the total value of a specific status, including ongoing statuses
		public int GetStatusValue(StatusType type)
		{
			int val = 0;
			CardStatus s1 = GetStatus(type);
			CardStatus s2 = GetOngoingStatus(type);
			if (s1 != null)
				val += s1.value;
			if (s2 != null)
				val += s2.value;
			return val;
		}

		// Reduces the duration of all non-permanent status effects by 1
		public virtual void ReduceStatusDurations()
		{
			for (int i = status.Count - 1; i >= 0; i--)
			{
				if (!status[i].permanent)
				{
					status[i].duration -= 1;
					if (status[i].duration <= 0)
					{
						// Remove the status if its duration has reached 0 or below
						status.RemoveAt(i);
					}
				}
			}
		}


		//----- Abilities ------------


		// Sets the abilities of the card using the provided CardData
		public void SetAbilities(CardData icard)
		{
			// Clear current abilities and ongoing abilities
			abilities.Clear();
			abilities_ongoing.Clear();
			if (abilities_data != null)
				abilities_data.Clear();

			// Add all abilities from the card data
			foreach (AbilityData ability in icard.GetAllAbilitiesData())
				AddAbility(ability);
		}

		//===========================



		// Adds an ability to the card
		public void AddAbility(AbilityData ability)
		{
			if (ability != null && !abilities.Contains(ability.id))
			{
				abilities.Add(ability.id);
				if (abilities_data != null)
					abilities_data.Add(ability);
			}
		}

		// Removes an ability from the card
		public void RemoveAbility(AbilityData ability)
		{
			if (ability != null && abilities.Contains(ability.id))
			{
				abilities.Remove(ability.id);
				if (abilities_data != null)
					abilities_data.Remove(ability);
			}
		}

		// Adds an ongoing ability to the card
		public void AddOngoingAbility(AbilityData ability)
		{
			if (ability != null && !abilities_ongoing.Contains(ability.id) && !abilities.Contains(ability.id))
			{
				abilities_ongoing.Add(ability.id);
				if (abilities_data != null)
					abilities_data.Add(ability);
			}
		}

		// Clears all ongoing abilities from the card
		public void ClearOngoingAbility()
		{
			if (abilities_data != null)
			{
				for (int i = abilities_data.Count - 1; i >= 0; i--)
				{
					AbilityData ability = abilities_data[i];
					if (abilities_ongoing.Contains(ability.id))
						abilities_data.RemoveAt(i);
				}
			}
			abilities_ongoing.Clear();
		}

		// Gets an ability that matches the provided trigger
		public AbilityData GetAbility(AbilityTrigger trigger)
		{
			foreach (AbilityData iability in GetAbilities())
			{
				if (iability.trigger == trigger)
					return iability;
			}
			return null;
		}

		// Checks if the card has a specific ability
		public bool HasAbility(AbilityData ability)
		{
			foreach (AbilityData iability in GetAbilities())
			{
				if (iability.id == ability.id)
					return true;
			}
			return false;
		}

		// Checks if the card has an ability with the specified trigger
		public bool HasAbility(AbilityTrigger trigger)
		{
			return GetAbility(trigger) != null;
		}

		// Checks if the card has an ability with a specific trigger and target
		public bool HasAbility(AbilityTrigger trigger, AbilityTarget target)
		{
			foreach (AbilityData iability in GetAbilities())
			{
				if (iability.trigger == trigger && iability.target == target)
					return true;
			}
			return false;
		}

		// Checks if the card has an active ability that matches the provided conditions
		public bool HasActiveAbility(Game data, AbilityTrigger trigger)
		{
			AbilityData iability = GetAbility(trigger);
			if (iability != null && CanDoAbilities() && iability.AreTriggerConditionsMet(data, this))
				return true;
			return false;
		}
		// Checks if the conditions for a specific ability are met
		public bool AreAbilityConditionsMet(AbilityTrigger ability_trigger, Game data, Card caster, Card triggerer)
		{
			foreach (AbilityData ability in GetAbilities())
			{
				if (ability != null && ability.trigger == ability_trigger && ability.AreTriggerConditionsMet(data, caster, triggerer))
					return true;
			}
			return false;
		}

		// Retrieves all abilities as AbilityData objects
		public List<AbilityData> GetAbilities()
		{
			// Load abilities data, important since this list may be null after being sent through networking (can't serialize it)
			if (abilities_data == null)
			{
				abilities_data = new List<AbilityData>(abilities.Count + abilities_ongoing.Count);
				for (int i = 0; i < abilities.Count; i++)
				{
					AbilityData ability = AbilityData.Get(abilities[i]);
					if (ability != null)
						abilities_data.Add(ability);
				}
				for (int i = 0; i < abilities_ongoing.Count; i++)
				{
					AbilityData ability = AbilityData.Get(abilities_ongoing[i]);
					if (ability != null)
						abilities_data.Add(ability);
				}
			}

			return abilities_data;
		}


		//---- Action Check ---------

		// Checks if the card can attack
		public virtual bool CanAttack(bool skip_cost = false)
		{
			// If the card is paralyzed, it cannot attack
			if (HasStatus(StatusType.Paralysed))
				return false;

			// If the card is exhausted and we are not skipping cost checks, it cannot attack
			if (!skip_cost && exhausted)
				return false;

			// If the card is not exhausted but has no attack value, it cannot attack
			if (!exhausted && GetAttack() <= 0)
				return false;

			return true;
		}

		// Checks if the card can move
		public virtual bool CanMove(bool skip_cost = false)
		{
			// If the card is paralyzed, it cannot move
			if (HasStatus(StatusType.Paralysed))
				return false;

			// If the card is exhausted and we are not skipping cost checks, it cannot move
			if (!skip_cost && exhausted)
				return false;

			// If the card is not exhausted but has no movement value, it cannot move
			if (!exhausted && GetMove() <= 0)
				return false;

			return true;
		}


		// Checks if the card can perform activated abilities
		public virtual bool CanDoActivatedAbilities()
		{
			if (HasStatus(StatusType.Paralysed))
				return false; // Paralysis prevents activation of abilities
			if (HasStatus(StatusType.Silenced))
				return false; // Silence prevents activation of abilities

			return true;
		}

		// Checks if the card can do any abilities, regardless of trigger type
		public virtual bool CanDoAbilities()
		{
			if (HasStatus(StatusType.Silenced))
				return false; // Silence prevents all abilities

			return true;
		}

		// Checks if the card can perform any action, including attack, move, or activated abilities
		public virtual bool CanDoAnyAction()
		{
			return CanAttack(true) || CanMove(true) || CanDoActivatedAbilities();
		}


		//----------------

		// Retrieves CardData, with caching for optimization purposes
		public CardData CardData
		{
			get
			{
				if (data == null || data.id != card_id)
					data = CardData.Get(card_id); // Cache the CardData for performance improvement
				return data;
			}
		}

		// Retrieves VariantData, with caching for optimization purposes
		public VariantData VariantData
		{
			get
			{
				if (vdata == null || vdata.id != variant_id)
					vdata = VariantData.Get(variant_id); // Cache the VariantData for performance improvement
				return vdata;
			}
		}

		// Alternate name for CardData property, provides flexibility in accessing card data
		public CardData Data => CardData;

		// Returns a unique hash code for the card instance, with caching to avoid recomputation
		public int Hash
		{
			get
			{
				if (hash == 0)
					hash = Mathf.Abs(uid.GetHashCode()); // Cache hash for optimization purposes
				return hash;
			}
		}

		public static Card Create(CardData icard, VariantData ivariant, Player player)
		{
			return Create(icard, ivariant, player, GameTool.GenerateRandomID(11, 15));
		}

		public static Card Create(CardData icard, VariantData ivariant, Player player, string uid)
		{
			Card card = new Card(icard.id, uid, player.player_id);
			card.SetCard(icard, ivariant);
			player.cards_all[card.uid] = card;
			return card;
		}

		// Cloning methods for creating deep copies of cards
		public Card Clone()
		{
			Card clone = new Card(card_id, uid, player_id);
			CopyTo(clone);
			return clone;
		}

		public void CopyTo(Card clone)
		{
			clone.card_id = card_id;
			clone.uid = uid;
			clone.player_id = player_id;
			clone.variant_id = variant_id;
			clone.species_class_id = species_class_id;
			clone.species_id = species_id;
			clone.sub_species_id = sub_species_id;
			clone.slot = slot;
			clone.exhausted = exhausted;
			clone.damage = damage;

			clone.mana = mana;
			clone.attack = attack;
			clone.hp = hp;
			clone.speed = speed;
			clone.range = range;
			clone.power = power;
			clone.move = move;
			clone.armor = armor;

			clone.mana_ongoing = mana_ongoing;
			clone.attack_ongoing = attack_ongoing;
			clone.hp_ongoing = hp_ongoing;
			clone.speed_ongoing = speed_ongoing;
			clone.range_ongoing = range_ongoing;
			clone.power_ongoing = power_ongoing;
			clone.move_ongoing = move_ongoing;
			clone.armor_ongoing = armor_ongoing;
			clone.cost_ongoing = cost_ongoing;

			clone.equipped_uids = new Dictionary<EquipmentType, string>(equipped_uids);

			clone.traits = new List<CardTrait>(traits);
			clone.ongoing_traits = new List<CardTrait>(ongoing_traits);
			clone.abilities = new List<string>(abilities);
			clone.abilities_ongoing = new List<string>(abilities_ongoing);
			clone.status = new List<CardStatus>(status);
			clone.ongoing_status = new List<CardStatus>(ongoing_status);

			clone.manas = new List<CardMana>(manas);
			clone.manas_ongoing = new List<CardMana>(manas_ongoing);


			clone.hash = hash;
		}



		// Clone a card that could be null
		public static void CloneNull(Card source, ref Card dest)
		{
			if (source == null)
			{
				dest = null;
				return;
			}

			if (dest == null)
			{
				dest = source.Clone(); // Use Clone method to create a new card
			}
			else
			{
				source.CopyTo(dest); // Use CopyTo method to copy properties to the destination card
			}
		}

		// Clone a dictionary of cards completely
		public static void CloneDict(Dictionary<string, Card> source, Dictionary<string, Card> dest)
		{
			foreach (KeyValuePair<string, Card> pair in source)
			{
				if (dest.TryGetValue(pair.Key, out Card existingCard))
				{
					// If the destination dictionary already has a card with this key, copy the source card's properties to it
					pair.Value.CopyTo(existingCard);
				}
				else
				{
					// If the destination does not have this card, add a new cloned card
					dest[pair.Key] = pair.Value.Clone();
				}
			}

			// Remove any extra entries in the destination dictionary that are not present in the source dictionary
			List<string> keysToRemove = new List<string>();

			foreach (var key in dest.Keys)
			{
				if (!source.ContainsKey(key))
				{
					keysToRemove.Add(key);
				}
			}

			foreach (var key in keysToRemove)
			{
				dest.Remove(key);
			}
		}



		// Clone list by keeping references from ref_dict
		public static void CloneListRef(Dictionary<string, Card> ref_dict, List<Card> source, List<Card> dest)
		{
			for (int i = 0; i < source.Count; i++)
			{
				Card scard = source[i];
				bool valid = ref_dict.TryGetValue(scard.uid, out Card rcard);
				if (valid)
				{
					if (i < dest.Count)
						dest[i] = rcard;
					else
						dest.Add(rcard);
				}
			}

			if (dest.Count > source.Count)
				dest.RemoveRange(source.Count, dest.Count - source.Count);
		}
	}

	[System.Serializable]
	public class CardStatus
	{
		public StatusType type;
		public int value;
		public int duration = 1;
		public bool permanent = true;

		public string mana_id;

		[System.NonSerialized]
		private StatusData data = null;

		public CardStatus() { }

		public CardStatus(StatusType type, int value, int duration, string mana_id = "") 
		{
			this.type = type;
			this.value = value;
			this.duration = duration;
			this.permanent = (duration == 0);
			this.mana_id = mana_id;
		}

		// Property for accessing StatusData, optimized for readability and performance.
		public StatusData StatusData
		{
			get
			{
				if (data == null || data.effect != type)
					data = StatusData.Get(type);
				return data;
			}
		}

		// Alias for StatusData property.
		public StatusData Data => StatusData;

		// Creates a new instance of CardStatus by cloning the provided status.
		public static CardStatus Clone(CardStatus source)
		{
			return new CardStatus
			{
				type = source.type,
				value = source.value,
				duration = source.duration,
				permanent = source.permanent
			};
		}

		// Copies properties from the source to the destination CardStatus.
		public static void Copy(CardStatus source, CardStatus dest)
		{
			if (source == null || dest == null)
				return;

			dest.type = source.type;
			dest.value = source.value;
			dest.duration = source.duration;
			dest.permanent = source.permanent;
			dest.mana_id = source.mana_id;
		}

		// Clones a list of CardStatus objects, ensuring no references are shared.
		public static void CloneList(List<CardStatus> source, List<CardStatus> dest)
		{
			// Ensure that 'dest' has the same count as 'source', adjusting as necessary.
			for (int i = 0; i < source.Count; i++)
			{
				if (i < dest.Count)
				{
					Copy(source[i], dest[i]);
				}
				else
				{
					dest.Add(Clone(source[i]));
				}
			}

			if (dest.Count > source.Count)
			{
				dest.RemoveRange(source.Count, dest.Count - source.Count);
			}
		}
	}

	//======

	[System.Serializable]
	public class CardTrait
	{
		public string id;
		public int value;

		[System.NonSerialized]
		private TraitData data = null;

		// Constructor to initialize CardTrait with an ID and value
		public CardTrait(string id, int value)
		{
			this.id = id;
			this.value = value;
		}

		// Constructor to initialize CardTrait using TraitData
		public CardTrait(TraitData trait, int value) : this(trait.id, value) { }

		// Property for accessing TraitData, optimized for caching
		public TraitData TraitData
		{
			get
			{
				if (data == null || data.id != id)
					data = TraitData.Get(id);
				return data;
			}
		}

		// Alias for TraitData property
		public TraitData Data => TraitData;

		// Method to clone a CardTrait
		public static CardTrait Clone(CardTrait source)
		{
			return new CardTrait(source.id, source.value);
		}

		// Copies properties from the source to the destination CardTrait
		public static void Copy(CardTrait source, CardTrait dest)
		{
			if (source == null || dest == null)
				return;

			dest.id = source.id;
			dest.value = source.value;
		}

		// Clones a list of CardTrait objects, ensuring no references are shared
		public static void CloneList(List<CardTrait> source, List<CardTrait> dest)
		{
			// Ensure 'dest' has the same count as 'source', adjusting as necessary
			for (int i = 0; i < source.Count; i++)
			{
				if (i < dest.Count)
				{
					Copy(source[i], dest[i]);
				}
				else
				{
					dest.Add(Clone(source[i]));
				}
			}

			if (dest.Count > source.Count)
			{
				dest.RemoveRange(source.Count, dest.Count - source.Count);
			}
		}
	}
	[System.Serializable]
	public class CardMana
	{
		public string id;
		public int quantity;

		public CardMana(string id, int quantity)
		{
			this.id = id;
			this.quantity = quantity;
		}

		public static CardMana CloneNew(CardMana copy)
		{
			CardMana mana = new CardMana(copy.id, copy.quantity);
			return mana;
		}

		public static void Clone(CardMana source, CardMana dest)
		{
			dest.id = source.id;
			dest.quantity = source.quantity;
		}

		public static void CloneList(List<CardMana> source, List<CardMana> dest)
		{
			for (int i = 0; i < source.Count; i++)
			{
				if (i < dest.Count)
					Clone(source[i], dest[i]);
				else
					dest.Add(CloneNew(source[i]));
			}

			if (dest.Count > source.Count)
				dest.RemoveRange(source.Count, dest.Count - source.Count);
		}
	}
	/*
	public static class CardExtension
	{
		// Checks if a card is eligible for a specific ability
		public static bool IsEligibleForAbility(this Card card, AbilityData ability)
		{
			// Example: Checking if the card is not silenced or paralyzed
			if (card.HasStatus(StatusType.Silenced) || card.HasStatus(StatusType.Paralysed))
				return false;

			return ability.AreTriggerConditionsMet(GameClient.Get().GetGameData(), card);
		}

		// Calculates the total attack value, including modifiers
		public static int GetEffectiveAttack(this Card card)
		{
			int attack = card.attack;
			int armorPenalty = card.GetTraitValue("ArmorPenalty");

			// If the card has a trait that decreases its attack power
			if (armorPenalty > 0)
			{
				attack -= armorPenalty;
			}

			// Add other effects here, such as equipped weapon bonuses
			if (card.HasTrait("AttackBonus"))
			{
				attack += card.GetTraitValue("AttackBonus");
			}

			return Mathf.Max(0, attack);
		}

		// Gets the effective move value, including modifiers and status
		public static int GetEffectiveMove(this Card card)
		{
			int move = card.move;

			if (card.HasStatus(StatusType.Paralysed))
				return 0;

			return Mathf.Max(0, move + card.GetTraitValue("MoveBonus"));
		}

		// Adds an equipment item to a card if it doesn't already have an item of that type equipped
		public static bool TryAddEquipment(this Card card, EquipmentData equipment)
		{
			if (card.CanEquip(equipment))
			{
				card.EquipItem(equipment);
				return true;
			}
			return false;
		}

		// Filters a list of cards to return only those with a specified trait
		public static List<Card> FilterByTrait(List<Card> cards, string traitId)
		{
			List<Card> result = new List<Card>();
			foreach (var card in cards)
			{
				if (card.HasTrait(traitId))
				{
					result.Add(card);
				}
			}
			return result;
		}

		// Gets all abilities that a card can currently activate
		public static List<AbilityData> GetActivatableAbilities(this Card card)
		{
			List<AbilityData> activatableAbilities = new List<AbilityData>();

			foreach (AbilityData ability in card.GetAbilities())
			{
				if (ability.trigger == AbilityTrigger.Activate && card.CanDoActivatedAbilities() &&
					ability.AreTriggerConditionsMet(GameClient.Get().GetGameData(), card))
				{
					activatableAbilities.Add(ability);
				}
			}

			return activatableAbilities;
		}

		// Calculates effective health after applying all modifiers, including damage and bonuses
		public static int GetEffectiveHP(this Card card)
		{
			int effectiveHP = card.hp + card.GetTraitValue("HPBonus") - card.damage;
			return Mathf.Max(0, effectiveHP);
		}

		// Attempts to add a trait value to the card or update an existing one
		public static void AddOrUpdateTrait(this Card card, string traitId, int value)
		{
			if (card.HasTrait(traitId))
			{
				card.AddTrait(traitId, value);
			}
			else
			{
				card.SetTrait(traitId, value);
			}
		}
	}
	*/

}