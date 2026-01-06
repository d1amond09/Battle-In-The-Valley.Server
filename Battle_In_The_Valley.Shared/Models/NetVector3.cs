using System;

namespace Battle_In_The_Valley.Shared.Models
{
	[Serializable]
	public struct NetVector3
	{
		public float X, Y, Z;

		public NetVector3(float x, float y, float z)
		{
			X = x;
			Y = y;
			Z = z;
		}

		public static NetVector3 Zero => new NetVector3(0, 0, 0);

		public static float Distance(NetVector3 a, NetVector3 b)
		{
			float dx = a.X - b.X;
			float dy = a.Y - b.Y;
			float dz = a.Z - b.Z;
			return (float)Math.Sqrt(dx * dx + dy * dy + dz * dz);
		}

		public static NetVector3 Lerp(NetVector3 a, NetVector3 b, float t)
		{
			t = Math.Max(0, Math.Min(1, t));
			return new NetVector3(
				a.X + (b.X - a.X) * t,
				a.Y + (b.Y - a.Y) * t,
				a.Z + (b.Z - a.Z) * t
			);
		}

		public static NetVector3 operator +(NetVector3 a, NetVector3 b) => new NetVector3(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
		public static NetVector3 operator -(NetVector3 a, NetVector3 b) => new NetVector3(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
		public static NetVector3 operator *(NetVector3 a, float d) => new NetVector3(a.X * d, a.Y * d, a.Z * d);
	}

}

