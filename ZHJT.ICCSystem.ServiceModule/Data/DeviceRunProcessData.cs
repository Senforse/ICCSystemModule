//using System;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.Linq;
//using System.Reflection;
//using System.Runtime.CompilerServices;
//using System.Runtime.InteropServices;
//using ZHJT.ICCSystem.ServiceModule.Base;
//using ZHJT.ICCSystem.ServiceModule.Common;
//using ZHJT.ICCSystem.ServiceModule.Modules;
//using ZHJT.ICCSystem.Base.DBAccess.Mysql;
//using SqlSugar;
//using ZHJT.ICCSystem.ServiceModule.EventArgs;


//namespace ZHJT.ICCSystem.ServiceModule.Data
//{
//	internal class DeviceRunProcessData
//	{
//		[CompilerGenerated]
//		private sealed class _003C_003Ec__DisplayClass9_0<T> where T : RP_DataBase, new()
//		{
//			public string lotNo;
//		}

//		[StructLayout(LayoutKind.Auto)]
//		[CompilerGenerated]
//		private struct _003CInsertEndData_003Ed__9<T> : IAsyncStateMachine where T : RP_DataBase, new()
//		{
//			public int _003C_003E1__state;

//			public AsyncVoidMethodBuilder _003C_003Et__builder;

//			public DeviceRunProcessData _003C_003E4__this;

//			public int proMode;

//			public int oldMode;

//			private T _003CtempT_003E5__2;

//			private Dictionary<PropertyInfo, RPRecordAttribute> _003CrecordAttrDict_003E5__3;

//			private TaskAwaiter<T> _003C_003Eu__1;

//			private TaskAwaiter<int> _003C_003Eu__2;

//			private void MoveNext()
//			{
//				//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
//				//IL_03cb: Invalid comparison between Unknown and I4
//				//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
//				//IL_00cd: Invalid comparison between Unknown and I4
//				int num = _003C_003E1__state;
//				DeviceRunProcessData deviceRunProcessData = _003C_003E4__this;
//				try
//				{
//					TaskAwaiter<T> awaiter;
//					if (num == 0)
//					{
//						awaiter = _003C_003Eu__1;
//						_003C_003Eu__1 = default(TaskAwaiter<T>);
//						num = (_003C_003E1__state = -1);
//						goto IL_035b;
//					}
//					TaskAwaiter<int> awaiter2;
//					if (num == 1)
//					{
//						awaiter2 = _003C_003Eu__2;
//						_003C_003Eu__2 = default(TaskAwaiter<int>);
//						num = (_003C_003E1__state = -1);
//						goto IL_0478;
//					}
//					_003C_003Ec__DisplayClass9_0<T> _003C_003Ec__DisplayClass9_ = new _003C_003Ec__DisplayClass9_0<T>();
//					if (!string.IsNullOrEmpty(deviceRunProcessData._device.LotNo))
//					{
//						_003C_003Ec__DisplayClass9_.lotNo = deviceRunProcessData._device.LotNo;
//						_003CtempT_003E5__2 = new T();
//						((RP_DataBase)_003CtempT_003E5__2).EndTime = DateTime.Now;
//						((RP_DataBase)_003CtempT_003E5__2).IsFinish = true;
//						((RP_DataBase)_003CtempT_003E5__2).ProMode = proMode;
//						_003CrecordAttrDict_003E5__3 = AttributeHelper.GetPropertyAttributes<RPRecordAttribute>(typeof(T));
//						Dictionary<PropertyInfo, RPRecordAttribute>.Enumerator enumerator = _003CrecordAttrDict_003E5__3.GetEnumerator();
//						try
//						{
//							while (enumerator.MoveNext())
//							{
//								KeyValuePair<PropertyInfo, RPRecordAttribute> current = enumerator.Current;
//								if ((int)current.Value.RecordType != 1)
//								{
//									continue;
//								}
//								if (current.Value.ParamVarId == ParamVarId.CrystalsLengthVarid)
//								{
//									switch (oldMode)
//									{
//									case 7:
//									case 8:
//										current.Key.SetValue(_003CtempT_003E5__2, VirtualParam.GetRealNeckLength(deviceRunProcessData._device.Id));
//										break;
//									case 9:
//										current.Key.SetValue(_003CtempT_003E5__2, VirtualParam.GetRealCrownLength(deviceRunProcessData._device.Id));
//										break;
//									case 11:
//										current.Key.SetValue(_003CtempT_003E5__2, VirtualParam.GetRealDiameterLength(deviceRunProcessData._device.Id));
//										break;
//									case 12:
//										current.Key.SetValue(_003CtempT_003E5__2, VirtualParam.GetRealTailLength(deviceRunProcessData._device.Id));
//										break;
//									default:
//										deviceRunProcessData.SetValue(deviceRunProcessData._device, _003CtempT_003E5__2, current.Key, current.Value);
//										break;
//									}
//								}
//								else
//								{
//									deviceRunProcessData.SetValue(deviceRunProcessData._device, _003CtempT_003E5__2, current.Key, current.Value);
//								}
//							}
//						}
//						finally
//						{
//							if (num < 0)
//							{
//								((IDisposable)enumerator).Dispose();
//							}
//						}
//						awaiter = (from p in SqlSugarHelper.Db.Queryable<T>()
//							where ((RP_DataBase)p).LotNo == _003C_003Ec__DisplayClass9_.lotNo
//							select p).OrderBy((T p) => ((RP_DataBase)p).StartTime, OrderByType.Desc).FirstAsync().GetAwaiter();
//						if (!awaiter.IsCompleted)
//						{
//							num = (_003C_003E1__state = 0);
//							_003C_003Eu__1 = awaiter;
//							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
//							return;
//						}
//						goto IL_035b;
//					}
//					goto end_IL_000e;
//					IL_035b:
//					T result = awaiter.GetResult();
//					if (result != null)
//					{
//						((RP_DataBase)result).EndTime = ((RP_DataBase)_003CtempT_003E5__2).EndTime;
//						((RP_DataBase)result).IsFinish = true;
//						((RP_DataBase)result).ProMode = proMode;
//						Dictionary<PropertyInfo, RPRecordAttribute>.Enumerator enumerator = _003CrecordAttrDict_003E5__3.GetEnumerator();
//						try
//						{
//							while (enumerator.MoveNext())
//							{
//								KeyValuePair<PropertyInfo, RPRecordAttribute> current2 = enumerator.Current;
//								if ((int)current2.Value.RecordType == 1)
//								{
//									object value = current2.Key.GetValue(_003CtempT_003E5__2);
//									current2.Key.SetValue(result, value);
//								}
//							}
//						}
//						finally
//						{
//							if (num < 0)
//							{
//								((IDisposable)enumerator).Dispose();
//							}
//						}
//						awaiter2 = SqlSugarHelper.Db.Updateable<T>(result).ExecuteCommandAsync().GetAwaiter();
//						if (!awaiter2.IsCompleted)
//						{
//							num = (_003C_003E1__state = 1);
//							_003C_003Eu__2 = awaiter2;
//							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
//							return;
//						}
//						goto IL_0478;
//					}
//					goto end_IL_000e;
//					IL_0478:
//					Console.WriteLine("rp_update" + awaiter2.GetResult());
//					end_IL_000e:;
//				}
//				catch (Exception exception)
//				{
//					_003C_003E1__state = -2;
//					_003CtempT_003E5__2 = default(T);
//					_003CrecordAttrDict_003E5__3 = null;
//					_003C_003Et__builder.SetException(exception);
//					return;
//				}
//				_003C_003E1__state = -2;
//				_003CtempT_003E5__2 = default(T);
//				_003CrecordAttrDict_003E5__3 = null;
//				_003C_003Et__builder.SetResult();
//			}

//			void IAsyncStateMachine.MoveNext()
//			{
//				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
//				this.MoveNext();
//			}

//			[DebuggerHidden]
//			private void SetStateMachine(IAsyncStateMachine stateMachine)
//			{
//				_003C_003Et__builder.SetStateMachine(stateMachine);
//			}

//			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
//			{
//				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
//				this.SetStateMachine(stateMachine);
//			}
//		}

//		public DeviceModuleBase _device;

//		public int DeviceId { get; private set; }

//		public DeviceRunProcessData(int deviceId)
//		{
//			DeviceId = deviceId;
//			_device = DeviceFactory.Instance.GetDevice(deviceId);
//		}

//		public void StartWork()
//		{
//			_device.SubModeChanged += _device_SubModeChanged;
//		}

//		private void _device_SubModeChanged(object sender, ModeChangedEventArgs e)
//		{
//			switch (e.OldModeId)
//			{
//			case 1:
//				InsertEndData<RP_PumpDown>(e.OldValue, e.ModeId);
//				break;
//			case 4:
//				InsertEndData<RP_Meltdown>(e.OldValue, e.ModeId);
//				break;
//			case 26:
//				InsertEndData<RP_Recast>(e.OldValue, e.ModeId);
//				break;
//			case 25:
//				InsertEndData<RP_PutForward>(e.OldValue, e.ModeId);
//				break;
//			case 5:
//				InsertEndData<RP_Weld>(e.OldValue, e.ModeId);
//				break;
//			case 7:
//				InsertEndData<RP_NeckGrowth>(e.OldValue, e.ModeId);
//				break;
//			case 8:
//				InsertEndData<RP_ManualNeck>(e.OldValue, e.ModeId);
//				break;
//			case 9:
//				InsertEndData<RP_CrownGrowth>(e.OldValue, e.ModeId);
//				break;
//			case 10:
//				InsertEndData<RP_ShouldGrowth>(e.OldValue, e.ModeId);
//				break;
//			case 11:
//				InsertEndData<RP_BodyGrowth>(e.OldValue, e.ModeId);
//				break;
//			case 12:
//				InsertEndData<RP_TailGrowth>(e.OldValue, e.ModeId);
//				break;
//			case 13:
//				InsertEndData<RP_Shutdown>(e.OldValue, e.ModeId);
//				break;
//			}
//			switch (e.ModeId)
//			{
//			case 1:
//				InsertStartData<RP_PumpDown>();
//				break;
//			case 4:
//				InsertStartData<RP_Meltdown>();
//				break;
//			case 26:
//				InsertStartData<RP_Recast>();
//				break;
//			case 25:
//				InsertStartData<RP_PutForward>();
//				break;
//			case 5:
//				InsertStartData<RP_Weld>();
//				break;
//			case 7:
//				InsertStartData<RP_NeckGrowth>();
//				break;
//			case 8:
//				InsertStartData<RP_ManualNeck>();
//				break;
//			case 9:
//				InsertStartData<RP_CrownGrowth>();
//				break;
//			case 10:
//				InsertStartData<RP_ShouldGrowth>();
//				break;
//			case 11:
//				InsertStartData<RP_BodyGrowth>();
//				break;
//			case 12:
//				InsertStartData<RP_TailGrowth>();
//				break;
//			case 13:
//				InsertStartData<RP_Shutdown>();
//				break;
//			}
//		}

//		private void InsertStartData<T>() where T : RP_DataBase, new()
//		{
//			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
//			T val = new T();
//			((RP_DataBase)val).DeviceId = DeviceId;
//			((RP_DataBase)val).LotNo = _device.LotNo;
//			((RP_DataBase)val).StartTime = DateTime.Now;
//			((RP_DataBase)val).RecipeName = _device.RecipeName;
//			foreach (KeyValuePair<PropertyInfo, RPRecordAttribute> propertyAttribute in AttributeHelper.GetPropertyAttributes<RPRecordAttribute>(typeof(T)))
//			{
//				if ((int)propertyAttribute.Value.RecordType == 0)
//				{
//					SetValue(_device, val, propertyAttribute.Key, propertyAttribute.Value);
//				}
//			}
//			SqlSugarHelper.Db.Insertable<T>(val).ExecuteCommandAsync();
//		}

//		[AsyncStateMachine(typeof(_003CInsertEndData_003Ed__9<>))]
//		private void InsertEndData<T>(int oldMode, int proMode) where T : RP_DataBase, new()
//		{
//			_003CInsertEndData_003Ed__9<T> stateMachine = default(_003CInsertEndData_003Ed__9<T>);
//			stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
//			stateMachine._003C_003E4__this = this;
//			stateMachine.oldMode = oldMode;
//			stateMachine.proMode = proMode;
//			stateMachine._003C_003E1__state = -1;
//			stateMachine._003C_003Et__builder.Start(ref stateMachine);
//		}

//		public void RecordProcessData()
//		{
//			try
//			{
//				switch (_device.ModeId)
//				{
//				case 4:
//					InsertProcessData<RP_MeltdownItem>();
//					break;
//				case 11:
//					InsertProcessData<RP_BodyGrowthItem>();
//					break;
//				case 12:
//					InsertProcessData<RP_TailGrowthItem>();
//					break;
//				}
//			}
//			catch (Exception ex)
//			{
//				Type type = GetType();
//				Log4Helper.Error((((object)type != null) ? type.ToString() : null) + "-RecordProcessData", ex);
//			}
//		}

//		private void InsertProcessData<T>() where T : RP_DataItemBase, new()
//		{
//			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
//			//IL_0069: Invalid comparison between Unknown and I4
//			T val = new T();
//			((RP_DataItemBase)val).DeviceId = DeviceId;
//			((RP_DataItemBase)val).LotNo = _device.LotNo;
//			((RP_DataItemBase)val).RecordTime = DateTime.Now;
//			foreach (KeyValuePair<PropertyInfo, RPRecordAttribute> propertyAttribute in AttributeHelper.GetPropertyAttributes<RPRecordAttribute>(typeof(T)))
//			{
//				if ((int)propertyAttribute.Value.RecordType == 2)
//				{
//					SetValue(_device, val, propertyAttribute.Key, propertyAttribute.Value);
//				}
//			}
//			SqlSugarHelper.Db.Insertable<T>(val).ExecuteCommandAsync();
//		}

//		private void SetValue(DeviceModuleBase device, object t, PropertyInfo property, RPRecordAttribute recordAttr)
//		{
//			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
//			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
//			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
//			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
//			//IL_0050: Expected I4, but got Unknown
//			try
//			{
//				DataTypeEnum dataType = recordAttr.DataType;
                

//                switch ((int)(dataType - 3))
//				{
//				case 0:
//					property.SetValue(t, DataConvert.ToBoolean(GetValue(device, recordAttr)));
//					break;
//				case 4:
//				case 5:
//				case 6:
//				case 7:
//				case 8:
//				case 9:
//					property.SetValue(t, DataConvert.ToInteger(GetValue(device, recordAttr)));
//					break;
//				case 10:
//				case 11:
//				case 12:
//					property.SetValue(t, DataConvert.ToDouble(GetValue(device, recordAttr), recordAttr.Accuracy, 0.0));
//					break;
//				case 15:
//					property.SetValue(t, device.GetStringValue(recordAttr.VariableId));
//					break;
//				case 13:
//					property.SetValue(t, DataConvert.ToDateTime(GetValue(device, recordAttr)));
//					break;
//				case 1:
//				case 2:
//				case 3:
//				case 14:
//					break;
//				}
//			}
//			catch (Exception ex)
//			{
//				Type type = GetType();
//				Log4Helper.Error((((object)type != null) ? type.ToString() : null) + "-SetValue", ex);
//			}
//		}

//		private object GetValue(DeviceModuleBase device, RPRecordAttribute recordAttr)
//		{
//			if (!recordAttr.IsVariale)
//			{
//				return device.GetOtherValue(recordAttr.VariableString);
//			}
//			return device.GetValue(recordAttr.VariableId);
//		}
//	}
//}
