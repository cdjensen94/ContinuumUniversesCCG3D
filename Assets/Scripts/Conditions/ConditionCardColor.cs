using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TcgEngine
{
	/// <summary>
	/// Condition that checks the type, team and traits of a card
	/// </summary>

	[CreateAssetMenu(fileName = "condition", menuName = "TcgEngine/Condition/CardColor", order = 10)]
	public class ConditionCardColor: ConditionData
	{
		[Header("Card is of color")]
		public ColorData has_color;


		public ConditionOperatorBool oper;

		public override bool IsTargetConditionMet(Game data, AbilityData ability, Card caster, Card target)
		{
			return CompareBool(IsTrait(target), oper);
		}

		public override bool IsTargetConditionMet(Game data, AbilityData ability, Card caster, Player target)
		{
			return false; //Not a card
		}

		public override bool IsTargetConditionMet(Game data, AbilityData ability, Card caster, Slot target)
		{
			return false; //Not a card
		}

		public override bool IsTargetConditionMet(Game data, AbilityData ability, Card caster, CardData target)
		{
			bool is_color = target.GetColor() == has_color || has_color == null;
			return (is_color);
		}
		private bool IsTrait(Card card)
		{
			if (card == null || card.CardData == null)
				return false;

			bool is_color = card.CardData.GetColor() == has_color || has_color == null;
			return (is_color);
		}

	}
}