namespace ZHJT.ICCSystem.ServiceModule.Modules
{
	public class CraftParam
	{
		public int DevSize { get; set; }

		public string HotType { get; set; }

		public int MinValue { get; set; }

		public int MaxValue { get; set; }

		public int PoliceValue { get; set; }

		public bool IsMacth(double weight, string paramName)
		{
			if (weight < (double)MinValue || weight > (double)MaxValue)
			{
				return false;
			}
			return paramName.Contains(PoliceValue.ToString());
		}
	}
}
