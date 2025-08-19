using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using TcgEngine.AI;

namespace TcgEngine
{
	[CreateAssetMenu(fileName = "CardPlayCondition", menuName = "TcgEngine/AI/Condition/CardRestriction")]
	public class CardPlayCondition : ScriptableObject
	{
		[Header("ID")]
		public string id; // The unique identifier for this condition
		[Header("Card Data")]
		public CardData card; // Reference to the CardData object
		[TextArea]
		public string description; // A brief explanation of why this card is restricted
		[Header("Card Restrictions")]
		public bool restrictIfAIIsAlone;
		public bool restrictIfOpponentHasNoCards;
		public bool restrictIfSpecificCardOnBoard;
		public CardData specificCard; // Reference to the specific card

		public bool EvaluateConditions(Game gameData, int aiPlayerId)
		{
			Debug.Log($"Evaluating conditions for card {card.id} for AI player {aiPlayerId}.");
			Player aiPlayer = gameData.GetPlayer(aiPlayerId);
			Player opponentPlayer = gameData.GetOpponentPlayer(aiPlayerId);

			if (restrictIfAIIsAlone && aiPlayer.cards_board.Count > 0 && opponentPlayer.cards_board.Count == 0)
			{
				Debug.Log($"Restriction triggered: AI is the only one with cards on the board.");
				return true;
			}

			if (restrictIfOpponentHasNoCards && opponentPlayer.cards_board.Count == 0)
			{
				Debug.Log($"Restriction triggered: Opponent has no cards on the board.");
				return true;
			}

			if (restrictIfSpecificCardOnBoard && specificCard != null)
			{
				foreach (Card card in aiPlayer.cards_board)
				{
					if (card.CardData == specificCard)
					{
						Debug.Log($"Restriction triggered: Specific card {specificCard.id} is already on the board.");
						return true;
					}
				}
			}

			return false;
		}
	}
}
