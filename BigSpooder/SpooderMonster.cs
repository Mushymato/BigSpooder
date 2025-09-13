using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.Monsters;
using StardewValley.Projectiles;

namespace BigSpooder;

public sealed class SpooderMonster : Leaper
{
    public SpooderMonster() { }

    public SpooderMonster(string name, Vector2 position)
        : base(position)
    {
        Name = name;
        isHardModeMonster.Value = false;
        reloadSprite();
    }

    public override void behaviorOnFarmerLocationEntry(GameLocation location, Farmer who) { }

    public override void reloadSprite(bool onlyAppearance = false)
    {
        Sprite = new AnimatedSprite(string.Concat("Characters\\Monsters\\", base.Name), 0, 64, 64);
        Sprite.UpdateSourceRect();
    }

    public override void behaviorAtGameTick(GameTime time)
    {
        float leapProg = leapProgress.Value;
        base.behaviorAtGameTick(time);
        if (leapProg < 0.5f && leapProgress.Value >= 0.5f)
        {
            FireProjectileAtPlayer();
        }
    }

    private void FireProjectileAtPlayer()
    {
        if (findPlayer() is not Farmer targettedFarmer)
            return;
        Vector2 vector = Position;
        Vector2 vector2 = targettedFarmer.Position - vector;
        vector2.Normalize();
        vector2 *= 7f;
        BasicProjectile basicProjectile =
            new(
                25,
                15,
                0,
                3,
                (float)Math.PI / 16f,
                vector2.X,
                vector2.Y,
                vector,
                null,
                null,
                null,
                explode: false,
                damagesMonsters: false,
                currentLocation,
                this
            )
            {
                IgnoreLocationCollision = true,
            };
        basicProjectile.ignoreTravelGracePeriod.Value = true;
        basicProjectile.maxTravelDistance.Value = 640;
        currentLocation.projectiles.Add(basicProjectile);
    }
}
