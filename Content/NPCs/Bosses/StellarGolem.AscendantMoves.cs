using System;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using CelestialArsenal.Content.Items.Weapons;

namespace CelestialArsenal.Content.NPCs.Bosses
{
    // =====================================================================================
    //  Humanoid Ascendant - additional moves (0.3.1)
    //    Backstep   : movement. Hops away when the player hugs the boss and answers with a shard fan.
    //    RiftDash   : teleports to one side of the player, telegraphs a line, charges through and drops delayed mines.
    //    Eruption   : plants the sword; crystal spikes close in from both sides (Phase 2: delayed blasts too).
    //    Barrage    : hovers and rains crystal shards over a wide band.
    //    Whirlwind  : spinning chase firing rotating orb arms, finishing with two sweeping waves.
    //  Only existing projectile types are used, so no new textures are needed.
    // =====================================================================================
    public abstract partial class StellarGolemBase
    {
        // ---------------------------------------------------------------- movement: Backstep
        private void BackstepAI(Player player, bool server, float spd)
        {
            int c = hTimer;
            NPC.damage = 0;
            NPC.noGravity = flyMode;
            FaceTarget(player);
            if (flyMode && c > 1)
                NPC.velocity.Y *= 0.9f;

            if (c == 1)
            {
                float away = player.Center.X >= NPC.Center.X ? -1f : 1f;
                NPC.velocity = new Vector2(away * Math.Min(13f * spd, 18f), -7.5f);
                SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
                CrystalBurst(NPC.Center, 14, 4f);
            }
            else if (c > 1 && c < 16)
            {
                NPC.velocity.X *= 0.96f;
                if (c % 3 == 0)
                {
                    Dust d = Dust.NewDustPerfect(NPC.Bottom + Main.rand.NextVector2Circular(14f, 4f), DustID.BlueCrystalShard,
                        new Vector2(0f, -1f), 80, default, 1.2f);
                    d.noGravity = true;
                }
            }
            else if (c >= 16)
            {
                NPC.velocity.X *= 0.8f;
            }

            if (c == 12 && server)
            {
                SoundEngine.PlaySound(SoundID.Item72, NPC.Center);
                int shard = ModContent.ProjectileType<StellarShardProjectile>();
                int damage = GetProjectileDamage(30f);
                float baseAngle = (player.Center - HumanoidCore(NPC)).ToRotation();
                int count = Desperate ? 9 : 3;
                for (int i = 0; i < count; i++)
                {
                    float a = baseAngle + (i - (count - 1) * 0.5f) * (Desperate ? 0.22f : 0.3f);
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), HumanoidCore(NPC), a.ToRotationVector2() * 9.5f * Math.Min(spd, 1.4f),
                        shard, damage, 1f, Main.myPlayer);
                }
            }

            if (c >= 22 && server)
            {
                hState = HumanoidState.Stalk;
                hTimer = 26; // attack right after landing
                NPC.netUpdate = true;
            }
        }

        // ---------------------------------------------------------------- F: Crystal Eruption
        private const int EruptWind = 34;

        private void EruptionAI(Player player, bool server, float spd)
        {
            int c = hTimer;
            NPC.damage = 0;
            int recover = (Phase2 ? 46 : 32) - (Desperate ? 14 : 0);

            if (c < EruptWind)
            {
                FaceTarget(player);
                NPC.velocity.X *= 0.8f;
                if (c == 2)
                    SoundEngine.PlaySound(SoundID.Item29, NPC.Center);
                if (c == EruptWind - 14 && server)
                {
                    // Locks the pincer point; the telegraph rings appear from this tick.
                    float lx = player.Center.X + player.velocity.X * 10f;
                    hDest = new Vector2(lx, FindGroundSurface(lx, player.Center.Y - 100f));
                    NPC.netUpdate = true;
                }
                if (c % 4 == 0)
                {
                    Dust d = Dust.NewDustPerfect(NPC.Center + new Vector2(NPC.direction * 18f, -50f) + Main.rand.NextVector2Circular(10f, 30f),
                        DustID.BlueTorch, new Vector2(0f, -2f), 90, default, 1.3f);
                    d.noGravity = true;
                }
            }
            else if (c == EruptWind)
            {
                NPC.velocity.X = 0f;
                SoundEngine.PlaySound(SoundID.Item14, NPC.Center);
                CometShake.Punch(NPC.Bottom, 6f, 7f, 24, 1800f, "AscendantEruption");
                CrystalBurst(NPC.Bottom, 22, 6f);

                if (server)
                {
                    int damage = GetProjectileDamage(Phase2 ? 48f : 42f);
                    int spike = ModContent.ProjectileType<StellarCrystalSpikeProjectile>();
                    int perSide = (Phase2 ? 3 : 2) + (Desperate ? 3 : 0);
                    float speed = Math.Min((Phase2 ? 10.5f : 9f) * Math.Min(spd, 1.4f) * (Desperate ? 1.2f : 1f), 17f);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float sx = hDest.X + side * 380f;
                        float gy = FindGroundSurface(sx, hDest.Y - 60f);
                        for (int i = 0; i < perSide; i++)
                        {
                            Projectile.NewProjectile(NPC.GetSource_FromAI(), new Vector2(sx, gy - 2f), new Vector2(-side * speed, 0f),
                                spike, damage, 2f, Main.myPlayer, hDest.X, i * 6f, gy);
                        }
                    }

                    // Own shockwaves along the ground, like the Colossal's slam.
                    float footY = FindGroundSurface(NPC.Center.X, NPC.Bottom.Y - 24f);
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), new Vector2(NPC.Center.X, footY - 2f),
                            new Vector2(side * Math.Min(9f * spd, 13f), 0f), ModContent.ProjectileType<StellarShockwaveProjectile>(),
                            GetProjectileDamage(40f), 2f, Main.myPlayer);
                    }

                    if (Phase2)
                    {
                        // Delayed blasts under the pincer point so standing still in the middle is never safe.
                        int blast = ModContent.ProjectileType<AscendantBlastProjectile>();
                        float[] offsets = Desperate ? new[] { 0f, -150f, 150f, -300f, 300f, -450f, 450f } : new[] { 0f, -150f, 150f };
                        for (int i = 0; i < offsets.Length; i++)
                        {
                            float bx = hDest.X + offsets[i];
                            float by = FindGroundSurface(bx, hDest.Y - 60f) - 20f;
                            Projectile.NewProjectile(NPC.GetSource_FromAI(), new Vector2(bx, by), Vector2.Zero, blast,
                                GetProjectileDamage(54f), 3f, Main.myPlayer, 120f, 38f + i * 6f, 0f);
                        }
                    }
                }
            }
            else
            {
                NPC.velocity.X *= 0.8f;
                if (c >= EruptWind + recover && server)
                    EndHumanoidAttack();
            }
        }

        // ---------------------------------------------------------------- G: Meteor Barrage
        private const int BarrageStart = 26;

        private void BarrageAI(Player player, bool server)
        {
            int c = hTimer;
            int dur = (Phase2 ? 112 : 92) + (Desperate ? 40 : 0);
            int gap = Desperate ? 2 : (Phase2 ? 5 : 6);

            NPC.noGravity = true;
            NPC.damage = ContactDamage(0.4f);
            FaceTarget(player);

            Vector2 anchor = new Vector2(player.Center.X, player.Center.Y - 230f);
            Vector2 want = Vector2.Clamp((anchor - NPC.Center) * 0.05f, new Vector2(-8f), new Vector2(8f));
            NPC.velocity = Vector2.Lerp(NPC.velocity, want, 0.15f);

            if (c == 2)
                SoundEngine.PlaySound(SoundID.Item29, NPC.Center);
            if (c == BarrageStart)
                SoundEngine.PlaySound(SoundID.Item122, NPC.Center);

            if (server && c >= BarrageStart && c < BarrageStart + dur && (c - BarrageStart) % gap == 0)
            {
                int shard = ModContent.ProjectileType<StellarShardProjectile>();
                int damage = GetProjectileDamage(34f);
                float x = player.Center.X + player.velocity.X * 14f + Main.rand.NextFloat(-460f, 460f);
                Vector2 pos = new Vector2(x, player.Center.Y - 430f - Main.rand.NextFloat(0f, 70f));
                if (!Collision.SolidCollision(pos - new Vector2(8f), 16, 16))
                {
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), pos, new Vector2(Main.rand.NextFloat(-0.8f, 0.8f), Main.rand.NextFloat(5f, 8f)),
                        shard, damage, 1f, Main.myPlayer);
                }

                // Every few ticks one shard is thrown straight from the core so standing still is punished.
                if (((c - BarrageStart) / gap) % (Desperate ? 8 : 5) == 0)
                {
                    Vector2 v = (player.Center - HumanoidCore(NPC)).SafeNormalize(Vector2.UnitY) * 10f;
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), HumanoidCore(NPC), v, shard, damage, 1f, Main.myPlayer);
                }
            }

            if (server && c >= BarrageStart + dur + 24)
                EndHumanoidAttack();
        }

        // ---------------------------------------------------------------- H: Cyclone Cleave
        private void WhirlwindAI(Player player, bool server, float spd)
        {
            int c = hTimer;
            int dur = (Phase2 ? 118 : 98) + (Desperate ? 30 : 0);
            const int wind = 14;
            int end = wind + dur;
            Vector2 core = HumanoidCore(NPC);

            if (c < wind)
            {
                NPC.damage = 0;
                FaceTarget(player);
                NPC.velocity.X *= 0.7f;
                if (flyMode)
                    NPC.velocity.Y *= 0.7f;
                if (c == 2)
                    SoundEngine.PlaySound(SoundID.Item29, NPC.Center);
                return;
            }

            if (c < end)
            {
                NPC.damage = ContactDamage(1.15f);
                float dx = player.Center.X - NPC.Center.X;
                float max = Math.Min((Phase2 ? 6f : 5f) * spd, 13f);
                if (Math.Abs(dx) > 40f)
                    NPC.velocity.X = MathHelper.Clamp(NPC.velocity.X + Math.Sign(dx) * 0.5f, -max, max);
                else
                    NPC.velocity.X *= 0.85f;
                FaceTarget(player);
                if (flyMode)
                {
                    float dyw = player.Center.Y - NPC.Center.Y;
                    if (Math.Abs(dyw) > 30f)
                        NPC.velocity.Y = MathHelper.Clamp(NPC.velocity.Y + Math.Sign(dyw) * 0.5f, -max, max);
                    else
                        NPC.velocity.Y *= 0.85f;
                }
                else if (Grounded && (NPC.collideX || player.Center.Y < NPC.Center.Y - 120f))
                    NPC.velocity.Y = -10.5f;

                if (c % 6 == 0)
                    SoundEngine.PlaySound(SoundID.Item7, NPC.Center);
                Dust d = Dust.NewDustPerfect(core + Main.rand.NextVector2CircularEdge(46f, 46f), DustID.BlueTorch,
                    Main.rand.NextVector2Circular(2f, 2f), 80, default, 1.3f);
                d.noGravity = true;

                if (server && c % (Desperate ? 4 : 6) == 0)
                {
                    int arms = Desperate ? 6 : (Phase2 ? 4 : 3);
                    int orb = ModContent.ProjectileType<StellarOrbProjectile>();
                    int damage = GetProjectileDamage(26f);
                    float baseAngle = (c - wind) * 0.33f;
                    float speed = 5.2f * Math.Min(spd, 1.4f);
                    for (int k = 0; k < arms; k++)
                    {
                        float a = baseAngle + k * MathHelper.TwoPi / arms;
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), core, a.ToRotationVector2() * speed, orb, damage, 1f, Main.myPlayer);
                    }
                }
                return;
            }

            // finisher: two horizontal waves sweep out along the ground
            NPC.damage = 0;
            NPC.velocity.X *= 0.8f;
            if (flyMode)
                NPC.velocity.Y *= 0.8f;
            if (c == end)
            {
                SoundEngine.PlaySound(SoundID.Item122, NPC.Center);
                CometShake.Punch(NPC.Center, 5f, 6f, 24, 1800f, "AscendantCyclone");
                if (server)
                {
                    for (int side = -1; side <= 1; side += 2)
                    {
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + new Vector2(side * 30f, -6f),
                            new Vector2(side * Math.Min(13f * spd, 19f), 0f), ModContent.ProjectileType<AscendantSlashProjectile>(),
                            GetProjectileDamage(50f), 4f, Main.myPlayer, 1f, side > 0 ? 0f : MathHelper.Pi);
                    }

                    if (Desperate)
                    {
                        // Phase 3: the cyclone ends in a full orb nova.
                        int orb = ModContent.ProjectileType<StellarOrbProjectile>();
                        for (int i = 0; i < 28; i++)
                        {
                            float a = MathHelper.TwoPi * i / 28f;
                            Projectile.NewProjectile(NPC.GetSource_FromAI(), core, a.ToRotationVector2() * 6.2f, orb,
                                GetProjectileDamage(34f), 1f, Main.myPlayer);
                        }
                    }
                }
            }
            if (c >= end + (Desperate ? 16 : 26) && server)
                EndHumanoidAttack();
        }

        // ---------------------------------------------------------------- I: Rift Dash
        // hSub: 0 vanish + relocate, 1 telegraph, 2 charge, 3 recovery. hAux = completed dashes. hAim = dash direction (0 or pi).
        private const int RiftTelegraph = 24;
        private const int RiftCharge = 26;
        private int RiftTele() => RiftTelegraph - (Desperate ? 6 : 0);
        private int RiftLockTick() => Math.Max(6, RiftTele() - 9);

        private void RiftDashAI(Player player, bool server, float spd)
        {
            int c = hTimer;
            int dashes = Desperate ? 4 : (Phase2 ? 2 : 1);
            float dirX = Math.Cos(hAim) >= 0 ? 1f : -1f;
            Vector2 aimVec = hAim.ToRotationVector2();

            switch (hSub)
            {
                case 0:
                    NPC.dontTakeDamage = true;
                    NPC.damage = 0;
                    NPC.velocity.X *= 0.7f;
                    if (flyMode)
                        NPC.velocity.Y *= 0.7f;
                    if (c == 1)
                    {
                        SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
                        CrystalBurst(NPC.Center, 24, 6f);
                    }
                    if (c >= 12 && server)
                    {
                        if (!TryRelocateForDash(player))
                        {
                            EndHumanoidAttack();
                            break;
                        }
                        SoundEngine.PlaySound(SoundID.Item8, NPC.Center);
                        hSub = 1;
                        hTimer = 0;
                        NPC.netUpdate = true;
                    }
                    break;

                case 1:
                    NPC.damage = 0;
                    NPC.velocity.X *= 0.5f;
                    if (flyMode)
                        NPC.velocity.Y *= 0.5f;
                    NPC.direction = NPC.spriteDirection = (int)dirX;
                    if (c == 1)
                        CrystalBurst(NPC.Center, 18, 5f);
                    if (c == RiftLockTick() && server)
                    {
                        // Aim is locked straight at the player (full 2D, no horizontal restriction).
                        hAim = (player.Center + player.velocity * 5f - NPC.Center).ToRotation();
                        NPC.netUpdate = true;
                    }
                    if (c >= RiftTele() && server)
                    {
                        hSub = 2;
                        hTimer = 0;
                        NPC.netUpdate = true;
                    }
                    break;

                case 2:
                    NPC.damage = ContactDamage(1.9f);
                    NPC.direction = NPC.spriteDirection = (int)dirX;
                    NPC.noGravity = true;
                    NPC.velocity = aimVec * Math.Min(32f * spd, 54f);
                    if (c == 1)
                    {
                        SoundEngine.PlaySound(SoundID.Item71, NPC.Center);
                        if (server)
                        {
                            Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + aimVec * 36f, Vector2.Zero,
                                ModContent.ProjectileType<AscendantSlashProjectile>(), GetProjectileDamage(46f), 3f, Main.myPlayer, 0f,
                                hAim);
                        }
                    }

                    Dust t = Dust.NewDustPerfect(NPC.Center + Main.rand.NextVector2Circular(12f, 34f), DustID.BlueCrystalShard,
                        -NPC.velocity * 0.1f, 80, default, 1.4f);
                    t.noGravity = true;

                    // Delayed mines left on the charge path.
                    if (server && c % (Desperate ? 2 : 4) == 0)
                    {
                        Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center - aimVec * 20f, Vector2.Zero,
                            ModContent.ProjectileType<AscendantBlastProjectile>(), GetProjectileDamage(40f), 2f, Main.myPlayer,
                            78f, 34f + c, 0f);
                    }

                    if (c >= RiftCharge && server)
                    {
                        hSub = 3;
                        hTimer = 0;
                        NPC.netUpdate = true;
                    }
                    break;

                default:
                    NPC.damage = 0;
                    if (c <= 1)
                        NPC.velocity *= 0.35f;
                    NPC.velocity.X *= 0.72f;
                    if (c >= (Desperate ? 10 : 18) && server)
                    {
                        if (hAux + 1 < dashes)
                        {
                            hAux++;
                            hSub = 0;
                            hTimer = 0;
                            NPC.netUpdate = true;
                        }
                        else
                        {
                            EndHumanoidAttack();
                        }
                    }
                    break;
            }
        }

        private bool TryRelocateForDash(Player player)
        {
            int w = HumanoidWidth;
            int h = HumanoidHeight;
            float firstSide = Main.rand.NextBool() ? 1f : -1f;
            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? firstSide : -firstSide;
                float x = player.Center.X + side * 520f;
                float gy = FindGroundSurface(x, player.Center.Y - 160f);
                if (gy - player.Bottom.Y > 220f || gy - player.Bottom.Y < -200f)
                    continue;
                Vector2 bottom = new Vector2(x, gy - 1f);
                Vector2 topLeft = bottom - new Vector2(w * 0.5f, h);
                if (Collision.SolidCollision(topLeft, w, h))
                    continue;
                NPC.Bottom = bottom;
                NPC.velocity = Vector2.Zero;
                hAim = side > 0f ? MathHelper.Pi : 0f; // dash toward the player
                return true;
            }
            return false;
        }
    }
}
