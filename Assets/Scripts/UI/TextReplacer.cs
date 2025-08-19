using TMPro;
using UnityEngine;

public class TextReplacer : MonoBehaviour
{
	[SerializeField] private TextMeshProUGUI textComponent;

	private void Start()
	{

		ReplaceTextWithSprite("TARGET", "<sprite=0>"); // Replace "Hello" with sprite ID 0
		ReplaceTextWithSprite("DMG", "<sprite=1>"); // Replace "Hello" with sprite ID 0
		ReplaceTextWithSprite("PLAYERDMG", "<sprite=2>"); // Replace "Hello" with sprite ID 0
		ReplaceTextWithSprite("RANGE", "<sprite=3>"); // Replace "Hello" with sprite ID 0
		ReplaceTextWithSprite("MOVE", "<sprite=4>"); // Replace "Hello" with sprite ID 0
		ReplaceTextWithSprite("ATK", "<sprite=5>"); // Replace "Hello" with sprite ID 0
		ReplaceTextWithSprite("HP", "<sprite=6>"); // Replace "Hello" with sprite ID 0
		ReplaceTextWithSprite("POWER", "<sprite=7>"); // Replace "Hello" with sprite ID 0
		ReplaceTextWithSprite("SPEED", "<sprite=8>"); // Replace "Hello" with sprite ID 0
		ReplaceTextWithSprite("LIFE", "<sprite=9>"); // Replace "Hello" with sprite ID 0
	}

	private void ReplaceTextWithSprite(string targetText, string spriteTag)
	{
		if (textComponent != null)
		{
			textComponent.text = textComponent.text.Replace(targetText, spriteTag);
		}
	}
}