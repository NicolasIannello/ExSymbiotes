using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace ExSymbiotes
{
    public class DamageWorker_SymbioticWhip : DamageWorker
    {
        public override DamageWorker.DamageResult Apply(DamageInfo dinfo, Thing victim)
        {
            DamageWorker.DamageResult damageResult = base.Apply(dinfo, victim);
            if (victim is Pawn pawn)
            {
                pawn.stances.stunner.StunFor((int)dinfo.Def.constantStunDurationTicks, dinfo.Instigator, showMote:false);
                IntVec3 pos = pawn.Position;
                SoundDefOf.MeleeHit_Unarmed.PlayOneShot((SoundInfo) (Thing) pawn);
                PawnFlyer flyer = null;
                if(pawn.BodySize>3.5f)
                    Messages.Message((string)"ExSymbiotes.AbilityWhip".Translate(pawn.LabelShort, dinfo.Instigator.LabelShort), (LookTargets)pawn, MessageTypeDefOf.NegativeEvent);
                else
                {
                    flyer = PawnFlyer.MakeFlyer(ThingDefOf.PawnFlyer_Stun, pawn, dinfo.Instigator.Position, null, SoundDefOf.MeleeHit_Unarmed, overrideStartVec: (pos.ToVector3() + new Vector3(0.0f, 0.0f, -1f)));
                    GenSpawn.Spawn(flyer, pos, dinfo.Instigator.Map);
                }
                if (pawn.stances.stunner != null)
                {
                    float totalTicks = (float)dinfo.Def.constantStunDurationTicks;
                    if (flyer != null)
                    {
                        float distance = dinfo.Instigator.Position.DistanceTo(pawn.Position);
                        float flightSpeed = flyer.def.pawnFlyer.flightSpeed;
                        float flightDurationMin = flyer.def.pawnFlyer.flightDurationMin; 
                        totalTicks = Mathf.CeilToInt(Mathf.Max(flightDurationMin * 60f, distance / flightSpeed * 60f)) + (float)dinfo.Def.constantStunDurationTicks;
                    }
                    float scale = pawn.BodySize > 3 ? pawn.BodySize / 2 : pawn.BodySize;
                    MoteMaker.MakeAttachedOverlay(pawn, ExSymbiotesDefOf.ExSymbiotes_Mote_HarbingerTreeRoots, Vector3.zero, scale, totalTicks / 60f);
                    damageResult.stunned = true;
                }
            }
            return damageResult;
        }
    }

    public class DamageWorker_SymbioticEntangle : DamageWorker
    {
        public override DamageWorker.DamageResult Apply(DamageInfo dinfo, Thing victim)
        {
            DamageWorker.DamageResult damageResult = base.Apply(dinfo, victim);
            if (victim is Pawn pawn)
            {
                pawn.stances.stunner.StunFor((int)dinfo.Def.constantStunDurationTicks, dinfo.Instigator, showMote: false);
                IntVec3 pos = pawn.Position;
                SoundDefOf.MeleeHit_Unarmed.PlayOneShot((SoundInfo)(Thing)pawn);
                if (pawn.stances.stunner != null)
                {
                    float scale = pawn.BodySize > 3 ? pawn.BodySize / 2 : pawn.BodySize;
                    MoteMaker.MakeAttachedOverlay(pawn, ExSymbiotesDefOf.ExSymbiotes_Mote_HarbingerTreeRoots, Vector3.zero, scale, (int)dinfo.Def.constantStunDurationTicks / 60f);
                    damageResult.stunned = true;
                }
                Job job = JobMaker.MakeJob(ExSymbiotesDefOf.ExSymbiotes_SymbioticEntangle, pawn);
                ((Pawn)dinfo.Instigator).jobs.EndCurrentJob(JobCondition.InterruptForced, false);
                ((Pawn)dinfo.Instigator).jobs.StartJob(job);
            }
            return damageResult;
        }
    }
}