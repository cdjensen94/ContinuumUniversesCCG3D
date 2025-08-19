using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TcgEngine.UI;
using TMPro;

namespace TcgEngine.Client
{
	public class BoardCardEquip : MonoBehaviour
	{
		
		[Header("UI Elements")]
		public Image equipImage; // Icon for the equipment
		public Image equip_glow;
		public TMP_Text equipHP; // HP display for the equipment
		private CanvasGroup canvasGroup;

		public Color glow_ally;
		public Color glow_enemy;

		[Tooltip("The type of equipment this slot represents.")]

		private Canvas canvas;
		private RectTransform rect;

		private Card equip;
		private bool focus;
		private bool isInitialized = false;
		private List<Card> equippedCards = new List<Card>(); // List of equipment cards
		private int currentIndex = 0; // Current equipment being displayed
		private float cycleTimer = 0f; // Timer for cycling
		private float cycleInterval = 2f; // Time between cycles (in seconds)
		public Coroutine currentFadeCoroutine { get; private set; }
		private void Awake()
		{
			canvasGroup = GetComponent<CanvasGroup>();
			if (canvasGroup == null)
			{
				Debug.LogWarning($"{name}: CanvasGroup component was not found. Adding one dynamically.");
				canvasGroup = gameObject.AddComponent<CanvasGroup>();
			}

			HideImmediately();// Ensure the slot starts hidden
		}

		private void Update()
		{
			if (equippedCards.Count > 1)
			{
				cycleTimer += Time.deltaTime;
				if (cycleTimer >= cycleInterval)
				{
					cycleTimer = 0f;
					CycleNext(); // Show the next equipment
				}
			}

		}

		public void SetEquip(Card equippedCard)
		{
			equipImage.sprite = equippedCard.CardData.GetBoardArt(equippedCard.VariantData)
					?? AssetData.Get().default_equip_icon;
			gameObject.SetActive(true);
		}
		public void SetVisibility(bool visible, float duration = 0f)
		{
			if (visible)
			{
				FadeIn(duration);
			}
			else
			{
				FadeOut(duration);
			}
		}

		public void SetDefaultIcon(Sprite defaultIcon)
		{
			equipImage.sprite = AssetData.Get().default_equip_icon;
			gameObject.SetActive(true);
		}

		public void SetEquipment(Card equippedCard)
		{
			// Set visuals for the equipment
			equipImage.sprite = equippedCard.CardData.GetBoardArt(equippedCard.VariantData)
								?? AssetData.Get().default_equip_icon;
			equipHP.text = equippedCard.GetHP().ToString();
			isInitialized = true; // Mark the slot as initialized
			gameObject.SetActive(true);
		}
private void CycleNext()
{
    if (equippedCards.Count == 0) return;

    currentIndex = (currentIndex + 1) % equippedCards.Count;
    DisplayEquipment(currentIndex);
}


		public void HideImmediately()
		{
			if (currentFadeCoroutine != null)
			{
				StopCoroutine(currentFadeCoroutine); // Cancel any ongoing fade
			}

			if (canvasGroup != null)
			{
				canvasGroup.alpha = 0f;
			}

			gameObject.SetActive(false);
		}
		public void StopCurrentAnimation()
		{
			if (currentFadeCoroutine != null)
			{
				StopCoroutine(currentFadeCoroutine);
				currentFadeCoroutine = null; // Clear the reference
				Debug.Log($"{name}: Animation stopped.");
			}
		}
		private void ShowEquipment(int index)
		{
			if (index < 0 || index >= equippedCards.Count)
				return;

			Card equipment = equippedCards[index];
			equipImage.sprite = equipment.CardData.GetBoardArt(equipment.VariantData);
			equipHP.text = equipment.GetHP().ToString();
			gameObject.SetActive(true);
		}
		private void DisplayEquipment(int index)
		{
			if (index < 0 || index >= equippedCards.Count) return;

			Card equipment = equippedCards[index];
			equipImage.sprite = equipment.CardData.GetBoardArt(equipment.VariantData)
								?? AssetData.Get().default_equip_icon;
			equipHP.text = equipment.GetHP().ToString();
			gameObject.SetActive(true);
		}
		public void Hide()
		{
			gameObject.SetActive(false);
		}

		public Card GetCard()
		{
			return equip;
		}

		void OnDisable()
		{
			focus = false;
		}

		public void FadeIn(float duration, float delay = 0f)
		{
			if (currentFadeCoroutine != null)
			{
				StopCoroutine(currentFadeCoroutine); // Stop any ongoing fade
			}

			gameObject.SetActive(true); // Ensure the GameObject is active
			currentFadeCoroutine = StartCoroutine(FadeWithDelay(canvasGroup.alpha, 1f, duration, delay, hideAfter: false));
		}

		public void FadeOut(float duration, float delay = 0f)
		{
			if (!gameObject.activeSelf)
			{
				Debug.LogWarning($"{name}: Cannot fade out an inactive GameObject.");
				return;
			}

			if (currentFadeCoroutine != null)
			{
				StopCoroutine(currentFadeCoroutine); // Stop any ongoing fade
			}

			currentFadeCoroutine = StartCoroutine(FadeWithDelay(canvasGroup.alpha, 0f, duration, delay, hideAfter: true));
		}


		private IEnumerator FadeWithDelay(float from, float to, float duration, float delay, bool hideAfter)
		{
			if (canvasGroup == null)
			{
				Debug.LogError($"{name}: CanvasGroup is missing during fade.");
				yield break;
			}

			// Optional delay before starting the fade
			if (delay > 0f)
			{
				yield return new WaitForSeconds(delay);
			}

			float timer = 0f;
			canvasGroup.alpha = from;

			while (timer < duration)
			{
				timer += Time.deltaTime;
				canvasGroup.alpha = Mathf.Lerp(from, to, timer / duration);
				yield return null;
			}

			canvasGroup.alpha = to; // Ensure alpha is set to the final value

			if (hideAfter && to == 0f)
			{
				Debug.Log($"{name}: Fade complete. Hiding slot.");
				gameObject.SetActive(false); // Deactivate the GameObject
				yield break; // Ensure the coroutine exits completely after hiding
			}

			currentFadeCoroutine = null; // Reset the coroutine reference
		}






		private IEnumerator Fade(float to, float duration, bool hideAfter)
		{
			if (canvasGroup == null)
			{
				Debug.LogError($"{name}: CanvasGroup is missing during fade.");
				yield break;
			}

			// Start fading from the current alpha value
			float from = canvasGroup.alpha;
			float timer = 0f;

			while (timer < duration)
			{
				timer += Time.deltaTime;
				canvasGroup.alpha = Mathf.Lerp(from, to, timer / duration);
				yield return null;
			}

			canvasGroup.alpha = to; // Ensure alpha is set to the final value

			if (hideAfter && to == 0f)
			{
				gameObject.SetActive(false);
			}

			currentFadeCoroutine = null; // Clear the reference when the coroutine finishes
		}



	}
}
