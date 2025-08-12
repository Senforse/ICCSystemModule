using System;
using ZHJT.ICCSystem.ServiceModule.Base;
using ZHJT.ICCSystem.ServiceModule.Common;

namespace ZHJT.ICCSystem.ServiceModule.Data
{
	[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
	public class RPRecordAttribute : Attribute
	{
		public int VariableId { get; set; }

		public ParamVarId ParamVarId { get; set; }

		public string VariableString { get; set; }

		public bool IsVariale { get; set; } = true;


		public RPRecordType RecordType { get; set; }

		public int Accuracy { get; set; } = 2;


		public DataTypeEnum DataType { get; set; } = (DataTypeEnum)14;


		public RPRecordAttribute(ParamVarId paramVarId, RPRecordType recordType)
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			VariableId = (int)paramVarId;
			ParamVarId = paramVarId;
			RecordType = recordType;
		}
	}
}
