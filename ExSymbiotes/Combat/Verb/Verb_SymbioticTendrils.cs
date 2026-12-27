using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace ExSymbiotes
{
    public class Verb_SymbioticTendrils : Verb
    {
        private const float MeleeDamageRandomFactorMin = 0.8f;
        private const float MeleeDamageRandomFactorMax = 1.2f;

        protected override bool TryCastShot()
        {
            Pawn casterPawn = this.CasterPawn;
            if (!casterPawn.Spawned || casterPawn.Downed)
                return false;
            Thing thing = this.currentTarget.Thing;
            if (!this.CanHitTarget((LocalTargetInfo)thing))
                Log.Warning($"{casterPawn?.ToString()} meleed {thing?.ToString()} from out of melee position.");
            casterPawn.rotationTracker.Face(thing.DrawPos);
            Pawn targetPawn = null;
            if (thing is Pawn pawn && !pawn.Dead && (casterPawn.MentalStateDef != MentalStateDefOf.SocialFighting || pawn.MentalStateDef != MentalStateDefOf.SocialFighting) && (casterPawn.story == null || !casterPawn.story.traits.DisableHostilityFrom(pawn)))
            {
                targetPawn = pawn;
                pawn.mindState.meleeThreat = casterPawn;
                pawn.mindState.lastMeleeThreatHarmTick = Find.TickManager.TicksGame;
            }
            Map map = thing.Map;
            Vector3 drawPos = thing.DrawPos;
            SoundDef soundDef;
            bool flag;
            if (Rand.Chance(this.GetNonMissChance((LocalTargetInfo)thing)))
            {
                if (!Rand.Chance(this.GetDodgeChance((LocalTargetInfo)thing)))
                {
                    soundDef = thing.def.category != ThingCategory.Building ? this.SoundHitPawn() : this.SoundHitBuilding();
                    if (this.verbProps.impactMote != null)
                        MoteMaker.MakeStaticMote(drawPos, map, this.verbProps.impactMote);
                    if (this.verbProps.impactFleck != null)
                        FleckMaker.Static(drawPos, map, this.verbProps.impactFleck);
                    BattleLogEntry_MeleeCombat combatLog = this.CreateCombatLog((Func<ManeuverDef, RulePackDef>)(maneuver => maneuver.combatLogRulesHit), true);
                    flag = true;
                    DamageWorker.DamageResult target = this.ApplyMeleeDamageToTarget(this.currentTarget);
                    if (targetPawn != null && (double)target.totalDamageDealt > 0.0)
                        ApplyMeleeSlaveSuppression(targetPawn, target.totalDamageDealt);
                    if (target.stunned && target.parts.NullOrEmpty<BodyPartRecord>())
                        Find.BattleLog.RemoveEntry((LogEntry)combatLog);
                    else
                    {
                        target.AssociateWithLog((LogEntry_DamageResult)combatLog);
                        if (target.deflected /*&& combatLog != null && this.maneuver != null*/)
                        {
                            combatLog.RuleDef = this.maneuver.combatLogRulesDeflect;
                            combatLog.alwaysShowInCompact = false;
                        }
                    }
                }
                else
                {
                    flag = false;
                    soundDef = this.SoundDodge(thing);
                    MoteMaker.ThrowText(drawPos, map, (string)"TextMote_Dodge".Translate(), 1.9f);
                    this.CreateCombatLog((Func<ManeuverDef, RulePackDef>)(maneuver => maneuver.combatLogRulesDodge), false);
                }
            }
            else
            {
                flag = false;
                soundDef = this.SoundMiss();
                this.CreateCombatLog((Func<ManeuverDef, RulePackDef>)(maneuver => maneuver.combatLogRulesMiss), false);
            }
            if (soundDef != null)
                soundDef.PlayOneShot((SoundInfo)new TargetInfo(thing.Position, map));
            if (casterPawn.Spawned)
                casterPawn.Drawer.Notify_MeleeAttackOn(thing);
            if (targetPawn != null && !targetPawn.Dead && targetPawn.Spawned)
                targetPawn.stances.stagger.StaggerFor(95);
            if (casterPawn.Spawned)
                casterPawn.rotationTracker.FaceCell(thing.Position);
            if (casterPawn.caller != null)
                casterPawn.caller.Notify_DidMeleeAttack();
            return flag;
        }

        public BattleLogEntry_MeleeCombat CreateCombatLog(Func<ManeuverDef, RulePackDef> rulePackGetter, bool alwaysShow)
        {
            if (this.maneuver == null)
                return (BattleLogEntry_MeleeCombat)null;
            if (this.tool == null)
                return (BattleLogEntry_MeleeCombat)null;
            BattleLogEntry_MeleeCombat entry = new BattleLogEntry_MeleeCombat(rulePackGetter(this.maneuver), alwaysShow,
                this.CasterPawn, this.currentTarget.Thing, this.ImplementOwnerType,
                this.tool.labelUsedInLogging ? this.tool.label : "",
                this.EquipmentSource == null ? (ThingDef)null : this.EquipmentSource.def,
                this.HediffCompSource == null ? (HediffDef)null : this.HediffCompSource.Def, this.maneuver.logEntryDef);
            Find.BattleLog.Add((LogEntry)entry);
            return entry;
        }
        
        private float GetNonMissChance(LocalTargetInfo target)
        {
            if (this.surpriseAttack || this.IsTargetImmobile(target))
                return 1f;
            float statValue = this.CasterPawn.GetStatValue(StatDefOf.MeleeHitChance);
            if (ModsConfig.IdeologyActive && target.HasThing)
            {
                if (DarknessCombatUtility.IsOutdoorsAndLit(target.Thing))
                    statValue += this.caster.GetStatValue(StatDefOf.MeleeHitChanceOutdoorsLitOffset);
                else if (DarknessCombatUtility.IsOutdoorsAndDark(target.Thing))
                    statValue += this.caster.GetStatValue(StatDefOf.MeleeHitChanceOutdoorsDarkOffset);
                else if (DarknessCombatUtility.IsIndoorsAndDark(target.Thing))
                    statValue += this.caster.GetStatValue(StatDefOf.MeleeHitChanceIndoorsDarkOffset);
                else if (DarknessCombatUtility.IsIndoorsAndLit(target.Thing))
                    statValue += this.caster.GetStatValue(StatDefOf.MeleeHitChanceIndoorsLitOffset);
            }
            return statValue;
        }

        private float GetDodgeChance(LocalTargetInfo target)
        {
            if (this.surpriseAttack || this.IsTargetImmobile(target) || !(target.Thing is Pawn thing) || thing.stances.curStance is Stance_Busy curStance && curStance.verb != null && !curStance.verb.verbProps.IsMeleeAttack)
                return 0.0f;
            float statValue = thing.GetStatValue(StatDefOf.MeleeDodgeChance);
            if (ModsConfig.IdeologyActive)
            {
                if (DarknessCombatUtility.IsOutdoorsAndLit(target.Thing))
                    statValue += thing.GetStatValue(StatDefOf.MeleeDodgeChanceOutdoorsLitOffset);
                else if (DarknessCombatUtility.IsOutdoorsAndDark(target.Thing))
                    statValue += thing.GetStatValue(StatDefOf.MeleeDodgeChanceOutdoorsDarkOffset);
                else if (DarknessCombatUtility.IsIndoorsAndDark(target.Thing))
                    statValue += thing.GetStatValue(StatDefOf.MeleeDodgeChanceIndoorsDarkOffset);
                else if (DarknessCombatUtility.IsIndoorsAndLit(target.Thing))
                    statValue += thing.GetStatValue(StatDefOf.MeleeDodgeChanceIndoorsLitOffset);
            }
            return statValue;
        }

        private SoundDef SoundHitPawn()
        {
            if (this.EquipmentSource != null && !this.EquipmentSource.def.meleeHitSound.NullOrUndefined())
                return this.EquipmentSource.def.meleeHitSound;
            if (this.tool != null && !this.tool.soundMeleeHit.NullOrUndefined())
                return this.tool.soundMeleeHit;
            if (this.EquipmentSource != null && this.EquipmentSource.Stuff != null)
            {
                if (this.verbProps.meleeDamageDef.armorCategory == DamageArmorCategoryDefOf.Sharp)
                {
                    if (!this.EquipmentSource.Stuff.stuffProps.soundMeleeHitSharp.NullOrUndefined())
                        return this.EquipmentSource.Stuff.stuffProps.soundMeleeHitSharp;
                }
                else if (!this.EquipmentSource.Stuff.stuffProps.soundMeleeHitBlunt.NullOrUndefined())
                    return this.EquipmentSource.Stuff.stuffProps.soundMeleeHitBlunt;
            }
            return this.CasterPawn != null && !this.CasterPawn.def.race.soundMeleeHitPawn.NullOrUndefined() ? this.CasterPawn.def.race.soundMeleeHitPawn : SoundDefOf.Pawn_Melee_Punch_HitPawn;
        }

        private SoundDef SoundHitBuilding()
        {
            if (this.currentTarget.Thing is Building thing && !thing.def.building.soundMeleeHitOverride.NullOrUndefined())
                return thing.def.building.soundMeleeHitOverride;
            if (this.EquipmentSource != null && !this.EquipmentSource.def.meleeHitSound.NullOrUndefined())
                return this.EquipmentSource.def.meleeHitSound;
            if (this.tool != null && !this.tool.soundMeleeHit.NullOrUndefined())
                return this.tool.soundMeleeHit;
            if (this.EquipmentSource != null && this.EquipmentSource.Stuff != null)
            {
                if (this.verbProps.meleeDamageDef.armorCategory == DamageArmorCategoryDefOf.Sharp)
                {
                    if (!this.EquipmentSource.Stuff.stuffProps.soundMeleeHitSharp.NullOrUndefined())
                        return this.EquipmentSource.Stuff.stuffProps.soundMeleeHitSharp;
                }
                else if (!this.EquipmentSource.Stuff.stuffProps.soundMeleeHitBlunt.NullOrUndefined())
                    return this.EquipmentSource.Stuff.stuffProps.soundMeleeHitBlunt;
            }
            return this.CasterPawn != null && !this.CasterPawn.def.race.soundMeleeHitBuilding.NullOrUndefined() ? this.CasterPawn.def.race.soundMeleeHitBuilding : SoundDefOf.MeleeHit_Unarmed;
        }

        private void ApplyMeleeSlaveSuppression(Pawn targetPawn, float damageDealt)
        {
            if (!this.CanApplyMeleeSlaveSuppression(targetPawn))
                return;
            SlaveRebellionUtility.IncrementMeleeSuppression(this.CasterPawn, targetPawn, damageDealt);
        }

        private bool CanApplyMeleeSlaveSuppression(Pawn targetPawn)
        {
            return this.CasterPawn != null && this.CasterPawn.IsColonist && !this.CasterPawn.IsSlave && targetPawn != null && targetPawn.IsSlaveOfColony && targetPawn.health.capacities.CanBeAwake && !SlaveRebellionUtility.IsRebelling(targetPawn);
        }

        private SoundDef SoundMiss()
        {
            if (this.CasterPawn != null)
            {
                if (this.tool != null && !this.tool.soundMeleeMiss.NullOrUndefined())
                    return this.tool.soundMeleeMiss;
                if (!this.CasterPawn.def.race.soundMeleeMiss.NullOrUndefined())
                    return this.CasterPawn.def.race.soundMeleeMiss;
            }
            return SoundDefOf.Pawn_Melee_Punch_Miss;
        }

        private SoundDef SoundDodge(Thing target)
        {
            return target.def.race != null && target.def.race.soundMeleeDodge != null ? target.def.race.soundMeleeDodge : this.SoundMiss();
        }
        
        private bool IsTargetImmobile(LocalTargetInfo target)
        {
            Thing thing = target.Thing;
            Pawn p = thing as Pawn;
            return thing.def.category != ThingCategory.Pawn || p.Downed || p.GetPosture() != 0;
        }
        
        private IEnumerable<DamageInfo> DamageInfosToApply(LocalTargetInfo target)
        {
            float num = this.verbProps.meleeDamageBaseAmount;
            float armorPenetration1 = this.verbProps.meleeArmorPenetrationBase;
            DamageDef def = this.verbProps.meleeDamageDef;
            BodyPartGroupDef bodyPartGroupDef = (BodyPartGroupDef)null;
            HediffDef hediffDef = (HediffDef)null;
            QualityCategory qc = QualityCategory.Normal;
            float amount1 = Rand.Range(num * MeleeDamageRandomFactorMin, num * MeleeDamageRandomFactorMax);
            if (this.CasterIsPawn)
            {
                bodyPartGroupDef = this.verbProps.AdjustedLinkedBodyPartsGroup(this.tool);
                if ((double)amount1 >= 1.0)
                {
                    if (this.HediffCompSource != null)
                        hediffDef = this.HediffCompSource.Def;
                }
                else
                {
                    amount1 = 1f;
                    def = DamageDefOf.Blunt;
                }
            }
        
            ThingDef source;
            if (this.EquipmentSource != null)
            {
                source = this.EquipmentSource.def;
                this.EquipmentSource.TryGetQuality(out qc);
            }
            else
                source = this.CasterPawn.def;
        
            Vector3 direction = (target.Thing.Position - this.CasterPawn.Position).ToVector3();
            bool instigatorGuilty = !(this.CasterPawn is Pawn caster) || !caster.Drafted;
            DamageInfo damageInfo1 = new DamageInfo(def, amount1, armorPenetration1, instigator: this.CasterPawn, weapon: source ,instigatorGuilty: instigatorGuilty);
            damageInfo1.SetBodyRegion(depth: BodyPartDepth.Outside);
            damageInfo1.SetWeaponBodyPartGroup(bodyPartGroupDef);
            damageInfo1.SetWeaponHediff(hediffDef);
            damageInfo1.SetAngle(direction);
            damageInfo1.SetTool(this.tool);
            damageInfo1.SetWeaponQuality(qc);
            yield return damageInfo1;
            // if (this.tool != null && this.tool.extraMeleeDamages != null)
            // {
            //     foreach (ExtraDamage extraMeleeDamage in this.tool.extraMeleeDamages)
            //     {
            //         if (Rand.Chance(extraMeleeDamage.chance))
            //         {
            //             float amount2 = extraMeleeDamage.amount;
            //             float amount3 = Rand.Range(amount2 * MeleeDamageRandomFactorMin,
            //                 amount2 * MeleeDamageRandomFactorMax);
            //             DamageInfo damageInfo2 = new DamageInfo(extraMeleeDamage.def, amount3, extraMeleeDamage.AdjustedArmorPenetration((Verb)this, this.CasterPawn), instigator: this.CasterPawn, weapon: source);
            //             damageInfo2.SetBodyRegion(depth: BodyPartDepth.Outside);
            //             damageInfo2.SetWeaponBodyPartGroup(bodyPartGroupDef);
            //             damageInfo2.SetWeaponHediff(hediffDef);
            //             damageInfo2.SetAngle(direction);
            //             yield return damageInfo2;
            //         }
            //     }
            // }
        
            // if (this.surpriseAttack && (this.verbProps.surpriseAttack != null && !this.verbProps.surpriseAttack.extraMeleeDamages.NullOrEmpty<ExtraDamage>() || this.tool != null && this.tool.surpriseAttack != null && !this.tool.surpriseAttack.extraMeleeDamages.NullOrEmpty<ExtraDamage>()))
            // {
            //     IEnumerable<ExtraDamage> first = Enumerable.Empty<ExtraDamage>();
            //     if (this.verbProps.surpriseAttack != null && this.verbProps.surpriseAttack.extraMeleeDamages != null)
            //         first = first.Concat<ExtraDamage>(
            //             (IEnumerable<ExtraDamage>)this.verbProps.surpriseAttack.extraMeleeDamages);
            //     if (this.tool != null && this.tool.surpriseAttack != null &&
            //         !this.tool.surpriseAttack.extraMeleeDamages.NullOrEmpty<ExtraDamage>())
            //         first = first.Concat<ExtraDamage>(
            //             (IEnumerable<ExtraDamage>)this.tool.surpriseAttack.extraMeleeDamages);
            //     foreach (ExtraDamage extraDamage in first)
            //     {
            //         int amount4 = GenMath.RoundRandom(extraDamage.AdjustedDamageAmount((Verb)this, this.CasterPawn));
            //         float armorPenetration2 = extraDamage.AdjustedArmorPenetration((Verb)this, this.CasterPawn);
            //         DamageInfo damageInfo3 = new DamageInfo(extraDamage.def, (float)amount4, armorPenetration2, instigator: this.CasterPawn, weapon: source);
            //         damageInfo3.SetBodyRegion(depth: BodyPartDepth.Outside);
            //         damageInfo3.SetWeaponBodyPartGroup(bodyPartGroupDef);
            //         damageInfo3.SetWeaponHediff(hediffDef);
            //         damageInfo3.SetAngle(direction);
            //         yield return damageInfo3;
            //     }
            // }
        }

        protected DamageWorker.DamageResult ApplyMeleeDamageToTarget(LocalTargetInfo target)
        {
            DamageWorker.DamageResult target1 = new DamageWorker.DamageResult();
            foreach (DamageInfo dinfo in this.DamageInfosToApply(target))
            {
                if (!target.ThingDestroyed)
                    target1 = target.Thing.TakeDamage(dinfo);
                else
                    break;
            }
            return target1;
        }
    }
}