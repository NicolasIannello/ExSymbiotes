using System;
using System.Collections.Generic;
using ExSymbiotes.Utils;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace ExSymbiotes
{
    public class JobGiver_GetSymbiosisNutrients : ThinkNode_JobGiver
    {
        public override float GetPriority(Pawn pawn)
        {
            return SymbioteUtility.HasSymbiosis(pawn, false) == null ? 0.0f : 9.1f;
        }
        
        protected override Job TryGiveJob(Pawn pawn)
        {
            HediffComp_Symbiosis comp = SymbioteUtility.HasSymbiosis(pawn, false)?.TryGetComp<HediffComp_Symbiosis>();
            if (comp == null)
                return (Job)null;
            if (!comp.AutoEat && !comp.AutoEatChocolate)
                return (Job)null;
            
            bool search = true;
            int nutrients = comp.EnergyMax - comp.Energy;
            if (comp.AutoEatChocolate && nutrients > 0 && nutrients < 10)
            {
                Thing chocolate = this.GetChocolate(pawn);
                search = false;
                if (chocolate != null)
                {
                    int b = Mathf.FloorToInt(nutrients / 4f);
                    Job job = JobMaker.MakeJob(JobDefOf.Ingest, (LocalTargetInfo)chocolate);
                    job.count = Mathf.Max(1, Mathf.Min(chocolate.stackCount, b));
                    job.ingestTotalCount = true;
                    return job;
                }
            }
            if (nutrients > 0)
            {
                if (comp.AutoEat){
                    Thing corpse = this.GetCorpse(pawn);
                    if (corpse != null)
                    {
                        Job job = JobMaker.MakeJob(JobDefOf.Ingest, (LocalTargetInfo)corpse);
                        job.count = 1;
                        job.ingestTotalCount = false;
                        return job;
                    }
                }
                if (comp.AutoEatChocolate && search)
                {
                    Thing chocolate = this.GetChocolate(pawn);
                    if (chocolate != null)
                    {
                        int b = Mathf.FloorToInt(nutrients / 4f);
                        Job job = JobMaker.MakeJob(JobDefOf.Ingest, (LocalTargetInfo)chocolate);
                        job.count = Mathf.Max(1, Mathf.Min(chocolate.stackCount, b));
                        job.ingestTotalCount = true;
                        return job;
                    }
                }
            }

            return (Job)null;
        }

        private Thing GetChocolate(Pawn pawn)
        {
            return GenClosest.ClosestThing_Global_Reachable(pawn.Position, pawn.Map, (IEnumerable<Thing>)pawn.Map.listerThings.ThingsOfDef(ThingDefOf.Chocolate), PathEndMode.OnCell, TraverseParms.For(pawn),
                validator: (Predicate<Thing>)(t => pawn.CanReserve((LocalTargetInfo)t) && !t.IsForbidden(pawn)));
        }

        private Thing GetCorpse(Pawn pawn)
        {
            return GenClosest.ClosestThing_Global_Reachable(pawn.Position, pawn.Map, (IEnumerable<Thing>)pawn.Map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse), PathEndMode.OnCell, TraverseParms.For(pawn),
                validator: (Predicate<Thing>)(t => pawn.CanReserve((LocalTargetInfo)t) && !t.IsForbidden(pawn) && ((Corpse)t).IngestibleNow && ((Corpse)t).InnerPawn.health.hediffSet.GetBrain()!=null));
        }
    }
}