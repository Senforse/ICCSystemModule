using System;
using System.Collections.Generic;
using System.Linq;

namespace ZHJT.ICCSystem.ServiceModule.Data
{
	public class LotDataModel
	{
		public int DeviceId { get; set; }

		public string LotNo { get; set; }

		public DateTime StartTime { get; set; }

		public DateTime EndTime { get; set; }

		public int RunTime => (int)(EndTime - StartTime).TotalMinutes;

		public int WeldCount { get; set; }

		public int NeckCount { get; set; }

		public int CrownCount { get; set; }

		public int DiameterCount { get; set; }

		public int TailCount { get; set; }

		public int HeatTime { get; set; }

		public int PumpTime { get; set; }

		public int MeltTime { get; set; }

		public int WeldTime { get; set; }

		public int NeckTime { get; set; }

		public int CrownTime { get; set; }

		public int DiameterTime { get; set; }

		public int TailTime { get; set; }

		public int ManualTime { get; set; }

		public double DiameterRatio
		{
			get
			{
				if (RunTime <= 0)
				{
					return 0.0;
				}
				return Math.Round((double)DiameterTime / (double)RunTime, 3);
			}
		}

		public double MaxLength => 3200.0;

		public int WholeCount
		{
			get
			{
				if (SeedLengthDatas == null || SeedLengthDatas.Count == 0)
				{
					return 0;
				}
				return SeedLengthDatas.Count((SeedLengthDatas p) => p.SeedLength >= 3200.0);
			}
		}

		public List<RecastDatas> RecastDatas { get; set; }

		public List<SeedLengthDatas> SeedLengthDatas { get; set; }
	}
}