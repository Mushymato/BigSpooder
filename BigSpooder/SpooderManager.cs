using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace BigSpooder;

internal static class SpooderManager
{
    public static SpooderMonster? Spooder = null;

    internal static void Register(IModHelper helper)
    {
        helper.Events.GameLoop.Saving += OnSaving;
        // spooder-spawn mushymato.BigSpooder.Content_DollSpider 8 5
        helper.ConsoleCommands.Add("spooder-spawn", "Spawn the spooder in current location X Y", ConsoleSpawnSpooder);
        helper.ConsoleCommands.Add("spooder-despawn", "Despawn the spooder wherever it is", ConsoleDespawnSpooder);
    }

    private static void ConsoleSpawnSpooder(string arg1, string[] arg2)
    {
        if (Game1.currentLocation == null)
            return;

        if (
            !ArgUtility.TryGet(
                arg2,
                0,
                out string name,
                out string error,
                allowBlank: false,
                name: "string spoodername"
            ) || !ArgUtility.TryGetPoint(arg2, 1, out Point position, out error, name: "Point position")
        )
        {
            ModEntry.Log(error, LogLevel.Info);
            return;
        }

        Spawn(Game1.currentLocation, name, position);
    }

    private static void ConsoleDespawnSpooder(string arg1, string[] arg2)
    {
        Despawn();
    }

    private static void OnSaving(object? sender, SavingEventArgs e)
    {
        Despawn();
    }

    public static bool Spawn(GameLocation location, string name, Point position)
    {
        if (Spooder != null)
        {
            ModEntry.Log($"Spider has already spawned, must despawn first.");
            return false;
        }
        if (
            !Game1.content.DoesAssetExist<Texture2D>(string.Concat("Characters\\Monsters\\", name))
            || !DataLoader.Monsters(Game1.content).ContainsKey(name)
        )
        {
            ModEntry.Log($"Invalid monster name '{name}'", LogLevel.Error);
            return false;
        }

        Spooder = new(name, position.ToVector2() * Game1.tileSize);
        Spooder.setTilePosition(position);
        location.characters.Add(Spooder);
        ModEntry.Log($"Spawned '{name}' at {position}");
        return true;
    }

    public static bool Despawn()
    {
        if ((Spooder?.currentLocation) == null)
        {
            return false;
        }
        Spooder.currentLocation.characters.Remove(Spooder);
        ModEntry.Log($"Despawned '{Spooder.Name}'");
        Spooder = null;
        return true;
    }
}
