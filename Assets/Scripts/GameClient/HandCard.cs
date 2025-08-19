using TcgEngine.Client;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TcgEngine.UI;

namespace TcgEngine.Client
{
    /// <summary>
    /// Represents the visual aspect of a card in hand.
    /// Will take the data from Card.cs and display it
    /// </summary>

    public class HandCard : MonoBehaviour
    {
        public MeshRenderer card_glow;
        public Transform card_transform;        // replaces RectTransform
        public Transform hand_transform;        // parent container if needed
        public float move_speed = 10f;
        public float move_rotate_speed = 4f;
        public float move_max_rotate = 10f;

        [HideInInspector]
        public Vector3 deck_position;
        [HideInInspector]
        public float deck_angle;

        private string card_uid = "";

        private CardUI card_ui;
        private Vector3 start_scale;
        private Vector3 current_rotate;
        private Vector3 target_rotate;
        private Vector3 prev_pos;

        private bool destroyed = false;
        private float focus_timer = 0f;

        private bool focus = false;
        private bool drag = false;
        private bool selected = false;

		// --- Add below your existing fields (after move_* fields is fine)
		[SerializeField] private LayerMask dragSurfaceMask;   // set in Inspector to your "Board/Table" layer
		[SerializeField] private float rayMaxDistance = 100f;
		[SerializeField] private float dragLift = 0.02f;      // ~2 cm above table while dragging


		private static List<HandCard> card_list = new List<HandCard>();

        void Awake()
        {
            card_list.Add(this);
            card_ui = GetComponent<CardUI>();
            card_transform = transform;
            hand_transform = transform.parent; // Or assign manually in Inspector if needed
            start_scale = transform.localScale;
        }


        private void Start()
        {

        }

        private void OnDestroy()
        {
            card_list.Remove(this);
        }

        void Update()
        {
            if (!GameClient.Get().IsReady())
                return;

            Card card = GetCard();
            Vector3 target_position = deck_position;
            Vector3 target_size = start_scale;

            focus_timer += Time.deltaTime;
			// BEFORE
			// if (IsFocus()) { target_position = deck_position + Vector3.up * 40f; }

			// AFTER  // CHANGED
			if (IsFocus())
			{
				target_position = deck_position + Vector3.up * 0.05f; // ~5 cm
			}


			if (IsDrag())
            {
                target_position = GetTargetPosition();
                target_size = start_scale * 0.75f;
                Vector3 dir = card_transform.position - prev_pos;
                Vector3 addrot = new Vector3(dir.y * 90f, -dir.x * 90f, 0f);
                target_rotate += addrot * move_rotate_speed * Time.deltaTime;
                target_rotate = new Vector3(
                    Mathf.Clamp(target_rotate.x, -move_max_rotate, move_max_rotate),
                    Mathf.Clamp(target_rotate.y, -move_max_rotate, move_max_rotate),
                    0f
                );
                current_rotate = Vector3.Lerp(current_rotate, target_rotate, move_rotate_speed * Time.deltaTime);
            }
            else
            {
                target_rotate = new Vector3(0f, 0f, deck_angle);
                current_rotate = new Vector3(0f, 0f, deck_angle);
            }

			// BEFORE
			card_transform.localPosition = Vector3.Lerp(card_transform.localPosition, target_position, Time.deltaTime * move_speed);
			card_transform.localRotation = Quaternion.Slerp(card_transform.localRotation, Quaternion.Euler(current_rotate), Time.deltaTime * move_speed);

			// AFTER (world space)  // CHANGED
			//card_transform.position = Vector3.Lerp(card_transform.position, target_position, Time.deltaTime * move_speed);
			//card_transform.rotation = Quaternion.Slerp(card_transform.rotation, Quaternion.Euler(current_rotate), Time.deltaTime * move_speed);
			card_transform.localScale = Vector3.Lerp(card_transform.localScale, target_size, 5f * Time.deltaTime);

            card_ui.SetCard(card);
            card_glow.enabled = IsFocus() || IsDrag();
            prev_pos = Vector3.Lerp(prev_pos, card_transform.position, 1f * Time.deltaTime);

            if (!drag && selected && Input.GetMouseButtonDown(0))
                selected = false;
        }


		// CHANGED: world-space dragging, masked raycast, slight hover
		private Vector3 GetTargetPosition()
		{
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

			// Raycast only against your board/table surfaces
			if (Physics.Raycast(ray, out RaycastHit hit, rayMaxDistance, dragSurfaceMask, QueryTriggerInteraction.Ignore))
			{
				// Avoid hitting yourself (in case of overlap)
				if (hit.collider.transform.IsChildOf(transform))
					return card_transform.position;

				Vector3 tpos = hit.point;
				Card card = GetCard();

				if (card.CardData.IsRequireTarget())
				{
					// Using deck_position as WORLD
					tpos = deck_position + Vector3.up * dragLift + Vector3.right * (tpos.x / 10f);
				}
				else
				{
					tpos.y += dragLift; // keep the card slightly above the surface
				}

				return tpos;
			}

			// Fallback: infinite plane at y=0
			Plane plane = new Plane(Vector3.up, Vector3.zero);
			if (plane.Raycast(ray, out float enter))
			{
				Vector3 p = ray.GetPoint(enter);
				p.y += dragLift;
				return p;
			}

			return deck_position; // last resort
		}



		public void SetCard(Card card)
        {
            this.card_uid = card.uid;
            card_ui.SetCard(card);
        }

        public void Kill()
        {
            if (!destroyed)
            {
                destroyed = true;
                Destroy(gameObject);
            }
        }

        public bool IsFocus()
        {
            if (GameTool.IsMobile())
                return selected && !drag;
            return focus && !drag && focus_timer > 0f;
        }

        public bool IsDrag()
        {
            return drag;
        }

        public Card GetCard()
        {
            Game gdata = GameClient.Get().GetGameData();
            return gdata.GetCard(card_uid);
        }

        public CardData GetCardData()
        {
            Card card = GetCard();
            if (card != null)
                return CardData.Get(card.card_id);
            return null;
        }

        public string GetCardUID()
        {
            return card_uid;
        }

        public void OnMouseEnterCard()
        {
            if (GameUI.IsUIOpened())
                return;

            focus = true;
        }

        public void OnMouseExitCard()
        {
            focus = false;
            focus_timer = -0.2f;
        }

        public void OnMouseDownCard()
        {
            if (GameUI.IsOverUILayer("UI"))
                return;

            UnselectAll();
            drag = true;
            selected = true;
            PlayerControls.Get().UnselectAll();
            AudioTool.Get().PlaySFX("hand_card", AssetData.Get().hand_card_click_audio);
        }

        public void OnMouseUpCard()
        {
            Vector2 mpos = GameCamera.Get().MouseToPercent(Input.mousePosition);
            Vector3 board_pos = GameBoard.Get().RaycastMouseBoard();
            if (drag && mpos.y > 0.25f)
                TryPlayCard(board_pos);
            else
                HandCardArea.Get().SortCards();
            drag = false;
        }

        public void TryPlayCard(Vector3 board_pos)
        {
            if (!GameClient.Get().IsYourTurn())
            {
                WarningText.ShowNotYourTurn();
                return;
            }

            BSlot bslot = BSlot.GetNearest(board_pos);
            int player_id = GameClient.Get().GetPlayerID();
            Game gdata = GameClient.Get().GetGameData();
            Player player = gdata.GetPlayer(player_id);
            Card card = GetCard();

            Slot slot = Slot.None;
            if (bslot != null)
                slot = bslot.GetEmptySlot(board_pos);
            if(bslot != null && card.CardData.IsRequireTarget())
                slot = bslot.GetSlot(board_pos);

            Card slot_card = bslot?.GetSlotCard(board_pos);
            if (bslot != null && card.CardData.IsRequireTargetSpell() && slot_card != null && slot_card.HasStatus(StatusType.SpellImmunity))
            {
                WarningText.ShowSpellImmune();
                return;
            }

            if (!player.CanPayMana(card))
            {
                WarningText.ShowNoMana();
                return;
            }

            if (gdata.CanPlayCard(card, slot, true))
            {
                PlayCard(slot);
            }
        }

        public void PlayCard(Slot slot)
        {
            GameClient.Get().PlayCard(GetCard(), slot);
            HandCardArea.Get().DelayRefresh(GetCard());
            Destroy(gameObject);
            if (GameTool.IsMobile())
                BoardCard.UnfocusAll();
        }

        public CardData CardData { get { return GetCardData(); } }

        public static HandCard GetDrag()
        {
            foreach (HandCard card in card_list)
            {
                if (card.IsDrag())
                    return card;
            }
            return null;
        }

        public static HandCard GetFocus()
        {
            foreach (HandCard card in card_list)
            {
                if (card.IsFocus())
                    return card;
            }
            return null;
        }

        public static HandCard Get(string uid)
        {
            foreach (HandCard card in card_list)
            {
                if (card && card.GetCardUID() == uid)
                    return card;
            }
            return null;
        }

        public static void UnselectAll()
        {
            foreach (HandCard card in card_list)
                card.selected = false;
        }

        public static List<HandCard> GetAll()
        {
            return card_list;
        }
    }
}
