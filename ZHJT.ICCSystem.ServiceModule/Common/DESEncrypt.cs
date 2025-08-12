using System;
using System.Security.Cryptography;
using System.Text;

namespace ZHJT.ICCSystem.ServiceModule.Common
{
	public class DESEncrypt
	{
		public static string Encrypt(string original)
		{
			return Encrypt(original, "XandM");
		}

		public static string Decrypt(string original)
		{
			return Decrypt(original, "XandM", Encoding.Unicode);
		}

		public static string Encrypt(string original, string key)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(original);
			byte[] bytes2 = Encoding.Unicode.GetBytes(key);
			return Convert.ToBase64String(Encrypt(bytes, bytes2));
		}

		public static string Decrypt(string original, string key)
		{
			return Decrypt(original, key, Encoding.Unicode);
		}

		public static string Decrypt(string encrypted, string key, Encoding encoding)
		{
			byte[] encrypted2 = Convert.FromBase64String(encrypted);
			byte[] bytes = Encoding.Unicode.GetBytes(key);
			return encoding.GetString(Decrypt(encrypted2, bytes));
		}

		public static byte[] Decrypt(byte[] encrypted)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("XandM");
			return Decrypt(encrypted, bytes);
		}

		public static byte[] Encrypt(byte[] original)
		{
			byte[] bytes = Encoding.Unicode.GetBytes("XandM");
			return Encrypt(original, bytes);
		}

		public static byte[] MakeMD5(byte[] original)
		{
			MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
			return mD5CryptoServiceProvider.ComputeHash(original);
		}

		public static byte[] Encrypt(byte[] original, byte[] key)
		{
			TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider = new TripleDESCryptoServiceProvider();
			tripleDESCryptoServiceProvider.Key = MakeMD5(key);
			tripleDESCryptoServiceProvider.Mode = CipherMode.ECB;
			return tripleDESCryptoServiceProvider.CreateEncryptor().TransformFinalBlock(original, 0, original.Length);
		}

		public static byte[] Decrypt(byte[] encrypted, byte[] key)
		{
			TripleDESCryptoServiceProvider tripleDESCryptoServiceProvider = new TripleDESCryptoServiceProvider();
			tripleDESCryptoServiceProvider.Key = MakeMD5(key);
			tripleDESCryptoServiceProvider.Mode = CipherMode.ECB;
			return tripleDESCryptoServiceProvider.CreateDecryptor().TransformFinalBlock(encrypted, 0, encrypted.Length);
		}
	}
}