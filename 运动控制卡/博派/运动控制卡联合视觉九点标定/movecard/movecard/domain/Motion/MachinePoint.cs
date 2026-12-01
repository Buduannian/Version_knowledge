using System;

namespace movecard.Domain.Motion
{
    /// <summary>机械坐标，单位 mm。Z 可省略。</summary>
    public struct MachinePoint : IEquatable<MachinePoint>
    {
        public MachinePoint(double x, double y, double z = 0.0)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public double X { get; }
        public double Y { get; }
        public double Z { get; }

        public bool Equals(MachinePoint other)
        {
            return X.Equals(other.X) && Y.Equals(other.Y) && Z.Equals(other.Z);
        }

        public override bool Equals(object obj)
        {
            return obj is MachinePoint other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = X.GetHashCode();
                hash = (hash * 397) ^ Y.GetHashCode();
                hash = (hash * 397) ^ Z.GetHashCode();
                return hash;
            }
        }

        public override string ToString()
        {
            return string.Format("({0:F3}, {1:F3}, {2:F3})", X, Y, Z);
        }

        public static bool operator ==(MachinePoint left, MachinePoint right) => left.Equals(right);
        public static bool operator !=(MachinePoint left, MachinePoint right) => !left.Equals(right);
    }
}
