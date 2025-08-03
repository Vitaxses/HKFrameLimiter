using System;

namespace FrameLimiter
{
    [Serializable]
    public class GlobalSettings
    {
        public int FramesPerSecond = -1; // -1 is unlimted (aka the default)
    }
}