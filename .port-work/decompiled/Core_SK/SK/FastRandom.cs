using System;

namespace SK;

public class FastRandom
{
	private const double REAL_UNIT_INT = 4.656612873077393E-10;

	private const double REAL_UNIT_UINT = 2.3283064365386963E-10;

	private const uint Y = 842502087u;

	private const uint Z = 3579807591u;

	private const uint W = 273326509u;

	private uint x;

	private uint y;

	private uint z;

	private uint w;

	private uint bitBuffer;

	private uint bitMask = 1u;

	public FastRandom()
	{
		Reinitialise(Environment.TickCount);
	}

	public void Reinitialise(int seed)
	{
		x = (uint)seed;
		y = 842502087u;
		z = 3579807591u;
		w = 273326509u;
	}

	public int Next(int upperBound)
	{
		if (upperBound < 0)
		{
			throw new ArgumentOutOfRangeException("upperBound", upperBound, "upperBound must be >=0");
		}
		uint num = x ^ (x << 11);
		x = y;
		y = z;
		z = w;
		return (int)(4.656612873077393E-10 * (double)(int)(0x7FFFFFFF & (w = w ^ (w >> 19) ^ (num ^ (num >> 8)))) * (double)upperBound);
	}

	public int Next(int lowerBound, int upperBound)
	{
		if (lowerBound > upperBound)
		{
			throw new ArgumentOutOfRangeException("upperBound", upperBound, "upperBound must be >=lowerBound");
		}
		uint num = x ^ (x << 11);
		x = y;
		y = z;
		z = w;
		int num2 = upperBound - lowerBound;
		if (num2 < 0)
		{
			return lowerBound + (int)(2.3283064365386963E-10 * (double)(w = w ^ (w >> 19) ^ (num ^ (num >> 8))) * (double)((long)upperBound - (long)lowerBound));
		}
		return lowerBound + (int)(4.656612873077393E-10 * (double)(int)(0x7FFFFFFF & (w = w ^ (w >> 19) ^ (num ^ (num >> 8)))) * (double)num2);
	}

	public bool NextBool()
	{
		if (bitMask == 1)
		{
			uint num = x ^ (x << 11);
			x = y;
			y = z;
			z = w;
			bitBuffer = (w = w ^ (w >> 19) ^ (num ^ (num >> 8)));
			bitMask = 2147483648u;
			return (bitBuffer & bitMask) == 0;
		}
		return (bitBuffer & (bitMask >>= 1)) == 0;
	}
}


