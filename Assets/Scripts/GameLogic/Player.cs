using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TcgEngine.AI;
namespace TcgEngine
{
    //Represent the current state of a player during the game (data only)

    [System.Serializable]
    public class Player
    {
        public int player_id;
        public string username;
        public string avatar;
        public string cardback;
        public string deck;

		public bool hasSomethingDied = false;

        public bool is_ai = false;
        public int ai_level;

        public bool connected = false; //Connected to server and game
        public bool ready = false;     //Sent all player data, ready to play

        public int hp;
        public int hp_max;
        public int mana = 0;
        public int mana_max = 0;
        public int kill_count = 0;

        public Dictionary<string, Card> cards_all = new Dictionary<string, Card>(); //Dictionnary for quick access to any card by UID

        public List<Card> cards_deck = new List<Card>();    //Cards in the player's deck
        public List<Card> cards_hand = new List<Card>();    //Cards in the player's hand
        public List<Card> cards_board = new List<Card>();   //Cards on the board
        public List<Card> cards_discard = new List<Card>(); //Cards in the player's discard
        public List<Card> cards_banish = new List<Card>();  //Cards in the player's banish
        public List<Card> cards_oblivion = new List<Card>();  //Cards in the player's oblivion
        public List<Card> cards_secret = new List<Card>();  //Cards in the player's secret area
        public List<Card> cards_temp = new List<Card>();    //Temporary cards that have just been created, not assigned to any zone yet

        // A dictionary to hold equipped items by equipment type
        public Dictionary<EquipmentType, Card> cards_equipment = new Dictionary<EquipmentType, Card>();
        public Dictionary<Card, int> cards_limbo = new Dictionary<Card, int>();

        public List<CardTrait> traits = new List<CardTrait>();              //Current persistant traits the cards has
        public List<CardTrait> ongoing_traits = new List<CardTrait>();      //Current ongoing traits the cards has

        public List<CardStatus> status = new List<CardStatus>();    //Current persistant (or with duration) traits the cards has
        public List<CardStatus> ongoing_status = new List<CardStatus>();    //Current ongoing traits the cards has

        public List<ActionHistory> history_list = new List<ActionHistory>();  //History of actions performed by the player

		public Dictionary<string, int> manas = new Dictionary<string, int>();
		public Dictionary<string, int> manas_max = new Dictionary<string, int>();
		public List<Mana> deck_manas = new List<Mana>();

		public Player(int id)
        {
            this.player_id = id;
        }
        public bool IsReady() { return ready && cards_all.Count > 0; }
        public bool IsConnected() { return connected || is_ai; }

        public virtual void ClearOngoing() { ongoing_status.Clear(); ongoing_traits.Clear(); }

        //---- Cards ---------

        public void AddCard(List<Card> card_list, Card card)
        {
            card_list.Add(card);
        }

        public void RemoveCard(List<Card> card_list, Card card)
        {
            card_list.Remove(card);
        }

        public virtual void RemoveCardFromAllGroups(Card card)
        {
            cards_deck.Remove(card);
            cards_hand.Remove(card);
            cards_board.Remove(card);
            cards_discard.Remove(card);
            cards_banish.Remove(card);
            cards_oblivion.Remove(card);
            cards_secret.Remove(card);
            cards_limbo.Remove(card);
            cards_temp.Remove(card);

			// Remove the card from all equipment slots
			var equipmentToRemove = cards_equipment
				.Where(pair => pair.Value == card)
				.Select(pair => pair.Key)
				.ToList(); // Collect all equipment types to remove

			foreach (var equipType in equipmentToRemove)
			{
				cards_equipment.Remove(equipType);
				Debug.Log($"[DEBUG] {card.CardData.title} removed from {equipType} slot.");
			}

			Debug.Log($"[DEBUG] {card.CardData.title} removed from all groups.");

		}
		public virtual void UnequipFromAllCards(Card equip)
		{
			if (equip == null)
			{
				Debug.LogWarning("UnequipFromAllCards failed: Equipment is null.");
				return;
			}

			foreach (Card card in cards_board)
			{
				if (card == null)
					continue;

				// Check if the equipment is equipped and remove it
				if (card.equipped_uids.Values.Contains(equip.uid))
				{
					EquipmentType equipType = equip.CardData.equipType;

					if (card.equipped_uids.Remove(equipType))
					{
						Debug.Log($"[DEBUG] {equip.CardData.title} unequipped from {card.CardData.title}.");
					}
				}
			}
		}

		public Card GetBearerCard(Card equipment)
		{
			if (equipment == null)
				return null;

			// Iterate through all cards on the board
			foreach (Card card in cards_board)
			{
				if (card == null)
					continue;

				// Check if any equipment UID in the card matches the provided equipment UID
				if (card.equipped_uids.Values.Contains(equipment.uid))
				{
					return card; // This card is the bearer
				}
			}

			return null; // No bearer found
		}

		/*
        // Remove a card from the appropriate equipment pile
        public void UnequipCard(Card card)
        {
            if (card == null) return;

            // Remove card from the specific equipment type if it matches
            foreach (var equipmentType in cards_equipment.Keys)
            {
                if (cards_equipment[equipmentType] == card)
                {
                    cards_equipment[equipmentType] = null;
                    break;
                }
            }
        }
        public void UnequipItem(EquipmentType equipmentType)
        {
            if (cards_equipment.ContainsKey(equipmentType))
            {
                cards_equipment[equipmentType] = null;
            }
        }


        // Unequip all cards from all equipment piles
        public void UnequipFromAllCards()
        {
            foreach (Card card in cards_board)
            {
                UnequipCard(card);
            }
        }
        */
		public void ReturnCardsFromLimbo(int currentTurn)
		{
			List<Card> cardsToReturn = new List<Card>();

			foreach (var entry in cards_limbo)
			{
				Card card = entry.Key;
				int returnTurn = entry.Value;

				if (currentTurn >= returnTurn)
				{
					cardsToReturn.Add(card);
				}
			}

			foreach (Card card in cardsToReturn)
			{
				card.ResetStats();       // Reset the card's stats and state
				card.damage = 0;            // Clear damage
				
				AddCardToHand(card);
				cards_limbo.Remove(card);
				Debug.Log($"{card.CardData.title} has returned from limbo to the hand.");
			}
		}




		// Method to add a card to the limbo pile
		public void AddCardToLimbo(Card card, int returnTurn)
		{
			if (card != null)
			{
				cards_limbo[card] = returnTurn; // Store the card with its return turn
			}
		}


		// Method to remove a card from the limbo pile
		public void RemoveCardFromLimbo(Card card)
        {
            if (cards_limbo.ContainsKey(card))
            {
                cards_limbo.Remove(card);
                Debug.Log($"{card.CardData.title} has been removed from limbo.");
            }
        }
        // Update player stats based on the equipped item (for example, updating attack, defense, etc.)

        public void AddCardToHand(Card card)
        {
            if (card != null && !cards_hand.Contains(card))
            {
                RemoveCardFromAllGroups(card); // Ensure the card is removed from all other piles
                cards_hand.Add(card);
                Debug.Log($"{card.CardData.title} has been added to the hand.");
            }
        }



        public virtual Card GetRandomCard(List<Card> card_list, System.Random rand)
        {
            if (card_list.Count > 0)
                return card_list[rand.Next(0, card_list.Count)];
            return null;
        }

        public bool HasCard(List<Card> card_list, Card card)
        {
            return card_list.Contains(card);
        }

        public Card GetHandCard(string uid)
        {
            foreach (Card card in cards_hand)
            {
                if (card.uid == uid)
                    return card;
            }
            return null;
        }

        public Card GetBoardCard(string uid)
        {
            foreach (Card card in cards_board)
            {
                if (card.uid == uid)
                    return card;
            }
            return null;
        }
        // Retrieve a specific equipped card by UID
        public Card GetEquipCard(string uid)
        {
            // Iterate through each EquipmentType entry in the 2D dictionary
            foreach (var equipmentTypeEntry in cards_equipment)
            {
                Card card = equipmentTypeEntry.Value; // Directly access the card
                if (card != null && card.uid == uid)
                    return card;
            }
            return null; // Return null if no match is found
        }


        public Card GetDeckCard(string uid)
        {
            foreach (Card card in cards_deck)
            {
                if (card.uid == uid)
                    return card;
            }
            return null;
        }

        public Card GetDiscardCard(string uid)
        {
            foreach (Card card in cards_discard)
            {
                if (card.uid == uid)
                    return card;
            }
            return null;
        }
        public Card GetBanishCard(string uid)
        {
            foreach (Card card in cards_banish)
            {
                if (card.uid == uid)
                    return card;
            }
            return null;
        }
		public Card GetLimboCard(string uid)
		{
			if (string.IsNullOrEmpty(uid))
				return null;

			foreach (Card card in cards_limbo.Keys) // Iterate over the keys (cards) in the dictionary
			{
				if (card != null && card.uid == uid)
					return card;
			}
			return null; // Return null if the card is not found
		}

		/*
		public Card GetBearerCard(Card equipmentCard)
		{
			return equipmentCard != null ? GetBearerCard(equipmentCard.uid) : null;
		}

		public Card GetBearerCard(string equipmentUid)
		{
			if (string.IsNullOrEmpty(equipmentUid))
				return null;

			// Iterate over all cards the player has on the board to find the bearer
			foreach (Card card in cards_board)
			{
				if (card.equipped_uids.ContainsValue(equipmentUid))
				{
					return card; // Return the card that is bearing the equipment
				}
			}

			return null; // No bearer found
		}
        */

		public Card GetSlotCard(Slot slot)
        {
            foreach (Card card in cards_board)
            {
                if (card != null && card.slot == slot)
                    return card;
            }
            return null;
        }

        public Card GetCard(string uid)
        {
            if (uid != null)
            {
                bool valid = cards_all.TryGetValue(uid, out Card card);
                if (valid)
                    return card;
            }
            return null;
        }

        public bool IsOnBoard(Card card)
        {
            return card != null && GetBoardCard(card.uid) != null;
        }


        //---- Slots ---------

        public Slot GetRandomSlot(System.Random rand)
        {
            return Slot.GetRandom(player_id, rand);
        }

        public virtual Slot GetRandomEmptySlot(System.Random rand, List<Slot> list_mem = null)
        {
            List<Slot> valid = GetEmptySlots(list_mem);
            if (valid.Count > 0)
                return valid[rand.Next(0, valid.Count)];
            return Slot.None;
        }

        public virtual Slot GetRandomOccupiedSlot(System.Random rand, List<Slot> list_mem = null)
        {
            List<Slot> valid = GetOccupiedSlots(list_mem);
            if (valid.Count > 0)
                return valid[rand.Next(0, valid.Count)];
            return Slot.None;
        }

        public List<Slot> GetEmptySlots(List<Slot> list_mem = null)
        {
            List<Slot> valid = list_mem != null ? list_mem : new List<Slot>();
            foreach (Slot slot in Slot.GetAll(player_id))
            {
                Card slot_card = GetSlotCard(slot);
                if (slot_card == null)
                    valid.Add(slot);
            }
            return valid;
        }

        public List<Slot> GetOccupiedSlots(List<Slot> list_mem = null)
        {
            List<Slot> valid = list_mem != null ? list_mem : new List<Slot>();
            foreach (Slot slot in Slot.GetAll(player_id))
            {
                Card slot_card = GetSlotCard(slot);
                if (slot_card != null)
                    valid.Add(slot);
            }
            return valid;
        }

        //------ Custom Traits/Stats ---------

        public void SetTrait(string id, int value)
        {
            CardTrait trait = GetTrait(id);
            if (trait != null)
            {
                trait.value = value;
            }
            else
            {
                trait = new CardTrait(id, value);
                traits.Add(trait);
            }
        }

        public void AddTrait(string id, int value)
        {
            CardTrait trait = GetTrait(id);
            if (trait != null)
                trait.value += value;
            else
                SetTrait(id, value);
        }

        public void AddOngoingTrait(string id, int value)
        {
            CardTrait trait = GetOngoingTrait(id);
            if (trait != null)
            {
                trait.value += value;
            }
            else
            {
                trait = new CardTrait(id, value);
                ongoing_traits.Add(trait);
            }
        }

        public void RemoveTrait(string id)
        {
            for (int i = traits.Count - 1; i >= 0; i--)
            {
                if (traits[i].id == id)
                    traits.RemoveAt(i);
            }
        }

        public CardTrait GetTrait(string id)
        {
            foreach (CardTrait trait in traits)
            {
                if (trait.id == id)
                    return trait;
            }
            return null;
        }

        public CardTrait GetOngoingTrait(string id)
        {
            foreach (CardTrait trait in ongoing_traits)
            {
                if (trait.id == id)
                    return trait;
            }
            return null;
        }

        public List<CardTrait> GetAllTraits()
        {
            List<CardTrait> all_traits = new List<CardTrait>();
            all_traits.AddRange(traits);
            all_traits.AddRange(ongoing_traits);
            return all_traits;
        }

        public int GetTraitValue(TraitData trait)
        {
            if (trait != null)
                return GetTraitValue(trait.id);
            return 0;
        }

        public virtual int GetTraitValue(string id)
        {
            int val = 0;
            CardTrait stat1 = GetTrait(id);
            CardTrait stat2 = GetOngoingTrait(id);
            if (stat1 != null)
                val += stat1.value;
            if (stat2 != null)
                val += stat2.value;
            return val;
        }

        public bool HasTrait(TraitData trait)
        {
            if (trait != null)
                return HasTrait(trait.id);
            return false;
        }

        public bool HasTrait(string id)
        {
            foreach (CardTrait trait in traits)
            {
                if (trait.id == id)
                    return true;
            }
            return false;
        }

        //---- Status ---------

        public void AddStatus(StatusData status, int value, int duration)
        {
            if (status != null)
                AddStatus(status.effect, value, duration);
        }

        public void AddOngoingStatus(StatusData status, int value)
        {
            if (status != null)
                AddOngoingStatus(status.effect, value);
        }

        public void AddStatus(StatusType effect, int value, int duration)
        {
            if (effect != StatusType.None)
            {
                CardStatus status = GetStatus(effect);
                if (status == null)
                {
                    status = new CardStatus(effect, value, duration);
                    this.status.Add(status);
                }
                else
                {
                    status.value += value;
                    status.duration = Mathf.Max(status.duration, duration);
                    status.permanent = status.permanent || duration == 0;
                }
            }
        }

        public void AddOngoingStatus(StatusType effect, int value)
        {
            if (effect != StatusType.None)
            {
                CardStatus status = GetOngoingStatus(effect);
                if (status == null)
                {
                    status = new CardStatus(effect, value, 0);
                    ongoing_status.Add(status);
                }
                else
                {
                    status.value += value;
                }
            }
        }

        public void RemoveStatus(StatusType effect)
        {
            for (int i = status.Count - 1; i >= 0; i--)
            {
                if (status[i].type == effect)
                    status.RemoveAt(i);
            }
        }

        public CardStatus GetStatus(StatusType effect)
        {
            foreach (CardStatus status in status)
            {
                if (status.type == effect)
                    return status;
            }
            return null;
        }

        public CardStatus GetOngoingStatus(StatusType effect)
        {
            foreach (CardStatus status in ongoing_status)
            {
                if (status.type == effect)
                    return status;
            }
            return null;
        }

        public List<CardStatus> GetAllStatus()
        {
            List<CardStatus> all_status = new List<CardStatus>();
            all_status.AddRange(status);
            all_status.AddRange(ongoing_status);
            return all_status;
        }

        public bool HasStatus(StatusType effect)
        {
            return GetStatus(effect) != null || GetOngoingStatus(effect) != null;
        }

        public virtual int GetStatusValue(StatusType type)
        {
            CardStatus status1 = GetStatus(type);
            CardStatus status2 = GetOngoingStatus(type);
            int v1 = status1 != null ? status1.value : 0;
            int v2 = status2 != null ? status2.value : 0;
            return v1 + v2;
        }

        public virtual void ReduceStatusDurations()
        {
            for (int i = status.Count - 1; i >= 0; i--)
            {
                if (!status[i].permanent)
                {
                    status[i].duration -= 1;
                    if (status[i].duration <= 0)
                        status.RemoveAt(i);
                }
            }
        }

        //---- History ---------

        public void AddHistory(ushort type, Card card)
        {
            ActionHistory order = new ActionHistory();
            order.type = type;
            order.card_id = card.card_id;
            order.card_uid = card.uid;
            history_list.Add(order);
        }

        public void AddHistory(ushort type, Card card, Card target)
        {
            ActionHistory order = new ActionHistory();
            order.type = type;
            order.card_id = card.card_id;
            order.card_uid = card.uid;
            order.target_uid = target.uid;
            history_list.Add(order);
        }

        public void AddHistory(ushort type, Card card, Player target)
        {
            ActionHistory order = new ActionHistory();
            order.type = type;
            order.card_id = card.card_id;
            order.card_uid = card.uid;
            order.target_id = target.player_id;
            history_list.Add(order);
        }

        public void AddHistory(ushort type, Card card, AbilityData ability)
        {
            ActionHistory order = new ActionHistory();
            order.type = type;
            order.card_id = card.card_id;
            order.card_uid = card.uid;
            order.ability_id = ability.id;
            history_list.Add(order);
        }

        public void AddHistory(ushort type, Card card, AbilityData ability, Card target)
        {
            ActionHistory order = new ActionHistory();
            order.type = type;
            order.card_id = card.card_id;
            order.card_uid = card.uid;
            order.ability_id = ability.id;
            order.target_uid = target.uid;
            history_list.Add(order);
        }

        public void AddHistory(ushort type, Card card, AbilityData ability, Player target)
        {
            ActionHistory order = new ActionHistory();
            order.type = type;
            order.card_id = card.card_id;
            order.card_uid = card.uid;
            order.ability_id = ability.id;
            order.target_id = target.player_id;
            history_list.Add(order);
        }

        public void AddHistory(ushort type, Card card, AbilityData ability, Slot target)
        {
            ActionHistory order = new ActionHistory();
            order.type = type;
            order.card_id = card.card_id;
            order.card_uid = card.uid;
            order.ability_id = ability.id;
            order.slot = target;
            history_list.Add(order);
        }


        //---- Action Check ---------

        public virtual bool CanPayMana(Card card)
        {
            if (card.CardData.IsDynamicManaCost())
                return true;
            foreach (var mana in card.manas)
			{
				if (mana.id == "")
				{
					var mana_left = card.GetGenericMana();
					foreach (var pmana in manas)
					{
						int mana_to_pay = Mathf.Min(mana_left, pmana.Value);
						mana_left -= mana_to_pay;
					}

					if (mana_left > 0)
						return false;
				}
				else
				{
					var mana_key = MainMana(mana.id);
					if (manas[mana_key] < card.GetMana(mana_key))
						return false;
				}
			}

			return true;
		}

        public virtual void PayMana(Card card)
        {
            if (!card.CardData.IsDynamicManaCost())
                mana -= card.GetMana();
			foreach (var mana in card.manas)
			{
				if (mana.id == "")
				{
					var mana_left = card.GetGenericMana();
					foreach (var pmana in manas.ToList())
					{
						int mana_to_pay = Mathf.Min(mana_left, pmana.Value);
						manas[pmana.Key] -= mana_to_pay;
						mana_left -= mana_to_pay;
					}
				}
				else
				{
					var mana_key = MainMana(mana.id);
					manas[mana_key] -= card.GetMana(mana_key);
				}
			}
		}

        public virtual bool CanPayAbility(Card card, AbilityData ability)
        {
			bool exhaust = !card.exhausted || !ability.exhaust;

			foreach (var mana in ability.manas)
			{
				if (mana.mana == null)
				{
					var mana_left = mana.quantity;
					foreach (var pmana in manas)
					{
						int mana_to_pay = Mathf.Min(mana_left, pmana.Value);
						mana_left -= mana_to_pay;
					}

					if (mana_left > 0)
						return false;
				}
				else
				{
					var mana_key = MainMana(mana.mana.id);
					if (manas[mana_key] < mana.quantity)
						return false;
				}
			}

			return exhaust;
        }
		public string MainMana(ManaData mana_data)
		{
			return mana_data != null ? mana_data.id : deck_manas.First(dmana => dmana.in_deck).mana_id;
		}

		public string MainMana()
		{
			return deck_manas.First(dmana => dmana.in_deck).mana_id;
		}

		public string MainMana(string mana_id)
		{
			// Handle empty mana_id case with a default fallback
			if (string.IsNullOrEmpty(mana_id))
				return MainMana(); // Assumes MainMana() handles the default case

			// Find the matching mana
			var matchingMana = deck_manas.FirstOrDefault(dmana => dmana.in_deck && dmana.mana_id == mana_id);

			if (matchingMana != null)
			{
				var result = matchingMana.mana_id;
				Debug.Log($"Matching mana found: {result}");
				return result;
			}
			else
			{
				Debug.LogWarning($"Mana ID '{mana_id}' not found in deck_manas.");

				// Provide a fallback mana_id instead of an empty string
				const string fallbackManaId = "generic_mana"; // Replace with a valid default mana_id
				return fallbackManaId;
			}
		}

		public void AddMana(ManaData mana_data, int amount, bool add = true)
		{
			var mana_key = MainMana(mana_data);
			if (add)
				manas[mana_key] += amount;
			else
				manas[mana_key] = amount;
			manas[mana_key] = Mathf.Max(manas[mana_key], 0);
		}

		public int Mana()
		{
			int total = 0;
			foreach (var mana in manas)
			{
				total += mana.Value;
			}

			return total;
		}

		public int ManaMax()
		{
			int total = 0;
			foreach (var mana in manas_max)
			{
				total += mana.Value;
			}

			return total;
		}

		public int ManaMax(ManaData mana_data)
		{
			var mana_key = MainMana(mana_data);
			var dmana = deck_manas.FirstOrDefault(dmana => dmana.mana_id == mana_key);
			return GameplayData.Get().mana_max * dmana.quantity;
		}

		public void AddManaMax(ManaData mana_data, int amount, bool add = true, bool current = true)
		{
			// Get the mana key from the provided ManaData
			var mana_key = MainMana(mana_data);

			if (string.IsNullOrEmpty(mana_key))
			{
				Debug.LogWarning("Mana key is null or empty.");
				return;
			}

			// Find the matching mana in the deck
			var dmana = deck_manas.FirstOrDefault(dmana => dmana.mana_id == mana_key);

			if (dmana == null)
			{
				Debug.LogWarning($"No matching mana found in deck for key: {mana_key}");
				return;
			}

			// Ensure the mana key exists in the dictionary
			if (!manas.ContainsKey(mana_key))
			{
				Debug.LogWarning($"Mana key '{mana_key}' not found in player's mana dictionary.");
				manas[mana_key] = 0; // Initialize if missing
			}

			if (current)
			{
				// Add or set current mana
				if (add)
					manas[mana_key] += amount;
				else
					manas[mana_key] = amount;

				// Clamp the current mana value
				manas[mana_key] = Mathf.Clamp(manas[mana_key], 0, GameplayData.Get().mana_max * dmana.quantity);
			}

			// Add or set max mana
			if (add)
				manas_max[mana_key] += amount;
			else
				manas_max[mana_key] = amount;

			// Clamp the max mana value
			manas_max[mana_key] = Mathf.Clamp(manas_max[mana_key], 0, GameplayData.Get().mana_max * dmana.quantity);
		}

		public virtual bool IsDead()
        {
            if (cards_hand.Count == 0 && cards_board.Count == 0 && cards_deck.Count == 0)
                return true;
            if (hp <= 0)
                return true;
            return false;
        }

        //--------------------

        //Clone all player variables into another var, used mostly by the AI when building a prediction tree
        public static void Clone(Player source, Player dest)
        {
            if (source == null || dest == null)
                throw new ArgumentNullException("Source or destination cannot be null.");

            dest.player_id = source.player_id;
            dest.is_ai = source.is_ai;
            dest.ai_level = source.ai_level;

            // Properties not needed for AI predictions (commented out for clarity)
            // dest.username = source.username;
            // dest.avatar = source.avatar;
            // dest.deck = source.deck;
            // dest.connected = source.connected;
            // dest.ready = source.ready;

            dest.hp = source.hp;
            dest.hp_max = source.hp_max;
            dest.mana = source.mana;
            dest.mana_max = source.mana_max;
            dest.kill_count = source.kill_count;

            // Clone all card collections
            Card.CloneDict(source.cards_all, dest.cards_all);

            // Clone references for various card lists
            Card.CloneListRef(dest.cards_all, source.cards_board, dest.cards_board);

			Card.CloneListRef(dest.cards_all, source.cards_hand, dest.cards_hand);
            Card.CloneListRef(dest.cards_all, source.cards_deck, dest.cards_deck);
            Card.CloneListRef(dest.cards_all, source.cards_discard, dest.cards_discard);
            Card.CloneListRef(dest.cards_all, source.cards_banish, dest.cards_banish);
            Card.CloneListRef(dest.cards_all, source.cards_secret, dest.cards_secret);
            Card.CloneListRef(dest.cards_all, source.cards_temp, dest.cards_temp);

            // Clone `cards_limbo` dictionary specifically, copying card references and associated turn values
            dest.cards_limbo.Clear();
            foreach (var entry in source.cards_limbo)
            {
                if (entry.Key != null)
                    dest.cards_limbo[entry.Key] = entry.Value;
            }
			dest.cards_equipment.Clear(); // Ensure the destination dictionary is empty before cloning
			foreach (var entry in source.cards_equipment)
			{
				EquipmentType equipmentType = entry.Key;
				Card card = entry.Value;

				if (card != null && dest.cards_all.ContainsKey(card.uid)) // Check if the card exists in dest.cards_all
				{
					dest.cards_equipment[equipmentType] = dest.cards_all[card.uid]; // Use the cloned card reference from dest.cards_all
				}
			}
			CloneDict(source.manas_max, dest.manas_max);
			CloneDict(source.manas, dest.manas);
			// Clone card status lists
			CardStatus.CloneList(source.status, dest.status);
            CardStatus.CloneList(source.ongoing_status, dest.ongoing_status);
        }

			public static void CloneDict(Dictionary<string, int> source, Dictionary<string, int> dest)
		{
			foreach (KeyValuePair<string, int> pair in source)
			{
				dest[pair.Key] = pair.Value;
			}
		}
	}

		[System.Serializable]
    public class ActionHistory
    {
        public ushort type;
        public string card_id;
        public string card_uid;
        public string target_uid;
        public string ability_id;
        public int target_id;
        public Slot slot;
    }
}