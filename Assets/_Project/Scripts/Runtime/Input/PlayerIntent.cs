namespace Gerald.Controls
{
    /// <summary>
    /// What the player asked for, independent of how (touch, keyboard, test, bot).
    /// </summary>
    public enum PlayerIntent
    {
        None,
        /// <summary>Tap: jump on the ground, double jump in the air. Also a mash tap later.</summary>
        Jump,
        /// <summary>Swipe down: slide on the ground, fast drop into a slide in the air.</summary>
        SlideOrDrop,
        /// <summary>Throw button: throw the held throwable, if any.</summary>
        Throw,
        /// <summary>Peel button (step 3/5).</summary>
        DropPeel,
    }

    /// <summary>Anything that consumes intents: Gerald's controller, later the mash screen or tutorial.</summary>
    public interface IPlayerIntentSink
    {
        void OnIntent(PlayerIntent intent);
    }
}
