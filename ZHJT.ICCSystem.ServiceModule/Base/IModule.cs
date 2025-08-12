using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.ServiceModule.Base
{
    public interface IModule
    {
        string EnableConfigName { get; }

        void StartWork();

        void StopWork();
    }
}
