using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP6.FirstProject
{
    internal class _3DPoint:IComparable< _3DPoint?>,ICloneable
    {
        #region properties
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        #endregion
        #region constructors
        public _3DPoint(double x,double y,double z)
        {
            X = x;
            Y = y;
            Z = z;
        }
        public _3DPoint(double value) : this(value, value, value)
        {

        }
        public _3DPoint() : this(0)
        {

        }
        #endregion
        #region methods
        public override string ToString()
        {
            return $"Point Coordinates: ({X},{Y},{Z})";
        }

        public int CompareTo(_3DPoint? other)
        {
           if(other == null) return 1; // Always greater than null
           int va1 = X.CompareTo(other.X);
            if (va1 != 0) return va1;
            int va2 = Y.CompareTo(other.Y);
            if (va2 != 0) return va2;
            return Z.CompareTo(other.Z);

        }

        public object Clone()
        {
            return new _3DPoint(this.X, this.Y, this.Z);
        }
        #endregion
        #region operator overloads
        public static bool operator ==(_3DPoint? p1, _3DPoint? p2)
        { 
            if(p1 is null||p2 is null)return false;
            return (p1.X == p2.X) && (p1.Y == p2.Y) && (p1.Z == p2.Z);
        }
        public static bool operator !=(_3DPoint p1, _3DPoint p2)
        {
            return !((p1.X == p2.X) && (p1.Y == p2.Y) && (p1.Z == p2.Z));
        }
        #endregion
    }
}
