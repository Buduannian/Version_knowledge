using System;

namespace movecard.Domain.Motion
{
    /// <summary>图像坐标，单位像素。Row=行(y)，Col=列(x)，与 HALCON 约定一致。</summary>
    public struct ImagePoint : IEquatable<ImagePoint>
    {
        public ImagePoint(double row, double col)
        {
            Row = row;
            Col = col;
        }

        public double Row { get; }
        public double Col { get; }

        public bool Equals(ImagePoint other)
        {
            return Row.Equals(other.Row) && Col.Equals(other.Col);
        }

        public override bool Equals(object obj)
        {
            return obj is ImagePoint other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return (Row.GetHashCode() * 397) ^ Col.GetHashCode();
            }
        }

        public override string ToString()
        {
            return string.Format("(Row={0:F3}, Col={1:F3})", Row, Col);
        }

        public static bool operator ==(ImagePoint left, ImagePoint right) => left.Equals(right);
        public static bool operator !=(ImagePoint left, ImagePoint right) => !left.Equals(right);
    }
}
