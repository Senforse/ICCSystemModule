using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.ServiceModule.Base.Interface
{
    public interface IDataParamVarId
    {
        int ModeVarId { get; }

        int SubModeVarId { get; }

        int LotNoVarId { get; }

        int RecipeNameVarId { get; }
    }
}
