using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TcgEngine.Gameplay;
namespace TcgEngine
{
	[CreateAssetMenu(fileName = "condition", menuName = "TcgEngine/Condition/CardWithinRange", order = 12)]
	public class ConditionWithinRange : ConditionData
	{
		public ConditionOperatorBool oper;

		public override bool IsTargetConditionMet(Game data, AbilityData ability, Card caster, Card target)
		{
			return CompareBool(IsWithinRange(caster, target), oper);
		}

		private bool IsWithinRange(Card caster, Card target)
		{
			int caster_x = caster.slot.x;
			int caster_y = caster.slot.y;
			int target_x = target.slot.x;
			int target_y = target.slot.y;

			int distance = Mathf.Abs(caster_x - target_x) + Mathf.Abs(caster_y - target_y);

			if (caster == null || target == null)
				return false;

			if (distance <= caster.range)
				return true;
			return false;
		}
	}
}