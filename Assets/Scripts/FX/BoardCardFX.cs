using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TcgEngine.Client;

namespace TcgEngine.FX
{
    /// <summary>
    /// Handles all FX and animations related to a board card.
    /// </summary>
    public class BoardCardFX : MonoBehaviour
    {
        [Header("Materials & Properties")]
        public Material killMat;
        public string killMatFadeProp = "noise_fade";

        private BoardCard bcard;
        private ParticleSystem exhaustedFx;
        private readonly Dictionary<StatusType, GameObject> statusFx = new();

        private void Awake()
        {
            bcard = GetComponent<BoardCard>();
            bcard.onKill += OnKill;
        }

        private void OnEnable()
        {
            var client = GameClient.Get();
            client.onCardMoved += OnMove;
            client.onCardPlayed += OnPlayed;
            client.onAttackStart += OnAttack;
            client.onAttackPlayerStart += OnAttackPlayer;
            client.onAbilityStart += OnAbilityStart;
            client.onAbilityTargetCard += OnAbilityEffect;
            client.onAbilityEnd += OnAbilityAfter;

            OnSpawn();
        }

        private void OnDisable()
        {
            var client = GameClient.Get();
            client.onCardMoved -= OnMove;
            client.onCardPlayed -= OnPlayed;
            client.onAttackStart -= OnAttack;
            client.onAttackPlayerStart -= OnAttackPlayer;
            client.onAbilityStart -= OnAbilityStart;
            client.onAbilityTargetCard -= OnAbilityEffect;
            client.onAbilityEnd -= OnAbilityAfter;
        }

        private void Update()
        {
            if (!GameClient.Get().IsReady()) return;

            UpdateStatusFx();
            UpdateExhaustedFx();
        }

        #region Spawn / Kill

        private void OnSpawn()
        {
            var cd = bcard.GetCardData();
            PlayFxAndAudio(cd.spawn_fx, cd.spawn_audio, "card_spawn");
            SetupDissolve();
            SetupExhaustedFx();
            DelayIdleFx(cd.idle_fx);
        }

        private void OnKill()
        {
            StartCoroutine(KillRoutine());
        }

        #endregion

        #region FX Helpers

        private void PlayFxAndAudio(GameObject fxPrefab, AudioClip clip, string sfxName)
        {
            if (fxPrefab != null)
                FXTool.DoFX(fxPrefab, transform.position);
            if (clip != null)
                AudioTool.Get().PlaySFX(sfxName, clip);
        }

        private void SetupDissolve()
        {
            if (!GameTool.IsURP()) return;

            MeshRenderer renderer = bcard.artRenderer;
            renderer.material = new Material(killMat);
            SetFade(renderer, 0f);
            FadeMaterial(renderer, 1f, 0.5f);
        }

        private IEnumerator KillRoutine()
        {
            yield return new WaitForSeconds(0.5f);

            var cd = bcard.GetCardData();
            PlayFxAndAudio(cd.death_fx ?? AssetData.Get().card_destroy_fx,
                           cd.death_audio ?? AssetData.Get().card_destroy_audio,
                           "card_destroy");

            if (GameTool.IsURP())
                FadeMaterial(bcard.artRenderer, 0f, 0.5f);
        }


        private void SetupExhaustedFx()
        {
            var prefab = AssetData.Get().card_exhausted_fx;
            if (prefab != null)
            {
                var go = Instantiate(prefab, transform);
                go.transform.localPosition = Vector3.zero;
                exhaustedFx = go.GetComponent<ParticleSystem>();
            }
        }

        private void DelayIdleFx(GameObject idleFxPrefab)
        {
            TimeTool.WaitFor(1f, () =>
            {
                if (idleFxPrefab != null)
                    Instantiate(idleFxPrefab, transform).transform.localPosition = Vector3.zero;
            });
        }

        private void SetFade(MeshRenderer renderer, float val)
        {
            if (renderer?.material != null)
            {
                renderer.material = new Material(killMat);
                renderer.material.SetFloat(killMatFadeProp, val);
            }
        }

        private void FadeMaterial(MeshRenderer renderer, float val, float duration)
        {
            if (renderer?.material == null) return;
            AnimMatFX anim = AnimMatFX.Create(renderer.gameObject, renderer.material);
            anim.SetFloat(killMatFadeProp, val, duration);
        }

        #endregion

        #region Status & Exhaustion

        private void UpdateStatusFx()
        {
            var card = bcard.GetCard();

            // Add missing status FX
            foreach (var st in card.GetAllStatus())
            {
                var sd = StatusData.Get(st.type);
                if (sd != null && sd.status_fx != null && !statusFx.ContainsKey(st.type))
                {
                    var go = Instantiate(sd.status_fx, transform).SetPositionLocalZero();
                    statusFx[st.type] = go;
                }
            }

            // Remove cleared status FX
            var toRemove = new List<StatusType>();
            foreach (var kvp in statusFx)
            {
                if (!card.HasStatus(kvp.Key))
                {
                    Destroy(kvp.Value);
                    toRemove.Add(kvp.Key);
                }
            }
            foreach (var st in toRemove)
                statusFx.Remove(st);
        }

        private void UpdateExhaustedFx()
        {
            var card = bcard.GetCard();
            if (exhaustedFx == null) return;

            if (card.exhausted && !exhaustedFx.isPlaying)
                exhaustedFx.Play();
            else if (!card.exhausted && exhaustedFx.isPlaying)
                exhaustedFx.Stop();
        }

        #endregion

        #region Event Hooks

        private void OnMove(Card card, Slot slot) =>
            AudioTool.Get().PlaySFX("card_move", AssetData.Get().card_move_audio);

        private void OnPlayed(Card played, Slot slot)
        {
            var board = bcard.GetCard();
            if (board?.equipped_uids == null) return;

            foreach (var equipUid in board.equipped_uids.Values)
                if (played.uid == equipUid)
                    TriggerEquipFx(GameClient.Get().GetGameData().GetCard(equipUid));
        }

        private void TriggerEquipFx(Card equip) =>
            PlayFxAndAudio(equip.CardData.spawn_fx, equip.CardData.spawn_audio, "equip_spawn");

        private void OnAttack(Card atk, Card tgt)
        {
            var self = bcard.GetCard();
            if (atk.uid == self.uid)
                HandleAttackSequence(tgt);

            if (tgt.uid == self.uid)
                HandleTargetDamageEffect(atk, tgt);
        }

        private void OnAttackPlayer(Card atk, Player p)
        {
            if (atk.uid != bcard.GetCardUID()) return;

            bool other = p.player_id != GameClient.Get().GetPlayerID();
            var zone = BoardSlotPlayer.Get(other);
            ChargeSequence(zone.gameObject);

            int dmg = bcard.GetCard().GetAttack();
            DamageZoneFx(zone.transform, dmg);
            AudioTool.Get().PlaySFX("card_attack", bcard.GetCardData().attack_audio);

            TriggerEquipmentAttackFx();
        }

        private void OnAbilityStart(AbilityData ab, Card caster)
        {
            if (caster.uid == bcard.GetCardUID())
                FXTool.DoSnapFX(ab.caster_fx, transform);
        }

        private void OnAbilityEffect(AbilityData ab, Card caster, Card tgt)
        {
            if (tgt.uid == bcard.GetCardUID())
            {
                FXTool.DoSnapFX(ab.target_fx, transform);
                FXTool.DoProjectileFX(ab.projectile_fx, GetFxSource(caster), transform, ab.GetDamage());
            }
            if (caster.uid == bcard.GetCardUID() && ab.charge_target && caster.CardData.IsBoardCard())
                if (BoardCard.Get(tgt.uid) is { } targetCard)
                    ChargeSequence(targetCard.gameObject);
        }

        private void OnAbilityAfter(AbilityData ab, Card caster) { /* placeholder for after-ability logic */ }

        #endregion

        #region Attack & Charge Helpers

        private void HandleAttackSequence(Card target)
        {
            if (BoardCard.Get(target.uid) is BoardCard tgtCard)
            {
                ChargeSequence(tgtCard.gameObject);
                DamageFxSequence(target, bcard.GetCard(), transform);
                PlayFxAndAudio(bcard.GetCardData().attack_fx ?? AssetData.Get().card_attack_fx,
                               bcard.GetCardData().attack_audio ?? AssetData.Get().card_attack_audio,
                               "card_attack");
                TriggerEquipmentAttackFx();
            }
        }

        private void TriggerEquipmentAttackFx()
        {
            foreach (var eq in bcard.GetAllEquippedItems())
                PlayFxAndAudio(eq.CardData.attack_fx, eq.CardData.attack_audio, "equip_attack");
        }

        private void HandleTargetDamageEffect(Card atk, Card tgt) =>
            DamageFxSequence(atk, tgt, transform);

        private void DamageFxSequence(Card atk, Card tgt, Transform targetTr, float delay = 0.5f)
        {
            if (!tgt.HasStatus(StatusType.Invincibility))
            {
                int dmg = Mathf.Max(atk.GetAttack() - tgt.GetStatusValue(StatusType.Armor), 0);
                DelayAndRun(delay, () =>
                    FXTool.DoFX(AssetData.Get().damage_fx, targetTr.position)
                          .GetComponent<DamageFX>()
                          .SetValue(dmg));
            }
        }

        private void DamageZoneFx(Transform zoneTr, int value) =>
            DelayAndRun(0.5f, () =>
                FXTool.DoFX(AssetData.Get().damage_fx, zoneTr.position)
                      .GetComponent<DamageFX>()
                      .SetValue(value));
        private void ChargeSequence(GameObject target)
        {
            if (target == null || bcard == null || bcard.artRenderer == null || bcard.artRenderer.material == null)
                return;

            int originalRenderQueue = bcard.artRenderer.material.renderQueue;

            Vector3 startPosition = transform.position;
            Vector3 direction = (target.transform.position - startPosition).normalized;
            Vector3 windUpPosition = startPosition - direction * 0.5f;
            Vector3 impactPosition = target.transform.position;


            AnimFX anim = AnimFX.Create(gameObject);
            anim.MoveTo(windUpPosition, 0.3f);
            anim.MoveTo(impactPosition, 0.1f);
            anim.MoveTo(startPosition, 0.3f);
        }



        #endregion

        #region Utility

        private void DelayAndRun(float delay, System.Action act) =>
            TimeTool.WaitFor(delay, act);

        private Transform GetFxSource(Card caster)
        {
            return caster.CardData.IsBoardCard()
                ? BoardCard.Get(caster.uid)?.transform
                : BoardSlotPlayer.Get(caster.player_id)?.transform;
        }

        #endregion
    }

    static class GameObjectExtensions
    {
        public static GameObject SetPositionLocalZero(this GameObject go)
        {
            go.transform.localPosition = Vector3.zero;
            return go;
        }
    }
}
