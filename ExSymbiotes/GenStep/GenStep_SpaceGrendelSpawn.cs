using System.Collections.Generic;
using System.Linq;
using Verse;

namespace ExSymbiotes
{

  public class GenStep_SpaceGrendelSpawn : GenStep
  {
    public override int SeedPart => 1927415;

    public override void Generate(Map map, GenStepParams parms)
    {
      foreach (IntVec3 cell in GenRadial.RadialCellsAround(map.Center, 30, true))
      {
        List<Thing> things = cell.GetThingList(map);
        for (int i = things.Count - 1; i >= 0; i--) things[i].DeSpawn();
      }

    }

    public override void PostMapInitialized(Map map, GenStepParams parms)
    {
      base.PostMapInitialized(map, parms);

      var quests = Find.QuestManager.ActiveQuestsListForReading.Where(q => q.QuestLookTargets.Any(t => t.Tile == map.Tile) && (q.root == ExSymbiotesDefOf.ExSymbiotes_GrendelTile || q.root == ExSymbiotesDefOf.ExSymbiotes_GrendelAsteroid)).ToList();
      Pawn grendel = PawnGenerator.GeneratePawn(ExSymbiotesDefOf.ExSymbiotes_GrendelSymbiote_PawnKind, Find.FactionManager.FirstFactionOfDef(ExSymbiotesDefOf.ExSymbiotes_Symbiotes));
      CompGrendelSymbiote comp = GenSpawn.Spawn(grendel, map.Center, map).TryGetComp<CompGrendelSymbiote>();
      comp.cocoons = MapGenerator.GetVar<List<IntVec3>>("ExSymbiotes_cocoons");
      comp.quest = quests[0];
    }
  }
}
