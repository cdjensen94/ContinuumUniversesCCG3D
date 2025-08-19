using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TcgEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using TMPro; // Import the TextMeshPro namespace

namespace TcgEngine.UI
{
    /// <summary>
    /// Script to display all stats of a card,
    /// used by other scripts that display cards like BoardCard, HandCard, CollectionCard, etc.
    /// </summary>
    public class CardUI : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler

    {
        public MeshRenderer cardRenderer;
        public MeshRenderer frameRenderer;
        public MeshRenderer borderRenderer;
        public MeshRenderer teamRenderer;
        public MeshRenderer colorRenderer;
        public MeshRenderer rarityRenderer;
        public MeshRenderer attackRenderer;
        public MeshRenderer armorRenderer;
        public MeshRenderer hpRenderer;
        public MeshRenderer rangeRenderer;
        public MeshRenderer speedRenderer;
        public MeshRenderer moveRenderer;
        public MeshRenderer powerRenderer;
        public MeshRenderer themeRenderer;

        public Material baseMaterial; // Assign a URP-compatible unlit transparent material in Inspector

        public EnergyBar energyBar;

        public TMP_Text attack;
        public TMP_Text hp;
        public TMP_Text range;
        public TMP_Text move;
        public TMP_Text armor;
        public TMP_Text speed;
        public TMP_Text power;
        public TMP_Text cost;
        public TMP_Text card_title;
        public TMP_Text card_text;

        public TraitUI[] stats;

        public UnityAction<CardUI> onClick;
        public UnityAction<CardUI> onClickRight;

        private CardData card;
        private VariantData variant;

        public Image cost_icon2;
        public TMP_Text cost2;
        private bool is_hovering = false;

        [Header("Default Sprites")]
        public Sprite defaultCardSprite;
        public Sprite defaultFrameSprite;
        public Sprite defaultBorderSprite;
        public Sprite defaultThemeSprite;
        public Sprite defaultTeamSprite;
        public Sprite defaultRaritySprite;
        public Sprite defaultColorSprite;


        void Awake()
        {
            SetStatVisibility(false);
        }

        public void SetCard(Card card)
        {
            if (card == null) return;

            SetCard(card.CardData, card.VariantData);

            SetTMPValue(attack, card.GetAttack());
            if (!card.CardData.IsLocation() && !card.CardData.IsTitan())
                SetTMPValue(hp, card.GetHP());
            else if (hp != null) hp.gameObject.SetActive(false);

            SetTMPValue(range, card.GetRange());
            SetTMPValue(move, card.GetMove());
            SetTMPValue(armor, card.GetArmor());
            SetTMPValue(speed, card.GetSpeed());
            SetTMPValue(power, card.GetPower());

            if (energyBar != null && card.manas != null)
                energyBar.SetCardManaValues(card.CardData.manas, card.CardData.IsDynamicManaCost());

            foreach (TraitUI stat in stats) stat.SetCard(card);
        }

        public void SetCard(CardData card, VariantData variant)
        {
            if (card == null) return;
            this.card = card;
            this.variant = variant;

            SetSpriteOnRenderer(cardRenderer, card.GetFullArt(variant), defaultCardSprite);
            if (frameRenderer != null)
            {
                if (variant != null && variant.frame != null)
                {
                    SetSpriteOnRenderer(frameRenderer, variant.frame, defaultFrameSprite);
                }
                else
                {
                    // No foil frame: hide or make transparent
                    frameRenderer.enabled = false;
                }
            }

            SetSpriteOnRenderer(borderRenderer, card.GetBorderArt(variant), defaultBorderSprite);
            SetSpriteOnRenderer(themeRenderer, card.GetThemeArt(variant), defaultThemeSprite);
            SetSpriteOnRenderer(teamRenderer, card.team != null ? card.team.icon : null, defaultTeamSprite);
            SetSpriteOnRenderer(rarityRenderer, card.rarity != null ? card.rarity.icon : null, defaultRaritySprite);
            SetSpriteOnRenderer(colorRenderer, card.color != null ? card.color.icon : null, defaultColorSprite);
            
            if (card_title != null)
                card_title.text = card.GetTitle().ToUpper();
            if (card_text != null)
                card_text.text = card.GetText();

            ToggleStat(attackRenderer, attack, card.IsCharacter());
            ToggleStat(hpRenderer, hp, card.IsBoardCard() || card.IsEquipment());
            ToggleStat(moveRenderer, move, card.move > 1);
            ToggleStat(rangeRenderer, range, card.range > 1);
            ToggleStat(armorRenderer, armor, card.armor > 0);
            ToggleStat(speedRenderer, speed, card.speed > 1);
            ToggleStat(powerRenderer, power, card.power > 0);

            foreach (TraitUI stat in stats) stat.SetCard(card);

            if (!gameObject.activeSelf)
                gameObject.SetActive(true);
        }
        void SetSpriteOnRenderer(MeshRenderer renderer, Sprite sprite, Sprite fallback)
        {
            if (renderer == null) return;

            Sprite finalSprite = sprite != null ? sprite : fallback;

            if (finalSprite != null)
            {
                Material mat = new Material(baseMaterial);
                mat.mainTexture = finalSprite.texture;
                renderer.material = mat;
                renderer.enabled = true;
            }
            else
            {
                renderer.enabled = false;
            }
        }


        private void SetRendererOpacity(MeshRenderer renderer, float alpha)
        {
            if (renderer == null || renderer.material == null) return;

            Color color = renderer.material.color;
            color.a = alpha;
            renderer.material.color = color;
        }
        public static Material SpriteToMaterial(Sprite sprite, Material baseMat)
        {
            if (sprite == null || baseMat == null)
                return null;

            Material mat = new Material(baseMat);
            mat.mainTexture = sprite.texture;
            return mat;
        }
        void SetTMPValue(TMP_Text textField, int value)
        {
            if (textField != null) textField.text = value.ToString();
        }

        void ToggleStat(MeshRenderer iconRenderer, TMP_Text text, bool enabled)
        {
            if (iconRenderer != null) iconRenderer.enabled = enabled;
            if (text != null) text.enabled = enabled;
        }

        private void SetStatVisibility(bool visible)
        {
            if (attackRenderer != null) attackRenderer.enabled = visible;
            if (armorRenderer != null) armorRenderer.enabled = visible;
            if (hpRenderer != null) hpRenderer.enabled = visible;
            if (rangeRenderer != null) rangeRenderer.enabled = visible;
            if (speedRenderer != null) speedRenderer.enabled = visible;
            if (moveRenderer != null) moveRenderer.enabled = visible;
            if (powerRenderer != null) powerRenderer.enabled = visible;

            if (attack != null) attack.enabled = visible;
            if (hp != null) hp.enabled = visible;
            if (range != null) range.enabled = visible;
            if (move != null) move.enabled = visible;
            if (armor != null) armor.enabled = visible;
            if (speed != null) speed.enabled = visible;
            if (power != null) power.enabled = visible;
            if (cost != null) cost.enabled = visible;
        }
        public void SetOpacity(float opacity)
        {
            foreach (MeshRenderer mr in new[] { cardRenderer, frameRenderer, borderRenderer, teamRenderer, rarityRenderer, colorRenderer,
                attackRenderer, hpRenderer, armorRenderer, rangeRenderer, moveRenderer, speedRenderer, powerRenderer, themeRenderer })
            {
                if (mr != null && mr.material.HasProperty("_Color"))
                {
                    Color c = mr.material.color;
                    c.a = opacity;
                    mr.material.color = c;
                }
            }

            foreach (TMP_Text t in new[] { attack, hp, range, move, speed, power, armor, cost, card_title, card_text })
            {
                if (t != null)
                {
                    Color c = t.color;
                    c.a = opacity;
                    t.color = c;
                }
            }
        }


        public void SetHP(int hp_value)
        {
            if (hp != null)
                hp.text = hp_value.ToString();
        }

        public void SetMaterial(Material mat)
        {
            if (cardRenderer != null)
                cardRenderer.material = mat;
            if (frameRenderer != null)
                frameRenderer.material = mat;
            if (teamRenderer != null)
                teamRenderer.material = mat;
            if (rarityRenderer != null)
                rarityRenderer.material = mat;
            if (attackRenderer != null)
                attackRenderer.material = mat;
            if (hpRenderer != null)
                hpRenderer.material = mat;
            if (armorRenderer != null)
                armorRenderer.material = mat;
            if (rangeRenderer != null)
                rangeRenderer.material = mat;
            if (moveRenderer != null)
                moveRenderer.material = mat;
            if (energyBar != null)
                energyBar.SetMat(mat);
            if (attack != null)
                attack.material = mat;
            if (hp != null)
                hp.material = mat;
            if (range != null)
                range.material = mat;
            if (move != null)
                move.material = mat;
            if (speed != null)
                speed.material = mat;
            if (power != null)
                power.material = mat;
            if (armor != null)
                armor.material = mat;
        }

        public void Hide()
        {
            if (gameObject.activeSelf)
                gameObject.SetActive(false);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
                onClick?.Invoke(this);
            if (eventData.button == PointerEventData.InputButton.Right)
                onClickRight?.Invoke(this);
        }

        public void OnPointerEnter(PointerEventData eventData) => SetStatVisibility(true);
        public void OnPointerExit(PointerEventData eventData) => SetStatVisibility(false);
        public CardData GetCard() => card;
        public VariantData GetVariant() => variant;
        void Update()
        {
        }
    }
}
