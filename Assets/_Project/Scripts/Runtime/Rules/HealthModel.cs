using System;
using Gerald.Config;

namespace Gerald.Rules
{
    /// <summary>What an obstacle or pigeon hit did to Gerald.</summary>
    public enum HitResult
    {
        /// <summary>No damage (zero damage value).</summary>
        Ignored,
        /// <summary>Lost bananas but still running.</summary>
        Damaged,
        /// <summary>Lost the last banana: game over.</summary>
        GameOver,
    }

    /// <summary>What a mob catch leads to.</summary>
    public enum CatchOutcome
    {
        MashEscape,
        GameOver,
    }

    /// <summary>
    /// The catch table (decisions log, "Mob catch escape", 2026-12-13):
    /// bananas AT THE MOMENT OF THE CATCH >= health.mashEscapeMinBananasAtCatch (2) = button-mash
    /// escape; fewer = game over. A successful mash leaves health.bananasAfterEscape (1).
    /// Example from Terrence: 3 bananas, hits a trash pile (2), mob catches him with 2 = mash;
    /// he escapes with 1 and must pick up more.
    /// </summary>
    public static class CatchRules
    {
        public static CatchOutcome Resolve(int bananasAtCatch, int minBananasForMash)
        {
            int min = Math.Max(1, minBananasForMash);
            return bananasAtCatch >= min ? CatchOutcome.MashEscape : CatchOutcome.GameOver;
        }
    }

    /// <summary>Result of one banana pickup (for events and tests).</summary>
    public struct BananaPickupResult
    {
        public int Healed;
        public int PeelsAdded;
        public int CurrencyAdded;
    }

    /// <summary>
    /// Bananas (health), peels and the run's banana currency. Pure C#: no Unity objects, no
    /// allocation after construction. Values from balance.json "health" and "peels".
    /// Rules (Lean GDD + decisions A1 and "Mob catch escape"):
    /// - Obstacle hit: lose the obstacle's damage (1). Reaching 0 = game over.
    /// - Mob catch: judged on bananas at the catch (CatchRules). The catch itself costs nothing;
    ///   a successful mash sets bananas to bananasAfterEscape.
    /// - Banana pickup: +bananaPickupHeal (max maxBananas), +bananaPickupPeels (max peels.maxCount),
    ///   +bananaPickupCurrency to the run's collected bananas, every time (even at full health).
    /// </summary>
    public sealed class HealthModel
    {
        private readonly HealthConfig _h;
        private readonly PeelsConfig _p;

        public int Bananas { get; private set; }
        public int MaxBananas => Math.Max(1, _h.maxBananas);
        public int Peels { get; private set; }
        public int MaxPeels => Math.Max(0, _p.maxCount);
        /// <summary>Banana currency earned this run.</summary>
        public int BananasCollected { get; private set; }
        public bool IsDead => Bananas <= 0;

        public HealthModel(HealthConfig health, PeelsConfig peels)
        {
            _h = health ?? new HealthConfig();
            _p = peels ?? new PeelsConfig();
            Reset();
        }

        public void Reset()
        {
            Bananas = Clamp(_h.startBananas, 1, MaxBananas);
            Peels = Clamp(_p.startCount, 0, MaxPeels);
            BananasCollected = 0;
        }

        /// <summary>Obstacle or pigeon hit. damage &lt;= 0 uses health.obstacleDamage.</summary>
        public HitResult ApplyObstacleHit(int damage)
        {
            if (damage <= 0) damage = _h.obstacleDamage;
            if (damage <= 0) return HitResult.Ignored;
            Bananas = Math.Max(0, Bananas - damage);
            return Bananas <= 0 ? HitResult.GameOver : HitResult.Damaged;
        }

        /// <summary>The mob reached Gerald: mash or game over, judged on bananas right now.</summary>
        public CatchOutcome ResolveCatch() => CatchRules.Resolve(Bananas, _h.mashEscapeMinBananasAtCatch);

        /// <summary>Mash succeeded: bananas become health.bananasAfterEscape.</summary>
        public void ApplyEscapeSuccess() => Bananas = Clamp(_h.bananasAfterEscape, 1, MaxBananas);

        public BananaPickupResult ApplyBananaPickup()
        {
            var r = new BananaPickupResult();
            int heal = Math.Max(0, Math.Min(_h.bananaPickupHeal, MaxBananas - Bananas));
            Bananas += heal;
            r.Healed = heal;

            int peels = Math.Max(0, Math.Min(_h.bananaPickupPeels, MaxPeels - Peels));
            Peels += peels;
            r.PeelsAdded = peels;

            int cur = Math.Max(0, _h.bananaPickupCurrency);
            BananasCollected += cur;
            r.CurrencyAdded = cur;
            return r;
        }

        /// <summary>Spend one peel. False if none left.</summary>
        public bool TryUsePeel()
        {
            if (Peels <= 0) return false;
            Peels--;
            return true;
        }

        /// <summary>Test / debug helper.</summary>
        public void SetBananas(int value) => Bananas = Clamp(value, 0, MaxBananas);

        private static int Clamp(int v, int min, int max) => v < min ? min : (v > max ? max : v);
    }
}
