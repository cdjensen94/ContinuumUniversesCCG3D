using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TcgEngine
{
    /// <summary>
    /// Condition that checks the type, team and traits of a card
    /// </summary>
	/// 

    [CreateAssetMenu(fileName = "condition", menuName = "TcgEngine/Condition/CardClass", order = 10)]
	public class ConditionEntityClass : ConditionData
	{
		[Header("Card stat is")]
		EntityClassData entityclass;
		public ConditionOperatorInt oper;
		public int value;

		public override bool IsTargetConditionMet(Game data, AbilityData ability, Card caster, Card target)
		{
			return CompareInt(target.GetTraitValue(entityclass.id), oper, value);
		}

		public override bool IsTargetConditionMet(Game data, AbilityData ability, Card caster, Player target)
		{
			return CompareInt(target.GetTraitValue(entityclass.id), oper, value);
		}
	} 
}