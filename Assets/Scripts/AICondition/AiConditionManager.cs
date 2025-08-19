using System.Collections.Generic;
using UnityEngine;

namespace TcgEngine.AI
{
	[CreateAssetMenu(fileName = "CardPlayConditionManager", menuName = "TcgEngine/AI/CardPlayConditionManager")]
	public class CardPlayConditionManager : ScriptableObject
	{
		[Header("ID")]
		public string id;

		[Tooltip("List of conditions to evaluate card restrictions.")]
		public List<CardPlayCondition> conditions;
		[SerializeField]
		private static Dictionary<string, CardPlayCondition> conditionDictionary = new Dictionary<string, CardPlayCondition>();

		// Serialized for Inspector

		private static CardPlayConditionManager instance;
		bool isRestricted = false;
		/// <summary>
		/// Ensures the manager is properly loaded and accessible as a singleton.
		/// </summary>
		public static CardPlayConditionManager Instance
		{
			get
			{
				if (instance == null)
				{
					// Load from Resources if not already assigned
					instance = Resources.Load<CardPlayConditionManager>("");
					if (instance == null)
						Debug.LogError("CardPlayConditionManager instance could not be loaded. Ensure it exists in Resources.");
				}
				return instance;
			}
		}

		/// <summary>
		/// Determines if a card should be restricted for the AI player.
		/// </summary>
		/// <param name="id">ID of the card to check.</param>
		/// <param name="gameData">Game data object containing the game state.</param>
		/// <param name="aiPlayerId">ID of the AI player evaluating the condition.</param>
		/// <returns>True if the card is restricted, otherwise false.</returns>
		public bool ShouldRestrictCard(CardData cardData, Game gameData, int aiPlayerId)
		{
			if (conditionDictionary.TryGetValue(cardData.id, out var condition))
			{
				if (condition.EvaluateConditions(gameData, aiPlayerId))
				{
					Debug.Log($"Card {cardData.id} restricted by condition: {condition.id}");
					return true; // Early exit
				}
			}
			return false; // No restriction
		}

		public IEnumerable<CardPlayCondition> GetConditionsForCard(CardData cardData)
		{
			if (conditionDictionary.TryGetValue(cardData.id, out CardPlayCondition condition))
			{
				yield return condition;
			}
		}




		/// <summary>
		/// Loads conditions from Resources to the condition list.
		/// </summary>


		/// <summary>
		/// Retrieves all conditions managed by this instance.
		/// </summary>
		public static List<CardPlayCondition> GetAllConditions()
		{
			return new List<CardPlayCondition>(conditionDictionary.Values);
		}


		/// <summary>
		/// Retrieves a specific condition by its ID.
		/// </summary>
		public static CardPlayCondition GetConditionById(string id)
		{
			if (conditionDictionary.TryGetValue(id, out var condition))
			{
				return condition;
			}
			Debug.LogWarning($"Condition with ID {id} not found.");
			return null;
		}

	}
}
