using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TcgEngine.UI;
using TMPro;

namespace TcgEngine.Client
{
    /// <summary>
    /// Represents the visual deck on the board
    /// Will show number of cards in deck/discard when hovering
    /// </summary>
    
    public class BoardDeck : MonoBehaviour
    {
        public bool opponent;
        public UIPanel hover_panel;
        public GameObject deck_render;
        public Transform deck_model_root;
        private GameObject current_deck_model;
        public TMP_Text deck_value;
        public TMP_Text discard_value;
        public TMP_Text banish_value;
        public TMP_Text limbo_value;

        private bool hover = false;
        
        void Start()
        {
            if (GameTool.IsMobile())
            {
                hover_panel?.SetVisible(true);
            }
        }

        void Update()
        {
            Refresh();
        }

        private void Refresh()
        {
            if (!GameClient.Get().IsReady())
                return;

            Player player = opponent ? GameClient.Get().GetOpponentPlayer() : GameClient.Get().GetPlayer();
            if (player == null)
                return;

            CardbackData cb = CardbackData.Get(player.cardback);

            // Replace sprite logic with 3D model instantiation
            if (cb != null && cb.deck_model != null && deck_model_root != null)
            {
                if (current_deck_model != null)
                    Destroy(current_deck_model);

                current_deck_model = Instantiate(cb.deck_model, deck_model_root);
                current_deck_model.transform.localPosition = Vector3.zero;
                current_deck_model.transform.localRotation = Quaternion.identity;
            }

            if (deck_value != null)
                deck_value.text = player.cards_deck.Count.ToString();
            if (discard_value != null)
                discard_value.text = player.cards_discard.Count.ToString();
            if (banish_value != null)
                banish_value.text = player.cards_banish.Count.ToString();
            if (limbo_value != null)
                limbo_value.text = player.cards_limbo.Count.ToString();
        }

        public void ShowDeckCards()
        {
            Player player = GameClient.Get().GetPlayer();
            CardSelector.Get().Show(player.cards_deck, "DECK");
        }

        public void ShowDiscardCards()
        {
            Player player = opponent ? GameClient.Get().GetOpponentPlayer() : GameClient.Get().GetPlayer();
            CardSelector.Get().Show(player.cards_discard, "DISCARD");
        }

        public void ShowBanishedCards()
        {
            Player player = opponent ? GameClient.Get().GetOpponentPlayer() : GameClient.Get().GetPlayer();
            CardSelector.Get().Show(player.cards_banish, "BANISHED");
        }

		public void ShowLimboCards()
		{
			Player player = opponent ? GameClient.Get().GetOpponentPlayer() : GameClient.Get().GetPlayer();

			// Extract the keys (Card objects) from the `cards_limbo` dictionary
			List<Card> limboCards = new List<Card>(player.cards_limbo.Keys);

			// Display the limbo cards using the card selector
			CardSelector.Get().Show(limboCards, "LIMBO");
		}


		private void ShowHover(bool hover)
        {
            if(!GameTool.IsMobile())
                hover_panel?.SetVisible(hover);
        }

        private void OnMouseEnter()
        {
            hover = true;
            ShowHover(hover);
            Refresh();
        }

        private void OnMouseExit()
        {
            hover = false;
            ShowHover(hover);
        }

        private void OnDisable()
        {
            hover = false;
            ShowHover(hover);
        }

        private void OnMouseOver()
        {
            if (!opponent && Input.GetMouseButtonDown(0))
                ShowDeckCards(); //Cannot see opponent deck
            else if(Input.GetMouseButtonDown(1))
                ShowDiscardCards(); //Cant see both player discard
        }
    }
}
