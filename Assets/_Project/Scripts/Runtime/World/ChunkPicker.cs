using System.Collections.Generic;
using Gerald.Config;
using Gerald.Core;

namespace Gerald.World
{
    /// <summary>
    /// Picks the next chunk for the endless spawner (pure logic, EditMode-tested).
    /// Rules from balance.json "spawn" and balance-notes section 10:
    /// - Eligible: distance >= chunk.minDistanceM and every obstacle allowed in the section.
    /// - Tier rolled from the section's weights, over tiers that have an eligible chunk.
    /// - After a hard chunk (breatherAfterHard), only easy or breather; and never more
    ///   than maxHardInRow hard chunks in a row.
    /// - No chunk repeats within the last max(noRepeatWindow, minChunksBetweenSame) picks;
    ///   if that empties a tier, the no-repeat rule is ignored for that pick.
    /// - Within a tier, uniform.
    /// Uses one RunRandom so the same seed gives the same order.
    /// Allocation-free after construction.
    /// </summary>
    public sealed class ChunkPicker
    {
        private readonly ChunkDef[] _chunks;
        private readonly ChunkTier[] _tiers;
        private readonly SpawnConfig _rules;
        private readonly int[] _history;     // ring buffer of chunk indices
        private int _historyCount;
        private int _historyHead;
        private int _hardInRow;
        private bool _lastWasHard;

        private readonly List<int> _candidates;
        private readonly float[] _tierWeights = new float[ChunkTiers.Count];

        public ChunkDef LastPicked { get; private set; }
        public ChunkTier LastTier { get; private set; }

        public ChunkPicker(ChunkDef[] chunks, SpawnConfig rules)
        {
            _chunks = chunks ?? new ChunkDef[0];
            _rules = rules ?? new SpawnConfig();
            _tiers = new ChunkTier[_chunks.Length];
            for (int i = 0; i < _chunks.Length; i++)
                ChunkTiers.TryParse(_chunks[i] != null ? _chunks[i].tier : null, out _tiers[i]);
            int window = System.Math.Max(1, System.Math.Max(_rules.noRepeatWindow, _rules.minChunksBetweenSame));
            _history = new int[window];
            _candidates = new List<int>(_chunks.Length);
        }

        public void Reset()
        {
            _historyCount = 0;
            _historyHead = 0;
            _hardInRow = 0;
            _lastWasHard = false;
            LastPicked = null;
        }

        /// <summary>Pick the next chunk. Returns null only if no chunk is eligible at all.</summary>
        public ChunkDef Pick(SectionDef section, float distance, RunRandom rng)
        {
            bool restrictAfterHard = _lastWasHard && _rules.breatherAfterHard;
            bool hardBlocked = _hardInRow >= System.Math.Max(1, _rules.maxHardInRow);

            // Tier weights for tiers with at least one eligible chunk (ignoring no-repeat).
            float total = 0f;
            for (int t = 0; t < ChunkTiers.Count; t++)
            {
                var tier = (ChunkTier)t;
                float w = ChunkTiers.Weight(section, tier);
                if (tier == ChunkTier.Hard && hardBlocked) w = 0f;
                if (restrictAfterHard && (tier == ChunkTier.Medium || tier == ChunkTier.Hard)) w = 0f;
                if (w > 0f && !AnyEligible(tier, section, distance)) w = 0f;
                _tierWeights[t] = w;
                total += w;
            }

            int chosenTier = -1;
            if (total > 0f)
            {
                float roll = rng.NextFloat() * total;
                for (int t = 0; t < ChunkTiers.Count; t++)
                {
                    if (_tierWeights[t] <= 0f) continue;
                    chosenTier = t;
                    if (roll < _tierWeights[t]) break;
                    roll -= _tierWeights[t];
                }
            }

            // Fallbacks: a breather or easy chunk, then anything eligible.
            if (chosenTier < 0)
            {
                if (AnyEligible(ChunkTier.Breather, section, distance)) chosenTier = (int)ChunkTier.Breather;
                else if (AnyEligible(ChunkTier.Easy, section, distance)) chosenTier = (int)ChunkTier.Easy;
            }

            int pick = chosenTier >= 0
                ? PickInTier((ChunkTier)chosenTier, section, distance, rng)
                : PickAny(section, distance, rng);
            if (pick < 0) return null;

            Remember(pick);
            return _chunks[pick];
        }

        private int PickInTier(ChunkTier tier, SectionDef section, float distance, RunRandom rng)
        {
            Collect(tier, true, section, distance, true);
            if (_candidates.Count == 0) Collect(tier, true, section, distance, false);
            if (_candidates.Count == 0) return -1;
            return _candidates[rng.Range(0, _candidates.Count)];
        }

        private int PickAny(SectionDef section, float distance, RunRandom rng)
        {
            Collect(ChunkTier.Easy, false, section, distance, true);
            if (_candidates.Count == 0) Collect(ChunkTier.Easy, false, section, distance, false);
            if (_candidates.Count == 0) return -1;
            return _candidates[rng.Range(0, _candidates.Count)];
        }

        private void Collect(ChunkTier tier, bool matchTier, SectionDef section, float distance, bool noRepeat)
        {
            _candidates.Clear();
            for (int i = 0; i < _chunks.Length; i++)
            {
                if (matchTier && _tiers[i] != tier) continue;
                if (!IsEligible(i, section, distance)) continue;
                if (noRepeat && InHistory(i)) continue;
                _candidates.Add(i);
            }
        }

        private bool AnyEligible(ChunkTier tier, SectionDef section, float distance)
        {
            for (int i = 0; i < _chunks.Length; i++)
                if (_tiers[i] == tier && IsEligible(i, section, distance)) return true;
            return false;
        }

        /// <summary>Distance gate plus "every obstacle allowed in this section".</summary>
        public bool IsEligible(int chunkIndex, SectionDef section, float distance)
        {
            ChunkDef c = _chunks[chunkIndex];
            if (c == null || distance < c.minDistanceM) return false;
            for (int j = 0; j < c.obstacles.Length; j++)
                if (!section.Allows(c.obstacles[j].obstacleId)) return false;
            return true;
        }

        private bool InHistory(int chunkIndex)
        {
            for (int k = 0; k < _historyCount; k++)
                if (_history[k] == chunkIndex) return true;
            return false;
        }

        private void Remember(int chunkIndex)
        {
            _history[_historyHead] = chunkIndex;
            _historyHead = (_historyHead + 1) % _history.Length;
            if (_historyCount < _history.Length) _historyCount++;

            LastPicked = _chunks[chunkIndex];
            LastTier = _tiers[chunkIndex];
            _lastWasHard = LastTier == ChunkTier.Hard;
            _hardInRow = _lastWasHard ? _hardInRow + 1 : 0;
        }
    }
}
