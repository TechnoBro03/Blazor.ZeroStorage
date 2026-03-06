namespace Blazor.ZeroStorage;

using System.Numerics;
using System.Text;

/// <summary>Convert extension methods for Base58 encoding and decoding.</summary>
public static class ConvertExtensions
{
	/// <summary>
	/// 	The standard Base58 alphabet, which includes digits and letters but excludes characters that can be easily confused (0, O, I, l).
	/// </summary>
	private const string Alphabet = "123456789ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz";

	extension(Convert)
	{
		/// <summary>Decodes the given Base58 string into a byte array.</summary>
		/// <param name="value">The Base58 string to decode.</param>
		/// <returns>The decoded byte array.</returns>
		/// <exception cref="FormatException">Thrown when the input string contains invalid Base58 characters.</exception>
		public static byte[] FromBase58String(string value)
		{
			if (string.IsNullOrEmpty(value)) return [];

			int leadingOnes = 0;
			for (; leadingOnes < value.Length && value[leadingOnes] == '1'; leadingOnes++);

			var intData = BigInteger.Zero;
			foreach (char c in value)
			{
				int digit = Alphabet.IndexOf(c);
				if (digit < 0) throw new FormatException($"Invalid Base58 character: {c}");
				intData = intData * 58 + digit;
			}

			var bytes = intData.ToByteArray().Reverse().SkipWhile(b => b == 0);
			return [..Enumerable.Repeat((byte)0, leadingOnes), ..bytes];
		}

		/// <summary>Encodes the given byte array into a Base58 string.</summary>
		/// <param name="value">The byte array to encode.</param>
		/// <returns>The Base58-encoded string.</returns>
		public static string ToBase58String(byte[] value)
		{
			if (value == null || value.Length == 0) return string.Empty;

			// Leading zeros are represented as '1' in Base58
			int leadingZeros = 0;
			for (; leadingZeros < value.Length && value[leadingZeros] == 0; leadingZeros++);

			// Ensure endianness for BigInteger (little-endian with a leading zero byte)
			var intData = new BigInteger(value.Reverse().Concat(new byte[] { 0 }).ToArray());

			var result = new StringBuilder();
			while (intData > 0)
			{
				intData = BigInteger.DivRem(intData, 58, out BigInteger remainder);
				result.Insert(0, Alphabet[(int)remainder]);
			}

			return $"{new string('1', leadingZeros)}{result}";
		}
	}
}