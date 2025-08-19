using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TcgEngine.Gameplay;

namespace TcgEngine
{
    //Sends the target card to a pile of your choice (deck/discard/hand)
    //Dont use to send to board since it needs a slot, use EffectPlay instead to send to board
    //Also dont send to discard from the board because it wont trigger OnKill effects, use EffectDestroy instead

    [CreateAssetMenu(fileName = "effect", menuName = "TcgEngine/Effect/SendPile", order = 10)]
    public class EffectSendPile : EffectData
    {
        public PileType pile;

        public override void DoEffect(GameLogic logic, AbilityData ability, Card caster, Card target)
        {
            Game data = logic.GetGameData();
            Player player = data.GetPlayer(target.player_id);

            if (pile == PileType.Deck)
            {
                player.RemoveCardFromAllGroups(target);
                player.cards_deck.Add(target);
                target.Clear();
            }

            if (pile == PileType.Hand)
            {
                player.RemoveCardFromAllGroups(target);
                player.cards_hand.Add(target);
                target.Clear();
            }

            if (pile == PileType.Discard)
            {
                player.RemoveCardFromAllGroups(target);
                player.cards_discard.Add(target);
                target.Clear();
            }

            if (pile == PileType.Banish)
            {
                player.RemoveCardFromAllGroups(target);
                player.cards_banish.Add(target);
                target.Clear();
            }

            if (pile == PileType.Oblivion)
            {
                player.RemoveCardFromAllGroups(target);
                player.cards_oblivion.Add(target);
                target.Clear();
            }

            if (pile == PileType.Temp)
            {
                player.RemoveCardFromAllGroups(target);
                player.cards_temp.Add(target);
                target.Clear();
            }
        }
    }

    public enum PileType
    {
        None = 0,
        Board = 10,
        Frontline = 11,
        Support = 12,
        Command = 13,
        Hand = 20,
        Deck = 30,
        Discard = 40,
        Banish = 41,
        Oblivion = 42,
        Secret = 50,
        Limbo = 51,
        Equipped = 60,
        Modified = 61,
        Overhauled = 62,
        Temp = 90,

    }
    public enum PileTypeBoard
    {
        None = 0,
        Board = 10,
        Frontline = 11,
        Support = 12,
        Command = 13,
    }
    public enum Lanes
    {
        None = 0,
        Left = 5,
        Middle = 10,
        Right = 15,
    }

}
