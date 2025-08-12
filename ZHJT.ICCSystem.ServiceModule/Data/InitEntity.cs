using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZHJT.ICCSystem.Base.DBAccess.Mysql.Entity;
using ZHJT.ICCSystem.Base.DBAccess.Mysql;

namespace ZHJT.ICCSystem.ServiceModule.Data
{
    public class InitEntity
    {
        private static InitEntity _instance;

        private static readonly object InstanceObj = new object();

        private List<AlarmEntity> _alarmNeedConfigs;

        private List<DeviceGroupEntity> _deviceGroupConfigs;

        private List<DeviceEntity> _deviceConfigs;

        //private List<DeviceTypeEntity> _deviceTypeConfigs;

        //private List<WorkshopEntity> _workshopConfigs;

        private List<VariableEntity> _variableConfigs;

        //private List<ThresholdAlarmEntity> _thresholdAlarmConfigs;

        private List<DiameterWeightEntity> _diameterWeightConfigs;

        //private List<HistoryGroupEntity> _historyGroupConfigs;

        //private List<HistoryGroupHeaderEntity> _historyGroupHeaderConfigs;

        private List<ParamConfigGroupHeaderEntity> _paramConfigGroupHeaderConfigs;

        private List<StationEntity> _stationConfigs;

        //private List<WorkTimeNodeEntity> _worktimeNodeConfigs;

        //private List<WorkTimeRecord> _worktimeRecordConfigs;

        //private List<AlarmTypeEntity> alarmTypeEntities;

        //private List<GrowthDescription> _growthDescriptions;

        //private List<ModeEntity> _modeLst;

        private Dictionary<int, string> _modeNameMap;

        //private Dictionary<int, Color> _modeColorMap;

        public static InitEntity Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (InstanceObj)
                    {
                        if (_instance == null)
                        {
                            _instance = new InitEntity();
                        }
                    }
                }
                return _instance;
            }
        }

        public List<AlarmEntity> AlarmConfigs
        {
            get
            {
                return _alarmNeedConfigs ?? (_alarmNeedConfigs = SqlSugarHelper.AlarmClient.GetList());
            }
        }

        public List<DeviceGroupEntity> DeviceGroupConfigs
        {
            get
            {
                if (_deviceGroupConfigs == null)
                {
                    _deviceGroupConfigs = (from p in SqlSugarHelper.DeviceGroupClient.AsQueryable()
                                           where p.Enable==1
                                           select p).ToList();
                }
                return _deviceGroupConfigs;
            }
        }

        public List<DeviceEntity> DeviceConfigs
        {
            get
            {
                return _deviceConfigs ?? (_deviceConfigs = (from p in SqlSugarHelper.DeviceClient.AsQueryable()
                                                            where DeviceGroupConfigs.Select((DeviceGroupEntity x) => x.Id).Contains(p.DeviceGroupId)
                                                            select p).ToList());
            }
        }

        //public List<DeviceTypeEntity> DeviceTypeConfigs
        //{
        //    get
        //    {
        //        return _deviceTypeConfigs ?? (_deviceTypeConfigs = SqlSugarHelper.DeviceTypeClient.GetList());
        //    }
        //}

        //public List<WorkshopEntity> WorkshopConfigs
        //{
        //    get
        //    {
        //        return _workshopConfigs ?? (_workshopConfigs = SqlSugarHelper.WorkShopClient.GetList());
        //    }
        //}

        //public List<VariableEntity> VariableConfigs
        //{
        //    get
        //    {
        //        return _variableConfigs ?? (_variableConfigs = SqlSugarHelper.VariableClient.GetList());
        //    }
        //}

        //public List<ThresholdAlarmEntity> ThresholdAlarmConfigs
        //{
        //    get
        //    {
        //        return _thresholdAlarmConfigs ?? (_thresholdAlarmConfigs = SqlSugarHelper.ThresholdAlarmClient.GetList());
        //    }
        //}

        public List<DiameterWeightEntity> DiameterWeightConfigs
        {
            get
            {
                return _diameterWeightConfigs ?? (_diameterWeightConfigs = SqlSugarHelper.DiameterWeightClient.GetList());
            }
        }

        //public List<HistoryGroupEntity> HistoryGroupConfigs
        //{
        //    get
        //    {
        //        return _historyGroupConfigs ?? (_historyGroupConfigs = SqlSugarHelper.HistoryGroupClient.GetList());
        //    }
        //}

        //public List<HistoryGroupHeaderEntity> HistoryGroupHeaderConfigs
        //{
        //    get
        //    {
        //        return _historyGroupHeaderConfigs ?? (_historyGroupHeaderConfigs = SqlSugarHelper.HistoryGroupHeaderClient.GetList());
        //    }
        //}

        public List<ParamConfigGroupHeaderEntity> ParamConfigGroupHeaderConfigs
        {
            get
            {
                //return _paramConfigGroupHeaderConfigs ?? (_paramConfigGroupHeaderConfigs = SqlSugarHelper.ParamConfigGroupHeaderClient.GetList());
                return SqlSugarHelper.ParamConfigGroupHeaderClient.GetList(); // 每次重新查
            }
        }

        public List<StationEntity> StationConfigs
        {
            get
            {
                return _stationConfigs ?? (_stationConfigs = SqlSugarHelper.StationClient.GetList());
            }
        }

        //public List<WorkTimeNodeEntity> WorktimeNodeConfigs
        //{
        //    get
        //    {
        //        return _worktimeNodeConfigs ?? (_worktimeNodeConfigs = SqlSugarHelper.WorktimeNodeClient.GetList());
        //    }
        //}

        //public List<WorkTimeRecord> WorktimeRecordConfigs
        //{
        //    get
        //    {
        //        return _worktimeRecordConfigs ?? (_worktimeRecordConfigs = SqlSugarHelper.WorktimeRecordClient.GetList());
        //    }
        //}

        //public List<AlarmTypeEntity> AlarmTypeConfigs
        //{
        //    get
        //    {
        //        return alarmTypeEntities ?? (alarmTypeEntities = SqlSugarHelper.AlarmTypeClient.GetList());
        //    }
        //}

        //public List<GrowthDescription> GrowthDescriptions
        //{
        //    get
        //    {
        //        return _growthDescriptions ?? (_growthDescriptions = SqlSugarHelper.GrowthDescriptionClient.GetList());
        //    }
        //}

        //public List<ModeEntity> ModeLst
        //{
        //    get
        //    {
        //        return _modeLst ?? (_modeLst = SqlSugarHelper.Db.Queryable<ModeEntity>().ToList());
        //    }
        //}

        //public Dictionary<int, string> ModeNameMap
        //{
        //    get
        //    {
        //        if (_modeNameMap == null)
        //        {
        //            _modeNameMap = ModeLst.ToDictionary((ModeEntity k) => k.Id, (ModeEntity v) => v.ModeName);
        //        }
        //        return _modeNameMap;
        //    }
        //}

        //public Dictionary<int, Color> ModeColorMap
        //{
        //    get
        //    {
        //        if (_modeColorMap == null)
        //        {
        //            _modeColorMap = ModeLst.ToDictionary((ModeEntity k) => k.Id, (ModeEntity v) => v.BackColor);
        //        }
        //        return _modeColorMap;
        //    }
        //}

        //public void RefreshDeviceConfigs()
        //{
        //    _deviceGroupConfigs = (from p in SqlSugarHelper.DeviceGroupClient.AsQueryable()
        //                           where p.Enable
        //                           select p).ToList();
        //    _deviceConfigs = (from p in SqlSugarHelper.DeviceClient.AsQueryable()
        //                      where DeviceGroupConfigs.Select((DeviceGroupEntity x) => x.Id).Contains(p.DeviceGroupId)
        //                      select p).ToList();
        //}

        //public string GetModeName(int modeId)
        //{
        //    if (ModeNameMap.ContainsKey(modeId))
        //    {
        //        return ModeNameMap[modeId];
        //    }
        //    return modeId.ToString();
        //}
    }
}
