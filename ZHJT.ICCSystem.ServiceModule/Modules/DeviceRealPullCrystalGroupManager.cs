using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZHJT.ICCSystem.ServiceModule.Modules
{
    internal class DeviceRealPullCrystalGroupManager
    {
        private List<OneDeviceRealPullCrystal> _deviceRealPullCrystals;

        private int _crownBrokenCount;

        public string StationName { get; set; }

        public int RunCount
        {
            get
            {
                return _deviceRealPullCrystals.Count((OneDeviceRealPullCrystal p) => p.IsOnline());
            }
        }

        public int DiameterCount
        {
            get
            {
                return _deviceRealPullCrystals.Count((OneDeviceRealPullCrystal p) => p.ModeId == 11);
            }
        }

        public int CrownBrokenCount
        {
            get
            {
                return _crownBrokenCount;
            }
            set
            {
                _crownBrokenCount = value;
            }
        }

        public int WeldCount
        {
            get
            {
                return _deviceRealPullCrystals.Count((OneDeviceRealPullCrystal p) => p.ModeId == 5);
            }
        }

        public int NeckCount
        {
            get
            {
                return _deviceRealPullCrystals.Count((OneDeviceRealPullCrystal p) => p.ModeId == 7);
            }
        }

        public int CrownCount
        {
            get
            {
                return _deviceRealPullCrystals.Count((OneDeviceRealPullCrystal p) => p.ModeId == 9);
            }
        }

        public int NeckAmount { get; set; }

        public int DiameterTakeOutCount { get; set; }

        public int DiameterWindUpCount { get; set; }

        public int DiameterMeltBackCount { get; set; }

        public int PolycrystallineCount { get; set; }

        public int NeckToManualCount { get; set; }

        public int HangingMaterialCount { get; set; }

        public DeviceRealPullCrystalGroupManager(List<int> deviceIds, string stationName, int startHour, int startMinute)
        {
            StationName = stationName;
            DateTime nextTime = ((DateTime.Now < DateTime.Today + new TimeSpan(0, startHour, startMinute, 0)) ? (DateTime.Today + new TimeSpan(0, startHour, startMinute, 0)) : ((!(DateTime.Now > DateTime.Today + new TimeSpan(0, startHour + 12, startMinute, 0))) ? (DateTime.Today + new TimeSpan(0, startHour + 12, startMinute, 0)) : (DateTime.Today + new TimeSpan(1, startHour, startMinute, 0))));
            _deviceRealPullCrystals = new List<OneDeviceRealPullCrystal>();
            foreach (int deviceId in deviceIds)
            {
                OneDeviceRealPullCrystal item = new OneDeviceRealPullCrystal(deviceId, nextTime);
                _deviceRealPullCrystals.Add(item);
            }
        }

        public Dictionary<string, string> GetJsonString()
        {
            return new Dictionary<string, string>
            {
                { "StationName", StationName },
                {
                    "RunCount",
                    RunCount.ToString()
                },
                {
                    "DiameterCount",
                    DiameterCount.ToString()
                },
                {
                    "CrownBrokenCount",
                    CrownBrokenCount.ToString()
                },
                {
                    "DiameterBrokenCount",
                    (DiameterMeltBackCount + DiameterTakeOutCount).ToString()
                },
                {
                    "WeldCount",
                    WeldCount.ToString()
                },
                {
                    "NeckCount",
                    NeckCount.ToString()
                },
                {
                    "CrownCount",
                    CrownCount.ToString()
                },
                {
                    "NeckAmount",
                    NeckAmount.ToString()
                },
                {
                    "DiameterTakeOutCount",
                    DiameterTakeOutCount.ToString()
                },
                {
                    "DiameterMeltBackCount",
                    DiameterMeltBackCount.ToString()
                },
                {
                    "NeckToManualCount",
                    NeckToManualCount.ToString()
                },
                {
                    "DiameterWindUpCount",
                    DiameterWindUpCount.ToString()
                },
                {
                    "PolycrystallineCount",
                    PolycrystallineCount.ToString()
                },
                {
                    "HangingMaterialCount",
                    HangingMaterialCount.ToString()
                }
            };
        }
    }
}
