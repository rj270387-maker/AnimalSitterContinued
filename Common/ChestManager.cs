using System;
using System.Collections.Generic;
using System.Linq;
using AnimalSitter.Framework;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Buildings;
using StardewValley.Objects;
using Object = StardewValley.Object;

namespace AnimalSitter.Common
{
    internal class ChestManager
    {
        private readonly IMonitor Monitor;
        private ChestDef DefaultChest;
        private Dictionary<int, ChestDef> Chests;

        public ChestManager(IMonitor monitor)
        {
            Monitor = monitor;
            Chests = new Dictionary<int, ChestDef>();
        }

        public void ParseChests(string chestString)
        {
            Chests = new Dictionary<int, ChestDef>();
            if (string.IsNullOrWhiteSpace(chestString))
                return;

            var chestDefinitions = chestString.Split('|');
            foreach (var def in chestDefinitions)
            {
                var chestInfo = def.Split(',');
                if (chestInfo.Length == 3 && int.TryParse(chestInfo[0], out int itemId) && int.TryParse(chestInfo[1], out int x) && int.TryParse(chestInfo[2], out int y))
                {
                    var cd = new ChestDef(x, y, "Farm");
                    Chests[itemId] = cd;
                    Monitor.Log($"Parsing chest: ({cd.X},{cd.Y}) for item: {itemId}, location: {cd.Location}", LogLevel.Trace);
                }
                else if (chestInfo.Length == 4 && int.TryParse(chestInfo[0], out itemId) && int.TryParse(chestInfo[1], out x) && int.TryParse(chestInfo[2], out y))
                {
                    var cd = new ChestDef(x, y, chestInfo[3].Trim());
                    Chests[itemId] = cd;
                    Monitor.Log($"Parsing chest: ({cd.X},{cd.Y}) for item: {itemId}, location: {cd.Location}", LogLevel.Trace);
                }
            }
        }

        public void SetDefault(Vector2 v)
        {
            DefaultChest = new ChestDef((int)v.X, (int)v.Y, "Farm");
        }

        public void SetDefault(Vector2 v, string locationName)
        {
            DefaultChest = new ChestDef((int)v.X, (int)v.Y, string.IsNullOrWhiteSpace(locationName) ? "Farm" : locationName);
        }

        public Object GetDefaultChest()
        {
            return GetChest(-999999);
        }

        public Object GetChest(int itemId)
        {
            var def = GetChestDef(itemId);
            if (def == null)
                return null;

            GameLocation loc = Game1.getLocationFromName(def.Location);
            if (loc == null)
            {
                Utility.ForEachLocation(l =>
                {
                    if (l.NameOrUniqueName.Equals(def.Location, StringComparison.OrdinalIgnoreCase) || l.Name.Equals(def.Location, StringComparison.OrdinalIgnoreCase))
                    {
                        loc = l;
                        return false;
                    }
                    return true;
                }, includeInteriors: true);
            }

            if (loc == null)
                return null;

            loc.Objects.TryGetValue(def.Tile, out var chest);
            return chest as Chest;
        }

        public SortedDictionary<int, ChestDef> ParseAllChests()
        {
            var bestGuessChest = new SortedDictionary<int, ChestDef>();

            Utility.ForEachLocation(loc =>
            {
                foreach (var o in loc.Objects.Pairs)
                {
                    if (o.Value is Chest c)
                    {
                        var itemCounts = new Dictionary<int, int>();
                        foreach (var i in c.Items)
                        {
                            if (i != null && i.ParentSheetIndex > 0)
                            {
                                if (itemCounts.ContainsKey(i.ParentSheetIndex))
                                    itemCounts[i.ParentSheetIndex] += i.Stack;
                                else
                                    itemCounts.Add(i.ParentSheetIndex, i.Stack);
                            }
                        }

                        foreach (var item in itemCounts)
                        {
                            string locId = loc.NameOrUniqueName;
                            if (bestGuessChest.ContainsKey(item.Key))
                            {
                                if (bestGuessChest[item.Key].Count < item.Value)
                                    bestGuessChest[item.Key] = new ChestDef((int)o.Key.X, (int)o.Key.Y, locId, item.Value, c);
                            }
                            else
                            {
                                bestGuessChest.Add(item.Key, new ChestDef((int)o.Key.X, (int)o.Key.Y, locId, item.Value, c));
                            }
                        }
                    }
                }
                return true;
            }, includeInteriors: true);

            return bestGuessChest;
        }

        private ChestDef GetChestDef(int itemId)
        {
            Chests.TryGetValue(itemId, out var def);
            return def ?? DefaultChest;
        }
    }
}
