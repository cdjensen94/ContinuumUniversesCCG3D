using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TcgEngine.UI
{
	/// <summary>
	/// Bar that dynamically displays multiple mana types, including current and max quantities,
	/// using mana-specific empty sprites.
	/// </summary>
	public class IconBar : MonoBehaviour
	{
		public Image[] icons; // Array of icons to display mana

		private Dictionary<string, int> currentMana; // Current mana values
		private Dictionary<string, int> maxMana;     // Max mana values
		public bool auto_refresh = true; // Auto-refresh bar

		void Update()
		{
			if (auto_refresh)
				Refresh();
		}

		/// <summary>
		/// Sets the mana values for the bar using the player's mana data.
		/// </summary>
		/// <param name="currentMana">The player's current mana values.</param>
		/// <param name="maxMana">The player's max mana values.</param>
		public void SetManaValues(Dictionary<string, int> currentMana, Dictionary<string, int> maxMana)
		{
			this.currentMana = currentMana;
			this.maxMana = maxMana;
			Refresh();
		}

		/// <summary>
		/// Refreshes the bar to display the current and max mana values with mana-specific empty sprites.
		/// </summary>
		public void Refresh()
		{
			ResetIcons();

			if (currentMana == null || maxMana == null)
				return;

			int index = 0;

			foreach (ManaData manaData in ManaData.mana_list)
			{
				if (!maxMana.ContainsKey(manaData.id))
					continue;

				int current = currentMana.ContainsKey(manaData.id) ? currentMana[manaData.id] : 0;
				int max = maxMana[manaData.id];

				// Add icons for the current mana
				for (int i = 0; i < current; i++)
				{
					if (index >= icons.Length)
					{
						Debug.LogWarning("Not enough icons to display all mana values.");
						break;
					}

					icons[index].sprite = manaData.icon; // Use the full icon for current mana
					icons[index].gameObject.SetActive(true); // Ensure the icon is visible
					index++;
				}

				// Add empty icons for the remaining max mana
				for (int i = current; i < max; i++)
				{
					if (index >= icons.Length)
					{
						Debug.LogWarning("Not enough icons to display all max mana values.");
						break;
					}

					icons[index].sprite = manaData.empty; // Use the mana-specific empty sprite
					icons[index].gameObject.SetActive(true);
					index++;
				}
			}

			// Hide unused icons
			for (int i = index; i < icons.Length; i++)
			{
				icons[i].gameObject.SetActive(false);
			}
		}

		/// <summary>
		/// Resets all icons to hidden.
		/// </summary>
		private void ResetIcons()
		{
			foreach (Image icon in icons)
			{
				icon.gameObject.SetActive(false);
			}
		}
	}
}
