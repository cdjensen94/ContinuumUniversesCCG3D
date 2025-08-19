using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TcgEngine.UI
{
    /// <summary>
    /// Bar that contains multiple icons to represent a value, such as a mana bar during the game.
    /// </summary>
    public class EnergyBar : MonoBehaviour
    {
        public Image[] icons;                // Array of icons to represent energy
        public Sprite sprite_empty;         // Default sprite for empty slots

        private CardManaData[] manaArray;   // Holds the mana data
        private bool isDynamicCost;         // Tracks if the cost is dynamic

        /// <summary>
        /// Sets the mana data for the bar and refreshes the display.
        /// </summary>
        public void SetCardManaValues(CardManaData[] manaDataArray, bool dynamicCost = false)
        {
            manaArray = manaDataArray;
            isDynamicCost = dynamicCost;
            Refresh();
        }

        /// <summary>
        /// Refresh the energy bar UI.
        /// </summary>
        public void Refresh()
        {
            ResetIcons();

            if (manaArray == null || manaArray.Length == 0)
                return;

            int index = 0;

            // Show dynamic cost indicator if applicable
            if (isDynamicCost && index < icons.Length)
            {
                icons[index].sprite = ManaData.Get("dynamic")?.icon ?? sprite_empty;
                index++;
            }

            // Assign sprites for each mana type
            foreach (CardManaData manaData in manaArray)
            {
                Sprite manaSprite = manaData?.mana?.icon ?? sprite_empty;

                for (int i = 0; i < manaData.quantity && index < icons.Length; i++, index++)
                {
                    icons[index].sprite = manaSprite;
                }

                if (index >= icons.Length)
                    break;
            }
        }

        /// <summary>
        /// Resets all icons to the empty sprite.
        /// </summary>
        private void ResetIcons()
        {
            foreach (Image icon in icons)
            {
                if (icon != null)
                    icon.sprite = sprite_empty;
            }
        }

        /// <summary>
        /// Applies a material to all icons.
        /// </summary>
        public void SetMat(Material mat)
        {
            foreach (Image icon in icons)
            {
                if (icon != null)
                    icon.material = mat;
            }
        }
    }
}
