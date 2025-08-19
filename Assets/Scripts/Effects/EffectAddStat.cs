using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TcgEngine.Gameplay;

namespace TcgEngine
{
    /// <summary>
    /// Effect that adds or removes basic card/player stats such as hp, attack, mana
    /// </summary>

    [CreateAssetMenu(fileName = "effect", menuName = "TcgEngine/Effect/AddStat", order = 10)]
    public class EffectAddStat : EffectData
    {
        public EffectStatType type;
		public ManaData mana_data;

		public override void DoEffect(GameLogic logic, AbilityData ability, Card caster, Player target)
        {
            if (type == EffectStatType.HP)
            {
                target.hp += ability.value;
                target.hp_max += ability.value;
            }

            if (type == EffectStatType.Mana)
            {
				target.AddManaMax(mana_data, ability.value);

			}
        }

        public override void DoEffect(GameLogic logic, AbilityData ability, Card caster, Card target)
        {
            if (type == EffectStatType.Attack)
                target.attack += ability.value;
            if (type == EffectStatType.HP)
                target.hp += ability.value;
            if (type == EffectStatType.Mana)
				target.AddMana(mana_data, ability.value);
			if (type == EffectStatType.Speed)
				target.speed += ability.value;
            if (type == EffectStatType.Range)
				target.range += ability.value;
            if (type == EffectStatType.Power)
				target.power += ability.value;
			if (type == EffectStatType.Move)
				target.move += ability.value;
		}

        public override void DoOngoingEffect(GameLogic logic, AbilityData ability, Card caster, Card target)
        {
            if (type == EffectStatType.Attack)
                target.attack_ongoing += ability.value;
            if (type == EffectStatType.HP)
                target.hp_ongoing += ability.value;
            if (type == EffectStatType.Mana)
				target.AddOngoingMana(mana_data, ability.value);
			if (type == EffectStatType.Speed)
				target.speed_ongoing += ability.value;
			if (type == EffectStatType.Range)
				target.range_ongoing += ability.value;
			if (type == EffectStatType.Power)
				target.power_ongoing += ability.value;
            if (type == EffectStatType.Move)
				target.move_ongoing += ability.value;
            if (type == EffectStatType.Armor)
                target.armor_ongoing += ability.value;
		}

    }

    public enum EffectStatType
    {
        None = 0,
        Attack = 10,
        HP = 20,
        Mana = 30,
        Speed = 40,
		Range = 50,
		Power = 60,
        Move = 70,
        Armor = 80
	}
}