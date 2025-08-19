using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SplashScreenManager : MonoBehaviour
{
	public Image[] splashImages;         // Assign your splash screen images here
	public float displayDuration = 2f;   // Time each splash screen is displayed
	public float fadeDuration = 1f;      // Duration of the fade-in/out transitions

	void Start()
	{
		// Start the splash screen sequence
		StartCoroutine(ShowSplashScreens());
	}

	private IEnumerator ShowSplashScreens()
	{
		foreach (Image splashImage in splashImages)
		{
			// Ensure all images are initially inactive
			foreach (Image img in splashImages)
			{
				img.gameObject.SetActive(false);
			}

			// Activate the current image
			splashImage.gameObject.SetActive(true);

			// Set the image to fully transparent before displaying it
			CanvasGroup canvasGroup = splashImage.GetComponent<CanvasGroup>();
			if (canvasGroup == null)
			{
				canvasGroup = splashImage.gameObject.AddComponent<CanvasGroup>();
			}
			canvasGroup.alpha = 0; // Start fully transparent

			// Fade in
			yield return StartCoroutine(FadeIn(canvasGroup));

			// Wait for the display duration
			yield return new WaitForSeconds(displayDuration);

			// Fade out
			yield return StartCoroutine(FadeOut(canvasGroup));

			// Deactivate the current image after fading out
			splashImage.gameObject.SetActive(false);
		}

		// Load the main game scene after all splash screens have been shown
		LoadNextScene();
	}

	private IEnumerator FadeIn(CanvasGroup canvasGroup)
	{
		float elapsedTime = 0f;
		while (elapsedTime < fadeDuration)
		{
			elapsedTime += Time.deltaTime;
			canvasGroup.alpha = Mathf.Clamp01(elapsedTime / fadeDuration);
			yield return null;
		}
	}

	private IEnumerator FadeOut(CanvasGroup canvasGroup)
	{
		float elapsedTime = 0f;
		while (elapsedTime < fadeDuration)
		{
			elapsedTime += Time.deltaTime;
			canvasGroup.alpha = 1 - Mathf.Clamp01(elapsedTime / fadeDuration);
			yield return null;
		}
	}

	private void LoadNextScene()
	{
		SceneManager.LoadScene("Menu"); // Replace with your actual main scene name
	}
}