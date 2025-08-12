namespace ZHJT.ICCSystem.ServiceModule.Common
{ 
	public static class CrystalDataHelper
	{
		public static bool IsDiameterBroken(int proMode)
		{
			switch (proMode)
			{
			default:
				return true;
			case 12:
			case 13:
			case 52:
			case 53:
			case 57:
				return false;
			}
		}
	}
}