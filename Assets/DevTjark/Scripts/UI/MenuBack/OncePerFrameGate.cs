namespace MenuBack
{
    /// <summary>
    /// Lets one call through per frame. Esc fires both the Pause action and UI Cancel,
    /// so without this one press would go back two levels.
    /// </summary>
    public sealed class OncePerFrameGate
    {
        private int lastFrame = -1;

        public bool TryPass(int _frame)
        {
            if (_frame == lastFrame) return false;
            lastFrame = _frame;
            return true;
        }
    }
}
