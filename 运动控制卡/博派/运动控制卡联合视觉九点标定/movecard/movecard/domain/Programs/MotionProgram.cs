using System;
using System.Collections.Generic;

namespace movecard.Domain.Programs
{
    /// <summary>一个可执行的运动程序。</summary>
    public sealed class MotionProgram
    {
        public MotionProgram(string name, int version, IReadOnlyList<MotionSegment> segments)
        {
            Name = name ?? string.Empty;
            Version = version;
            Segments = segments ?? throw new ArgumentNullException(nameof(segments));
        }

        public string Name { get; }
        public int Version { get; }
        public IReadOnlyList<MotionSegment> Segments { get; }
    }
}
