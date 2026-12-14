using Gerald.Config;

namespace Gerald.Rules
{
    public enum LidPhase
    {
        Out,
        Back,
        Done,
    }

    /// <summary>
    /// Trash lid boomerang flight (decisions A7, balance.json "lid"). Pure C#.
    /// X is metres ahead of Gerald's centre (he keeps running, so speeds are relative to him).
    /// Out at lid.outSpeed to lid.rangeM, then back at lid.returnSpeed until it reaches him.
    /// Y stays at the release height (feet + lid.throwHeight).
    /// </summary>
    public sealed class LidFlight
    {
        public float X { get; private set; }
        public float Y { get; private set; }
        public LidPhase Phase { get; private set; } = LidPhase.Done;
        public bool InFlight => Phase != LidPhase.Done;

        public void Launch(float startX, float y)
        {
            X = startX;
            Y = y;
            Phase = LidPhase.Out;
        }

        /// <summary>Non-piercing lids turn back on their first hit.</summary>
        public void TurnBack()
        {
            if (Phase == LidPhase.Out) Phase = LidPhase.Back;
        }

        public LidPhase Tick(float dt, LidConfig c)
        {
            if (Phase == LidPhase.Done || dt <= 0f) return Phase;
            if (Phase == LidPhase.Out)
            {
                X += c.outSpeed * dt;
                if (X >= c.rangeM)
                {
                    float extraTime = c.outSpeed > 0f ? (X - c.rangeM) / c.outSpeed : 0f;
                    X = c.rangeM - extraTime * c.returnSpeed;
                    Phase = LidPhase.Back;
                }
            }
            else
            {
                X -= c.returnSpeed * dt;
            }
            if (Phase == LidPhase.Back && X <= 0f)
            {
                X = 0f;
                Phase = LidPhase.Done;
            }
            return Phase;
        }

        public void Stop() => Phase = LidPhase.Done;
    }
}
