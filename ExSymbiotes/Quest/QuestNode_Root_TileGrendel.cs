using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using RimWorld.QuestGen;
using Verse;

namespace ExSymbiotes
{
  public class QuestNode_Root_TileGrendel : QuestNode
  {
    public WorldObjectDef worldObjectDef;
    private const int MaxDistanceFromColony = 12;
    private const int MinDistanceFromColony = 7;
    private static readonly IntRange TimeoutDays = new IntRange(15, 20);

    protected override bool TestRunInt(Slate slate)
    {
      if (!Find.Storyteller.difficulty.allowViolentQuests)
        return false;
      return this.TryFindSiteTile(out PlanetTile _, true);
    }

    protected override void RunInt()
    {
      Quest quest = RimWorld.QuestGen.QuestGen.quest;
      Slate slate = RimWorld.QuestGen.QuestGen.slate;
      PlanetTile tile;
      this.TryFindSiteTile(out tile);
      Site site = QuestGen_Sites.GenerateSite((IEnumerable<SitePartDefWithParams>)new SitePartDefWithParams[1]
      {
        new SitePartDefWithParams(
          DefDatabase<SitePartDef>.AllDefs
            .Where<SitePartDef>((Func<SitePartDef, bool>)(def =>
              def.tags != null && def.tags.Contains("ExSymbiotes_GrendelTile")))
            .RandomElementByWeight<SitePartDef>((Func<SitePartDef, float>)(sp => sp.selectionWeight)),
          new SitePartParams())
      }, tile, Find.FactionManager.FirstFactionOfDef(ExSymbiotesDefOf.ExSymbiotes_Symbiotes));
      quest.SpawnWorldObject((WorldObject)site);
      slate.Set<Site>("site", site);
      slate.Set("delayTicks1", Rand.RangeInclusive(4, 7) * 60000);
      slate.Set("delayTicks2", Rand.RangeInclusive(3, 7) * 60000);
      string inSignal2 = QuestGenUtility.HardcodedSignalWithQuestID("site.MapRemoved");
      int delayTicks = QuestNode_Root_TileGrendel.TimeoutDays.RandomInRange * 60000;
      quest.WorldObjectTimeout((WorldObject)site, delayTicks);
      quest.Delay(delayTicks, (Action)(() => QuestGen_End.End(quest, QuestEndOutcome.Fail)));
      quest.End(QuestEndOutcome.Success, inSignal: inSignal2);
      Find.LetterStack.ReceiveLetter("ExSymbiotes.SpaceGrendelLetter".Translate(),
        "ExSymbiotes.SpaceGrendelText".Translate(), LetterDefOf.ThreatBig, null, null, quest);
    }

    private bool TryFindSiteTile(out PlanetTile tile, bool exitOnFirstTileFound = false)
    {
      return TileFinder.TryFindNewSiteTile(out tile, MinDistanceFromColony, MaxDistanceFromColony,
        exitOnFirstTileFound: exitOnFirstTileFound);
    }
  }
}