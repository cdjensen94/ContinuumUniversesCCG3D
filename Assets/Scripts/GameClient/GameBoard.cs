using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TcgEngine.Client;
using UnityEngine.Events;
using TcgEngine.UI;

namespace TcgEngine.Client
{
	/// <summary>
	/// Manages board cards: spawning, despawning, and handling end-game logic.
	/// Updates the state of the game board based on server data.
	/// </summary>
	public class GameBoard : MonoBehaviour
	{
		[Header("Card Prefab")]
		public GameObject cardPrefab;

		[Header("Events")]
		public UnityAction<Card> OnCardSpawned;
		public UnityAction<Card> OnCardKilled;

		private bool gameEnded = false;
		private static GameBoard _instance;

		void Awake()
		{
			_instance = this;
		}

		void Update()
		{
			if (!GameClient.Get().IsReady())
				return;

			UpdateBoardCards();
			CheckEndGame();
		}

		/// <summary>
		/// Updates the board state by spawning new cards and removing killed cards.
		/// </summary>
		private void UpdateBoardCards()
		{
			Game data = GameClient.Get().GetGameData();
			List<BoardCard> currentBoardCards = BoardCard.GetAll();

			SpawnMissingCards(data);
			RemoveInvalidCards(currentBoardCards, data);
		}

		/// <summary>
		/// Spawns cards on the board that are not yet represented visually.
		/// </summary>
		private void SpawnMissingCards(Game data)
		{
			foreach (Player player in data.players)
			{
				foreach (Card card in player.cards_board)
				{
					if (card != null && BoardCard.Get(card.uid) == null)
					{
						SpawnCard(card);
					}
				}
			}
		}

		/// <summary>
		/// Removes cards that are no longer valid or have been killed.
		/// </summary>
		private void RemoveInvalidCards(List<BoardCard> currentBoardCards, Game data)
		{
			for (int i = currentBoardCards.Count - 1; i >= 0; i--)
			{
				BoardCard boardCard = currentBoardCards[i];
				if (boardCard != null && IsInvalidBoardCard(boardCard, data))
				{
					KillCard(boardCard);
				}
			}
		}

		/// <summary>
		/// Spawns a new card on the board.
		/// </summary>
		private void SpawnCard(Card card)
		{
			if (cardPrefab == null)
			{
				Debug.LogError("Card prefab is not assigned!");
				return;
			}

			GameObject cardObj = Instantiate(cardPrefab, Vector3.zero, Quaternion.identity);
			cardObj.SetActive(true);

			BoardCard boardCard = cardObj.GetComponent<BoardCard>();
			if (boardCard != null)
			{
				boardCard.SetCard(card);
				OnCardSpawned?.Invoke(card);
			}
			else
			{
				Debug.LogError("Spawned card does not have a BoardCard component.");
			}
		}

		/// <summary>
		/// Kills and removes a card from the board.
		/// </summary>
		private void KillCard(BoardCard boardCard)
		{
			if (boardCard == null)
			{
				Debug.LogWarning("Attempted to kill a null BoardCard.");
				return;
			}

			boardCard.Kill();
			OnCardKilled?.Invoke(boardCard.GetCard());
		}

		/// <summary>
		/// Determines if a board card is no longer valid.
		/// </summary>
		private bool IsInvalidBoardCard(BoardCard boardCard, Game data)
		{
			Card card = data.GetBoardCard(boardCard.GetCardUID());
			return card == null && !boardCard.IsDead() && !boardCard.IsDamagedDelayed();
		}

		/// <summary>
		/// Checks if the game has ended and triggers the end-game sequence if true.
		/// </summary>
		private void CheckEndGame()
		{
			Game data = GameClient.Get().GetGameData();

			if (!gameEnded && data.state == GameState.GameEnded)
			{
				gameEnded = true;
				EndGame();
			}
		}

		/// <summary>
		/// Triggers the end-game sequence.
		/// </summary>
		public void EndGame()
		{
			StartCoroutine(HandleEndGame());
		}

		/// <summary>
		/// Handles the end-game animations, sound effects, and UI updates.
		/// </summary>
		private IEnumerator HandleEndGame()
		{
			Game data = GameClient.Get().GetGameData();
			Player winner = data.GetPlayer(data.current_player);
			Player currentPlayer = GameClient.Get().GetPlayer();
			bool isWin = winner != null && currentPlayer.player_id == winner.player_id;
			bool isTie = winner == null;

			// Fade out music
			AudioTool.Get().FadeOutMusic("music");

			yield return new WaitForSeconds(1f);

			// Show end-game animations and play sounds
			ShowEndGameEffects(isWin, isTie);
			PlayEndGameAudio(isWin);

			yield return new WaitForSeconds(2f);

			// Show the end-game panel
			EndGamePanel.Get().ShowEnd(data.current_player);
		}

		/// <summary>
		/// Displays end-game effects like particle systems.
		/// </summary>
		private void ShowEndGameEffects(bool isWin, bool isTie)
		{
			if (isWin && AssetData.Get().win_fx != null)
				Instantiate(AssetData.Get().win_fx, Vector3.zero, Quaternion.identity);
			else if (isTie && AssetData.Get().tied_fx != null)
				Instantiate(AssetData.Get().tied_fx, Vector3.zero, Quaternion.identity);
			else if (!isWin && AssetData.Get().lose_fx != null)
				Instantiate(AssetData.Get().lose_fx, Vector3.zero, Quaternion.identity);
		}

		/// <summary>
		/// Plays end-game audio based on win or loss state.
		/// </summary>
		private void PlayEndGameAudio(bool isWin)
		{
			if (isWin)
			{
				AudioTool.Get().PlaySFX("ending_sfx", AssetData.Get().win_audio);
				AudioTool.Get().PlayMusic("music", AssetData.Get().win_music, 0.4f, false);
			}
			else
			{
				AudioTool.Get().PlaySFX("ending_sfx", AssetData.Get().defeat_audio);
				AudioTool.Get().PlayMusic("music", AssetData.Get().defeat_music, 0.4f, false);
			}
		}

		/// <summary>
		/// Casts a ray from the mouse to the game board for positional queries.
		/// </summary>
		public Vector3 RaycastMouseBoard()
		{
			Ray ray = GameCamera.Get().MouseToRay(Input.mousePosition);
			Plane plane = new Plane(transform.forward, 0f);

			return plane.Raycast(ray, out float dist) ? ray.GetPoint(dist) : Vector3.zero;
		}

		/// <summary>
		/// Gets the rotation angles of the game board.
		/// </summary>
		public Vector3 GetAngles()
		{
			return transform.rotation.eulerAngles;
		}

		/// <summary>
		/// Singleton instance accessor.
		/// </summary>
		public static GameBoard Get()
		{
			return _instance;
		}
	}
}
