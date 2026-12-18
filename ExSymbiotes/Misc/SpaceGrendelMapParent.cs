using System.Linq;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace ExSymbiotes
{
    public class SpaceGrendelMapParent : BasicAsteroidMapParent
    {
        public Quest quest;
        
        public override bool ShouldRemoveMapNow(out bool alsoRemoveWorldObject)
        {
            alsoRemoveWorldObject = false;
            if(quest != null && quest.State == QuestState.Ongoing)
                return false;
            return base.ShouldRemoveMapNow(out alsoRemoveWorldObject);
        }
        
        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look(ref this.quest, "quest");
        }
    }

    public class TileGrendelMapParent : MapParent
    {
        public Quest quest;
        private Material cachedMat;
        public override Material Material
        {
            get
            {
                if ((UnityEngine.Object)this.cachedMat == (UnityEngine.Object)null)
                    this.cachedMat = MaterialPool.MatFrom("Things/WorldObjects/ExSymbiotes_SymbioticAsteroid",
                        ShaderDatabase.WorldOverlayTransparentLit, Color.white, 3550);
                return this.cachedMat;
            }
        }
        
        public override bool ShouldRemoveMapNow(out bool alsoRemoveWorldObject)
        {
            alsoRemoveWorldObject = false;
            if (quest != null && quest.State == QuestState.Ongoing)
                return false;
            if (this.Map.mapPawns.AnyPawnBlockingMapRemoval)
                return false;
            foreach (PocketMapParent pocketMapParent in Find.World.pocketMaps.ToList<PocketMapParent>())
            {
                if (pocketMapParent.sourceMap == this.Map && pocketMapParent.Map.mapPawns.AnyPawnBlockingMapRemoval)
                    return false;
            }

            if (this.Map.AnyBuildingBlockingMapRemoval || TransporterUtility.IncomingTransporterPreventingMapRemoval(this.Map))
                return false;
            alsoRemoveWorldObject = true;
            return true;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look(ref this.quest, "quest");
        }
    }
}