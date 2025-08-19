using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TcgEngine.Client;
using UnityEngine.Events;
using TcgEngine.UI;
using TcgEngine.FX;
using TMPro;

namespace TcgEngine.Client
{
	/// <summary>
	/// Represents the visual aspect of a card on the board.
	/// Will take the data from Card.cs and display it
	/// </summary>

	public class BoardCard : MonoBehaviour
	{
		public MeshRenderer card_glow;

		public MeshRenderer baseRenderer;
		public MeshRenderer artRenderer;

        public CanvasGroup status_group;
		public TMP_Text status_text;

		[Header("Equipment Slot Mappings")]
		public List<EquipSlotMapping> equipSlotMappings; // Map EquipmentType to BoardCardEquip

		private Dictionary<EquipmentType, BoardCardEquip> equipSlots = new Dictionary<EquipmentType, BoardCardEquip>();
		private List<BoardCardEquip> activeSlots = new List<BoardCardEquip>(); // Slots with equipment
		private float cycleTimer = 0f;
		private int currentSlotIndex = 0;
		private bool focus = false;
		private bool isHighlighted = false;
		private float cycleInterval = 2f; // Time between cycling slots
		public float fadeDuration = 0.5f;

		[Header("Ability Buttons")]
		public AbilityButton[] buttons;

		public Color glow_ally;
		public Color glow_enemy;

		public UnityAction onKill;

		private CardUI card_ui;
		private BoardCardFX card_fx;
		private Canvas canvas;

		private string card_uid = "";
		private bool destroyed = false;
		private float timer = 0f;
		private float target_alpha = 1f;
		private float status_alpha_target = 0f;
		private float delayed_damage_timer = 0f;
		private int delayed_damage = 0;
		private int prev_hp = 0;

		private bool back_to_hand;
		private Vector3 back_to_hand_target;

		private static List<BoardCard> card_list = new List<BoardCard>();

		//private Dictionary<EquipmentType, BoardCardEquip> equipSlots = new Dictionary<EquipmentType, BoardCardEquip>();

		void Awake()
		{
			card_list.Add(this);
			card_ui = GetComponent<CardUI>();
			card_fx = GetComponent<BoardCardFX>();
			canvas = GetComponentInChildren<Canvas>();
            if (card_glow != null && card_glow.material.HasProperty("_Color"))
            {
                Color c = card_glow.material.color;
                c.a = 0f; // Set to your desired alpha
                card_glow.material.color = c;
            }
            canvas.gameObject.SetActive(false);
			status_alpha_target = 0f;
			InitializeEquipSlots();
			//InitializeEquipWheel();

			if (status_group != null)
				status_group.alpha = 0f;
		}

		void OnDestroy()
		{
			card_list.Remove(this);
		}

		private void Start()
		{
			//Random slight rotation
			Vector3 board_rot = GameBoard.Get().GetAngles();
			transform.rotation = Quaternion.Euler(board_rot.x, board_rot.y, board_rot.z + Random.Range(-1f, 1f));
		}
		private void InitializeEquipSlots()
		{
			equipSlots = new Dictionary<EquipmentType, BoardCardEquip>();

			foreach (var mapping in equipSlotMappings)
			{
				if (mapping.slotUI != null)
				{
					equipSlots[mapping.equipType] = mapping.slotUI;
					mapping.slotUI.HideImmediately(); // Ensure all slots are hidden initially
				}
			}
		}
		void Update()
		{

			if (!GameClient.Get().IsReady())
				return;

			delayed_damage_timer -= Time.deltaTime;
			timer += Time.deltaTime;
			if (timer > 0.15f && !destroyed && !canvas.gameObject.activeSelf)
				canvas.gameObject.SetActive(true);

			UpdateEquipment();
			UpdateAbilities();
			UpdateStatusBar();

			PlayerControls controls = PlayerControls.Get();
			Game data = GameClient.Get().GetGameData();
			Player player = GameClient.Get().GetPlayer();
			Card card = data.GetCard(card_uid);

			if (!destroyed)
			{
				card_ui.SetCard(card);
				card_ui.SetHP(prev_hp);
			}

			//Save Previous HP
			if (!IsDamagedDelayed())
				prev_hp = card.GetHP();

			bool selected = controls.GetSelected() == this;
			Vector3 targ_pos = GetTargetPos();
			float speed = 12f;

			transform.position = Vector3.MoveTowards(transform.position, targ_pos, speed * Time.deltaTime);

			float target_alpha = IsFocus() || selected ? 1f : 0f;
			if (destroyed || timer < 1f)
				target_alpha = 0f;

			Color ccolor = player.player_id == card.player_id ? glow_ally : glow_enemy;
            if (card_glow != null && card_glow.material.HasProperty("_Color"))
            {
                float calpha = Mathf.MoveTowards(ccolor.a, target_alpha * ccolor.a, 4f * Time.deltaTime);
                ccolor.a = calpha;
                card_glow.material.color = ccolor;
            }

			card_ui.hp.color = (destroyed || card.damage > 0) ? Color.yellow : Color.white;


			//Update frame image
			Sprite frame = card.VariantData.frame_board;
            if (frame != null && card_ui.frameRenderer != null)
                SetSpriteOnRenderer(card_ui.frameRenderer, frame);


            //Ability buttons
            foreach (AbilityButton button in buttons)
				button.Hide();

			if (selected && card.player_id == player.player_id)
			{
				int index = 0;
				List<AbilityData> abilities = card.GetAbilities();
				foreach (AbilityData iability in abilities)
				{
					if (iability != null && iability.trigger == AbilityTrigger.Activate)
					{
						if (index < buttons.Length)
						{
							AbilityButton button = buttons[index];
							button.SetAbility(card, iability);
							button.SetInteractable(data.CanCastAbility(card, iability));
						}
						index++;
					}
				}
			}
			if (isHighlighted && activeSlots.Count > 1)
			{
				cycleTimer += Time.deltaTime;
				if (cycleTimer >= cycleInterval)
				{
					cycleTimer = 0f;
					CycleToNextSlot();
				}
			}
			//Status bar
			if (status_group != null)
				status_group.alpha = Mathf.MoveTowards(status_group.alpha, status_alpha_target, 5f * Time.deltaTime);
			if (activeSlots.Count <= 0)
			{
				return;
			}

			cycleTimer += Time.deltaTime;
			if (cycleTimer >= cycleInterval)
			{
				cycleTimer = 0f;
				CycleToNextSlot();
			}
		}

        private void SetSpriteOnRenderer(MeshRenderer renderer, Sprite sprite, float alpha = 1f)
        {
            if (renderer == null || sprite == null) return;

            Material mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            mat.mainTexture = sprite.texture;
            mat.color = new Color(1f, 1f, 1f, alpha);
            renderer.material = mat;
        }


        public List<Card> GetAllEquippedItems()
		{
			Game data = GameClient.Get().GetGameData();
			Card card = GetCard();

			if (card == null || card.equipped_uids == null)
			{
				Debug.LogWarning("GetAllEquippedItems called on a null card or card with no equipment.");
				return new List<Card>();
			}

			List<Card> equippedCards = new List<Card>();
			foreach (var equipUID in card.equipped_uids.Values)
			{
				Card equip = data.GetCard(equipUID);
				if (equip != null)
				{
					equippedCards.Add(equip);
					Debug.Log($"Found equipped item: {equip.CardData.title} (UID: {equipUID}) for {card.CardData.title}.");
				}
				else
				{
					Debug.LogWarning($"Failed to retrieve equipped card for UID: {equipUID}.");
				}
			}

			return equippedCards;
		}
		private void UpdateActiveSlots()
		{
			activeSlots.Clear(); // Reset the active slots list
			Card card = GetCard();
			Game data = GameClient.Get().GetGameData();

			foreach (var slot in equipSlots)
			{
				EquipmentType equipType = slot.Key;
				BoardCardEquip slotUI = slot.Value;

				if (card.equipped_uids.TryGetValue(equipType, out string equipUID))
				{
					Card equippedCard = data.GetCard(equipUID);
					if (equippedCard != null)
					{
						slotUI.SetEquipment(equippedCard); // Update the slot with equipment
						activeSlots.Add(slotUI); // Add to activeSlots for cycling
						continue;
					}
				}

				// Hide slots without equipment
				slotUI.HideImmediately();
			}

			// Log active slots for debugging
			Debug.Log($"Active slots updated: {activeSlots.Count} active slots.");
		}
		private void CycleToNextSlot()
		{
			if (!isHighlighted) return; // Prevent cycling if the card is not highlighted

			if (activeSlots.Count == 0)
			{
				Debug.LogWarning("CycleToNextSlot called, but there are no active slots!");
				return;
			}

			// Fade out the currently visible slot
			if (currentSlotIndex < activeSlots.Count)
			{
				BoardCardEquip currentSlot = activeSlots[currentSlotIndex];
				if (currentSlot.gameObject.activeSelf)
				{
					currentSlot.FadeOut(fadeDuration);
				}
			}

			// Move to the next slot
			currentSlotIndex = (currentSlotIndex + 1) % activeSlots.Count;

			// Fade in the next slot
			activeSlots[currentSlotIndex].FadeIn(fadeDuration);
		}
		private void ResetSlots()
		{
			foreach (var slot in activeSlots)
			{
				if (slot != null)
				{
					slot.HideImmediately(); // Forcefully hide the slot
				}
			}

			currentSlotIndex = 0; // Reset to the first slot
			Debug.Log("Slots reset.");
		}


		private void UpdateEquipment()
		{
			Card card = GetCard(); // Get the card data associated with this BoardCard
			Game data = GameClient.Get().GetGameData(); // Access the game data

			foreach (var slot in equipSlots)
			{
				EquipmentType equipType = slot.Key;
				BoardCardEquip slotUI = slot.Value;

				if (card.equipped_uids.TryGetValue(equipType, out string equipUID))
				{
					Card equippedCard = data.GetCard(equipUID);
					if (equippedCard != null)
					{
						slotUI.SetEquipment(equippedCard); // Update visuals for this slot
						continue;
					}
				}

				// If no equipment is found, hide the slot immediately
				slotUI.HideImmediately();
			}
		}

		private void UpdateEquipmentVisibility(bool isVisible)
		{
			foreach (var equipSlot in equipSlots.Values)
			{
				if (isVisible)
				{
					equipSlot.gameObject.SetActive(true);
				}
				else
				{
					equipSlot.Hide();
				}
			}
		}

		/*
		public void ShowSlotOccupiedWarning(EquipmentType equipType)
		{
			string message = $"Slot {equipType} is already occupied.";
			UIManager.Instance.ShowPopup(message); // Hook up to your UI manager
			Debug.LogWarning(message);
		}
		*/

		private void UpdateAbilities()
		{
			Player player = GameClient.Get().GetPlayer();
			Card card = GetCard();

			foreach (AbilityButton button in buttons)
				button.Hide();

			if (focus && card.player_id == player.player_id)
			{
				List<AbilityData> abilities = card.GetAbilities();
				int index = 0;

				foreach (AbilityData ability in abilities)
				{
					if (index < buttons.Length)
					{
						AbilityButton button = buttons[index];
						button.SetAbility(card, ability);
						button.SetInteractable(GameClient.Get().GetGameData().CanCastAbility(card, ability));
						index++;
					}
				}
			}
		}

		private void UpdateStatusBar()
		{
			Card card = GetCard();

			if (status_group != null && status_text != null && !destroyed)
			{
				string status = GetStatusText();
				string traits = GetTraitText();

				status_text.text = string.IsNullOrEmpty(status) ? traits : $"{traits}, {status}";
				status_alpha_target = string.IsNullOrEmpty(status_text.text) ? 0f : 1f;
			}

			if (status_group != null)
				status_group.alpha = Mathf.MoveTowards(status_group.alpha, status_alpha_target, 5f * Time.deltaTime);
		}
		private Vector3 GetTargetPos()
		{
			Game data = GameClient.Get().GetGameData();
			Card card = data.GetCard(card_uid);

			if (destroyed && back_to_hand && timer > 0.5f)
				return back_to_hand_target;

			BSlot slot = BSlot.Get(card.slot);
			if (slot != null)
			{
				Vector3 targ_pos = slot.GetPosition(card.slot);
				return targ_pos;
			}

			return transform.position;
		}

        public void SetCard(Card card)
        {
            if (card == null)
            {
                Debug.LogError("SetCard called with a null card.");
                return;
            }

            this.card_uid = card.uid;

            // Set transform to the card's slot position
            transform.position = GetTargetPos();

            // Update internal card reference
            prev_hp = card.GetHP();
            card_ui.SetCard(card);

            // Log for debug
            Debug.Log($"Setting card: {card.CardData.title} (UID: {card.uid})");

            // Set sprite texture to artRenderer's material
            Sprite boardArt = card.CardData.GetBoardArt(card.VariantData);
            if (boardArt != null && artRenderer != null)
            {
                Material mat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                mat.mainTexture = boardArt.texture;
                mat.color = Color.white; // Optional: ensure it's visible
                artRenderer.material = mat;

                Debug.Log($"Applied board art to renderer for: {card.CardData.title}");
            }

            // Update any equipment visuals
            UpdateEquipment();

            // Hide status bar visuals initially
            if (status_group != null)
                status_group.alpha = 0f;
        }


        public void Kill()
		{
			if (!destroyed)
			{
				Game data = GameClient.Get().GetGameData();
				Card card = data.GetCard(card_uid);
				Player player = data.GetPlayer(card.player_id);

				destroyed = true;
				timer = 0f;
				status_alpha_target = 0f;
				card_glow.enabled = false;

                Destroy(gameObject, 1.3f);

				TimeTool.WaitFor(0.8f, () =>
				{
					canvas.gameObject.SetActive(false);
				});

				GameBoard board = GameBoard.Get();
				if (player.HasCard(player.cards_hand, card) || player.HasCard(player.cards_deck, card))
				{
					back_to_hand = true;
					back_to_hand_target = player.player_id == GameClient.Get().GetPlayerID() ? -board.transform.up : board.transform.up;
					back_to_hand_target = back_to_hand_target * 10f;
				}

				if (!back_to_hand)
				{
					card.hp = 0;
					card_ui.SetCard(card);
				}

				if (onKill != null)
					onKill.Invoke();
			}
		}

		//Offset the HP visuals by a value so the HP dont go down before end of animation (like a projectile)
		public void DelayDamage(int damage, float duration = 1f)
		{
			if (damage != 0)
			{
				delayed_damage = damage;
				delayed_damage_timer = duration;
			}
		}

		public int GetDelayedHP()
		{
			Game game = GameClient.Get().GetGameData();
			Card card = GetCard();
			if (delayed_damage_timer > 0f && game.IsInDiscard(card))
				return delayed_damage; //Dead
			if (delayed_damage_timer > 0f)
				return card.GetHP(delayed_damage);
			return card.GetHP();
		}

		public bool IsDamagedDelayed()
		{
			return delayed_damage_timer > 0f;
		}

		private void ShowStatusBar()
		{
			Card card = GetCard();
			if (card != null && status_text != null && !destroyed)
			{
				string stxt = GetStatusText();
				string ttxt = GetTraitText();

				if (stxt.Length > 0 && ttxt.Length > 0)
					status_text.text = ttxt + ", " + stxt;
				else
					status_text.text = ttxt + stxt;
			}

			bool show_status = status_text != null && status_text.text.Length > 0;
			status_alpha_target = show_status ? 1f : 0f;
		}

		public string GetStatusText()
		{
			Card card = GetCard();
			string txt = "";
			foreach (CardStatus astatus in card.GetAllStatus())
			{
				StatusData istats = StatusData.Get(astatus.type);
				if (istats != null && !string.IsNullOrEmpty(istats.title))
				{
					int ival = Mathf.Max(astatus.value, Mathf.CeilToInt(astatus.duration / 2f));
					string sval = ival > 1 ? " " + ival : "";
					txt += istats.GetTitle() + sval + ", ";
				}
			}
			if (txt.Length > 2)
				txt = txt.Substring(0, txt.Length - 2);
			return txt;
		}

		public string GetTraitText()
		{
			Card card = GetCard();
			string txt = "";
			foreach (CardTrait atrait in card.GetAllTraits())
			{
				TraitData itrait = TraitData.Get(atrait.id);
				if (itrait != null && !string.IsNullOrEmpty(itrait.title))
				{
					int ival = atrait.value;
					string sval = ival > 1 ? " " + ival : "";
					txt += itrait.GetTitle() + sval + ", ";
				}
			}
			if (txt.Length > 2)
				txt = txt.Substring(0, txt.Length - 2);
			return txt;
		}

		public bool IsDead()
		{
			return destroyed;
		}

		public bool IsFocus()
		{

			return focus; // Default to main card focus
		}

		/*
		public bool IsEquipFocus => equipment != null && equipment.IsFocus();
		*/
		public void OnMouseEnter()
		{
			if (GameUI.IsUIOpened() || GameTool.IsMobile()) return;

			if (focus) return; // Prevent re-entering logic if already focused
			focus = true;

			isHighlighted = true;
			cycleTimer = 0f;

			// Stop any ongoing animations or coroutines
			StopAllSlotAnimations();

			UpdateActiveSlots();

			if (activeSlots.Count > 0)
			{
				currentSlotIndex = 0; // Start cycling from the first active slot
				activeSlots[currentSlotIndex].FadeIn(fadeDuration); // Show the first slot immediately
			}

			Debug.Log("Mouse entered: Card is now focused and highlighted.");
		}
		public void OnMouseExit()
		{
			focus = false; // Mark the card as unfocused
			status_alpha_target = 0f;

			if (!isHighlighted) return;
			isHighlighted = false;

			// Stop any ongoing animations or coroutines
			StopAllSlotAnimations();

			foreach (var slot in activeSlots)
			{
				if (slot != null)
				{
					slot.HideImmediately(); // Forcefully hide the slot
				}
			}

			Debug.Log("Mouse exited: Card is no longer highlighted.");
		}
		private void StopAllSlotAnimations()
		{
			foreach (var slot in activeSlots)
			{
				if (slot != null)
				{
					slot.StopCurrentAnimation(); // Call the encapsulated method
				}
			}

			Debug.Log("All slot animations stopped.");
		}



		public void OnMouseDown()
		{
			if (GameUI.IsOverUILayer("UI"))
				return;

			PlayerControls.Get().SelectCard(this);

			if (GameTool.IsMobile())
			{
				focus = true;
				ShowStatusBar();
			}
		}

		public void OnMouseUp()
		{

		}

		public void OnMouseOver()
		{
			if (Input.GetMouseButtonDown(1))
			{
				PlayerControls.Get().SelectCardRight(this);
			}
		}
	
		public string GetCardUID()
		{
			return card_uid;
		}

		//Return main card (not equip)
		public Card GetCard()
		{
			Game data = GameClient.Get().GetGameData();
			return data.GetCard(card_uid); // Assuming card_uid is defined elsewhere in BoardCard
		}

		//Return equip card
		public List<Card> GetEquipCards()
		{
			Game data = GameClient.Get().GetGameData();
			Card card = GetCard();

			if (card == null || card.equipped_uids == null)
				return new List<Card>();

			// Retrieve all equipped cards
			List<Card> equippedCards = new List<Card>();
			foreach (string equipUID in card.equipped_uids.Values)
			{
				Card equip = data.GetCard(equipUID);
				if (equip != null)
					equippedCards.Add(equip);
			}

			return equippedCards;
		}
		public List<Card> GetAllEquipCards()
		{
			Game data = GameClient.Get().GetGameData();
			Card card = GetCard();

			if (card == null || card.equipped_uids == null)
				return new List<Card>();

			List<Card> equippedCards = new List<Card>();
			foreach (var type in card.equipped_uids.Keys)
			{
				Card equipCard = data.GetCard(card.equipped_uids[type]);
				if (equipCard != null)
					equippedCards.Add(equipCard);
			}

			return equippedCards;
		}
		//Return either main or equip card based on which one is focused
		public Card GetEquipCard(EquipmentType type)
		{
			Game data = GameClient.Get().GetGameData();
			Card card = GetCard();

			if (card == null || !card.equipped_uids.ContainsKey(type))
				return null;

			return data.GetCard(card.equipped_uids[type]);
		}
		public Card GetFocusCard()
		{
			return GetCard();
		}

		public CardData GetCardData()
		{
			Card card = GetCard();
			if (card != null)
				return CardData.Get(card.card_id);
			return null;
		}

		public Slot GetSlot()
		{
			return GetCard().slot;
		}

		public BoardCardFX GetCardFX()
		{
			return card_fx;
		}

		public CardData CardData { get { return GetCardData(); } }

		public static int GetNbCardsBoardPlayer(int player_id)
		{
			int nb = 0;
			foreach (BoardCard acard in card_list)
			{
				if (acard != null && acard.GetCard().player_id == player_id)
					nb++;
			}
			return nb;
		}

		public static BoardCard GetNearestPlayer(Vector3 pos, int skip_player_id, BoardCard skip, float range = 2f)
		{
			BoardCard nearest = null;
			float min_dist = range;
			foreach (BoardCard card in card_list)
			{
				float dist = (card.transform.position - pos).magnitude;
				if (dist < min_dist && card != skip && skip_player_id != card.GetCard().player_id)
				{
					min_dist = dist;
					nearest = card;
				}
			}
			return nearest;
		}

		public static BoardCard GetNearest(Vector3 pos, BoardCard skip, float range = 2f)
		{
			BoardCard nearest = null;
			float min_dist = range;
			foreach (BoardCard card in card_list)
			{
				float dist = (card.transform.position - pos).magnitude;
				if (dist < min_dist && card != skip)
				{
					min_dist = dist;
					nearest = card;
				}
			}
			return nearest;
		}

		public static BoardCard GetFocus()
		{
			foreach (BoardCard card in card_list)
			{
				if (card.IsFocus() /*||card.IsEquipFocus()*/)
					return card;
			}
			return null;
		}

		public static void UnfocusAll()
		{
			foreach (BoardCard card in card_list)
			{
				card.focus = false;
				card.status_alpha_target = 0f;
			}
		}

		public static BoardCard Get(string uid)
		{
			foreach (BoardCard card in card_list)
			{
				if (card.card_uid == uid)
					return card;
			}
			return null;
		}

		public static List<BoardCard> GetAll()
		{
			return card_list;
		}
	}
	[System.Serializable]
	public class EquipSlotMapping
	{
		public EquipmentType equipType; // The type of equipment
		public BoardCardEquip slotUI; // UI slot for this equipment type
	}
}