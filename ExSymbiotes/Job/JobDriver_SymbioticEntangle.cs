using System;
using System.Collections.Generic;
using ExSymbiotes.Utils;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace ExSymbiotes
{
    public class JobDriver_SymbioticEntangle : JobDriver
    {
        private const int DurationTicks = 300;
        private const int Extendticks = 120;
        private HediffComp_Symbiosis comp;
        private HediffComp_Symbiosis Comp
        {
            get
            {
                if (this.comp == null)
                    this.comp = SymbioteUtility.HasSymbiosis(this.pawn).TryGetComp<HediffComp_Symbiosis>();
                return this.comp;
            }
        }

        public override bool TryMakePreToilReservations(bool errorOnFailed) => true;

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.AddFinishAction((Action<JobCondition>)(jobCondition =>
            {
                if(this.TargetPawnA.stances.stunner.StunTicksLeft < Extendticks)
                    this.TargetPawnA.stances.stunner.StopStun();
                FleckMaker.ConnectingLine(this.pawn.DrawPos, this.TargetPawnA.DrawPos, ExSymbiotesDefOf.ExSymbiotes_PsycastPsychicLineBack, this.pawn.Map);
            }));
            Toil toil = ToilMaker.MakeToil(nameof(MakeNewToils));
            toil.initAction = (Action)(() => this.pawn.pather.StopDead());
            toil.tickIntervalAction = (Action<int>)(delta =>
            {
                this.pawn.rotationTracker.FaceTarget((LocalTargetInfo)this.TargetThingA);
                FleckMaker.ConnectingLine(this.pawn.DrawPos, this.TargetPawnA.DrawPos, ExSymbiotesDefOf.ExSymbiotes_PsycastPsychicLine, this.pawn.Map);
                if (ticksLeftThisToil == 1 && this.Comp.Energy>1)
                {
                    ticksLeftThisToil = Extendticks;
                    this.Comp.RemoveSymbiosis(1);
                    this.TargetPawnA.stances.stunner.StunFor(Extendticks, this.pawn, showMote: false);
                    float scale = this.TargetPawnA.BodySize > 3 ? this.TargetPawnA.BodySize / 2 : this.TargetPawnA.BodySize;
                    MoteMaker.MakeAttachedOverlay(this.TargetPawnA, ExSymbiotesDefOf.ExSymbiotes_Mote_HarbingerTreeRoots, Vector3.zero, scale, Extendticks / 60f);
                }
            });
            toil.defaultCompleteMode = ToilCompleteMode.Delay;
            toil.defaultDuration = DurationTicks;
            toil.handlingFacing = true;
            toil.AddFailCondition((Func<bool>)(() => !GenSight.LineOfSight(this.pawn.Position, this.TargetPawnA.Position, this.pawn.Map)));
            yield return toil;
        }
    }
}