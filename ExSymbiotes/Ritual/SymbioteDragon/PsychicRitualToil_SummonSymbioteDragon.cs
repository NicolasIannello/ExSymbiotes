using RimWorld;
using Verse;
using Verse.AI.Group;

namespace ExSymbiotes
{
    public class PsychicRitualToil_SummonSymbioteDragon : PsychicRitualToil
    {
        private PsychicRitualRoleDef invokerRole;

        protected PsychicRitualToil_SummonSymbioteDragon() { }

        public PsychicRitualToil_SummonSymbioteDragon(PsychicRitualRoleDef invokerRole)
        {
            this.invokerRole = invokerRole;
        }

        public override void Start(PsychicRitual psychicRitual, PsychicRitualGraph parent)
        {
            base.Start(psychicRitual, parent);
            Pawn invoker = psychicRitual.assignments.FirstAssignedPawn(this.invokerRole);
            psychicRitual.ReleaseAllPawnsAndBuildings();
            if (invoker == null)
                return;
            
            this.ApplyOutcome(psychicRitual, invoker);
        }

        private void ApplyOutcome(PsychicRitual psychicRitual, Pawn invoker)
        {
            Pawn dragon = PawnGenerator.GeneratePawn(ExSymbiotesDefOf.ExSymbiotes_SymbioteDragonAnimal_PawnKind, Faction.OfPlayerSilentFail);
            GenSpawn.Spawn(dragon, invoker.Position + new IntVec3(-3,0,0), invoker.MapHeld);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Defs.Look<PsychicRitualRoleDef>(ref this.invokerRole, "invokerRole");
        }
    }
}