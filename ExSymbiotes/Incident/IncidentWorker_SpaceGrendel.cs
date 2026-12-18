using RimWorld;
using Verse;

namespace ExSymbiotes
{
    public class IncidentWorker_SpaceGrendel : IncidentWorker
    {
        protected override bool CanFireNowSub(IncidentParms parms)
        {
            return Current.Game.entityCodex.DiscoveredCount(ExSymbiotesDefOf.Advanced)>=ExSymbiotesMod.GrendelResearch;
        }

        protected override bool TryExecuteWorker(IncidentParms parms)
        {
            QuestScriptDef quest = ExSymbiotesDefOf.ExSymbiotes_GrendelTile;
            if (ModsConfig.OdysseyActive && Rand.Chance(60f / 100f))
                quest = ExSymbiotesDefOf.ExSymbiotes_GrendelAsteroid;
            QuestUtility.GenerateQuestAndMakeAvailable(quest, 1f);
            return true;
        }
    
    }
}