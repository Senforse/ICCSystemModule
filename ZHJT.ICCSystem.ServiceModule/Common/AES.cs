using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace ZHJT.ICCSystem.ServiceModule.Common
{
	public class AES
	{
		public static string AESEncrypt(string EncryptString, string encryptKey)
		{
			return Convert.ToBase64String(AESEncrypt(Encoding.Default.GetBytes(EncryptString), encryptKey));
		}

		public static byte[] AESEncrypt(byte[] encryptByte, string encryptKey)
		{
			if (encryptByte.Length == 0)
			{
				throw new Exception("明文不得为空");
			}
			if (string.IsNullOrEmpty(encryptKey))
			{
				throw new Exception("密钥不得为空");
			}
			byte[] rgbIV = Convert.FromBase64String("Rkb4jvUy/ye7Cd7k89QQgQ==");
			byte[] rgbSalt = Convert.FromBase64String("gsf4jvkyhye5/d7k8OrLgM==");
			Rijndael rijndael = Rijndael.Create();
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				PasswordDeriveBytes passwordDeriveBytes = new PasswordDeriveBytes(encryptKey, rgbSalt);
				ICryptoTransform transform = rijndael.CreateEncryptor(passwordDeriveBytes.GetBytes(32), rgbIV);
				CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
				cryptoStream.Write(encryptByte, 0, encryptByte.Length);
				cryptoStream.FlushFinalBlock();
				byte[] result = memoryStream.ToArray();
				memoryStream.Close();
				memoryStream.Dispose();
				cryptoStream.Close();
				cryptoStream.Dispose();
				return result;
			}
			catch (IOException ex)
			{
				throw ex;
			}
			catch (CryptographicException ex2)
			{
				throw ex2;
			}
			catch (ArgumentException ex3)
			{
				throw ex3;
			}
			catch (Exception ex4)
			{
				throw ex4;
			}
			finally
			{
				rijndael.Clear();
			}
		}

		public static string AESDecrypt(string DecryptString, string decryptKey)
		{
			return Convert.ToBase64String(AESDecrypt(Encoding.Default.GetBytes(DecryptString), decryptKey));
		}

		public static byte[] AESDecrypt(byte[] decryptByte, string decryptKey)
		{
			if (decryptByte.Length == 0)
			{
				throw new Exception("密文不得为空");
			}
			if (string.IsNullOrEmpty(decryptKey))
			{
				throw new Exception("密钥不得为空");
			}
			byte[] rgbIV = Convert.FromBase64String("Rkb4jvUy/ye7Cd7k89QQgQ==");
			byte[] rgbSalt = Convert.FromBase64String("gsf4jvkyhye5/d7k8OrLgM==");
			Rijndael rijndael = Rijndael.Create();
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				PasswordDeriveBytes passwordDeriveBytes = new PasswordDeriveBytes(decryptKey, rgbSalt);
				ICryptoTransform transform = rijndael.CreateDecryptor(passwordDeriveBytes.GetBytes(32), rgbIV);
				CryptoStream cryptoStream = new CryptoStream(memoryStream, transform, CryptoStreamMode.Write);
				cryptoStream.Write(decryptByte, 0, decryptByte.Length);
				cryptoStream.FlushFinalBlock();
				byte[] result = memoryStream.ToArray();
				memoryStream.Close();
				memoryStream.Dispose();
				cryptoStream.Close();
				cryptoStream.Dispose();
				return result;
			}
			catch (IOException ex)
			{
				throw ex;
			}
			catch (CryptographicException ex2)
			{
				throw ex2;
			}
			catch (ArgumentException ex3)
			{
				throw ex3;
			}
			catch (Exception ex4)
			{
				throw ex4;
			}
			finally
			{
				rijndael.Clear();
			}
		}
	}
}