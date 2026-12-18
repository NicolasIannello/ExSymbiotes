using System;
using RimWorld;
using Verse;

namespace ExSymbiotes
{
    public class PsychicRitualRoleDef_SymbioteDragonInvoker : PsychicRitualRoleDef
    {
        [MustTranslate]
        public string psychicRitualLeaveReason_ExSymbiotesVoid;
        
        protected override bool PawnCanDo(
            PsychicRitualRoleDef.Context context,
            Pawn pawn,
            TargetInfo target,
            out AnyEnum reason)
        {
            if (!base.PawnCanDo(context, pawn, target, out reason))
                return false;
            bool winged = pawn.abilities != null && pawn.abilities.abilities.Any<Ability>((Predicate<Ability>) (a => a.def == ExSymbiotesDefOf.ExSymbiotes_SymbioticWingsAbility));
            
            if (winged)
                return true;
            reason = AnyEnum.FromEnum<PsychicRitualRoleDef_HivemindConnectionInvoker.HivemindConnectionInvokerReason>(PsychicRitualRoleDef_HivemindConnectionInvoker.HivemindConnectionInvokerReason.NonVoid);
            return false;
        }

        public override TaggedString PawnCannotDoReason(
            AnyEnum reason,
            PsychicRitualRoleDef.Context context,
            Pawn pawn,
            TargetInfo target)
        {
            PsychicRitualRoleDef_HivemindConnectionInvoker.HivemindConnectionInvokerReason? nullable = reason.As<PsychicRitualRoleDef_HivemindConnectionInvoker.HivemindConnectionInvokerReason>();
            if (!nullable.HasValue)
                return base.PawnCannotDoReason(reason, context, pawn, target);
            int valueOrDefault = (int) nullable.GetValueOrDefault();
            return this.psychicRitualLeaveReason_ExSymbiotesVoid.Formatted(pawn.Named("PAWN"));
        }
        
    }
}