using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.ServiceModule.Common
{
    public class MathHelper
    {
        public static float Average(List<float> sourceLst)
        {
            if (sourceLst == null || sourceLst.Count == 0)
            {
                return 0f;
            }
            return sourceLst.Sum() / (float)sourceLst.Count;
        }
    }
}
