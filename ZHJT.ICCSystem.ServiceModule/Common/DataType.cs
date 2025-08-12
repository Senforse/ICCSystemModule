using System.ComponentModel;

// 数据类型
namespace ZHJT.ICCSystem.ServiceModule.Common
{
    public enum DataType
    {
        [DefaultValue("")]
        Empty = 0,
        [DefaultValue("")]
        Object = 1,
        [DefaultValue("")]
        DBNull = 2,
        [DefaultValue(false)]
        Boolean = 3,
        [DefaultValue(0)]
        Char = 4,
        [DefaultValue(0)]
        SByte = 5,
        [DefaultValue(0)]
        Byte = 6,
        [DefaultValue(0)]
        Int16 = 7,
        [DefaultValue(0)]
        UInt16 = 8,
        [DefaultValue(0)]
        Int32 = 9,
        [DefaultValue(0)]
        UInt32 = 10,
        [DefaultValue(0)]
        Int64 = 11,
        [DefaultValue(0)]
        UInt64 = 12,
        [DefaultValue(0f)]
        Single = 13,
        [DefaultValue(0.0)]
        Double = 14,
        [DefaultValue(0f)]
        Decimal = 15,
        [DefaultValue("")]
        DateTime = 16,
        [DefaultValue("")]
        String = 18,
        [DefaultValue("")]
        UserTimeSpan = 19,
        [DefaultValue("")]
        TimeSpan = 20,
        [DefaultValue("")]
        UserDate1601 = 21,
        [DefaultValue("")]
        HourDisplaySec = 22,
        [DefaultValue("")]
        Growth = 23,
        [DefaultValue("")]
        String2 = 24,
        [DefaultValue("")]
        String3 = 25,
        [DefaultValue("")]
        BcdVariable = 26
    }

}

