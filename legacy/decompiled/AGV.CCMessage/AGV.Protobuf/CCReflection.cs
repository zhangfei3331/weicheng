using System;
using Google.Protobuf.Reflection;

namespace AGV.Protobuf;

public static class CCReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static CCReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("CghDQy5wcm90bxIMQUdWLlByb3RvYnVmIpkCCgRUYXNrEhcKD1Rhc2tPcGVy" + "YXRlVHlwZRgBIAEoBRIOCgZUYXNrSWQYAiABKAMSEAoIVGFza1R5cGUYAyAB" + "KAUSEgoGUGF0aE5vGAQgAygFQgIQARISCgpDYW5jZWxhYmxlGAUgASgIEkYK" + "ElNwZWNpYWxJbmZvcm1hdGlvbhgGIAMoCzIqLkFHVi5Qcm90b2J1Zi5UYXNr" + "LlNwZWNpYWxJbmZvcm1hdGlvbkVudHJ5EhMKC0Rlc2NyaXB0aW9uGAcgASgJ" + "EhYKCkN0cmxQYXRoTm8YCCADKAVCAhABGjkKF1NwZWNpYWxJbmZvcm1hdGlv" + "bkVudHJ5EgsKA2tleRgBIAEoCRINCgV2YWx1ZRgCIAEoCToCOAEiagoLRXZl" + "bnRSZXBvcnQSDAoEQ29kZRgBIAEoBRINCgVTdGF0ZRgCIAEoBRIMCgRUaW1l" + "GAMgASgDEg4KBkRldGFpbBgEIAEoCRIPCgdFbmRUaW1lGAUgASgDEg8KB0V2" + "ZW50SWQYBiABKAkiTgoPQnJlYWtkb3duUmVwb3J0EhAKCEVudmVudElkGAEg" + "ASgDEgwKBENvZGUYAiABKAkSDQoFU3RhdGUYAyABKAUSDAoEVGltZRgEIAEo" + "AyKZAgoGQ0NEb3duEhIKClJlcGx5SW5kZXgYASABKAUSEwoLTWF4VmVsb2Np" + "dHkYAiABKAISGwoPQ29udHJvbFJlZ2lvbklkGAMgAygFQgIQARISCgpTZXJ2" + "ZXJUaW1lGAQgASgDEhQKDFJlcGx5RXZlbnRJZBgFIAEoCRIUCgxSZXBvcnRU" + "YXNrSWQYECABKAMSGAoQUmVwb3J0VGFza1N0YXR1cxgRIAEoBRIgCgRUYXNr" + "GBIgAygLMhIuQUdWLlByb3RvYnVmLlRhc2sSEAoIRW52ZW50SWQYGSABKAMS" + "EwoLRW52ZW50U3RhdGUYGiABKAUSEgoKRW52ZW50Q29kZRgbIAEoBRISCgpF" + "bnZlbnRUaW1lGBwgASgDIvsFCghDQ1VwbG9hZBIUCgxNZXNzYWdlSW5kZXgY" + "ASABKAUSDQoFQUdWSWQYAiABKAkSCQoBWBgDIAEoARIJCgFZGAQgASgBEg4K" + "BlRoZWF0YRgFIAEoARISCgpDb25maWRlbmN5GAYgASgCEhAKCERpc3RyaWN0" + "GAcgASgJEhAKCFZlbG9jaXR5GAggASgCEg8KB0JhdHRlcnkYCSABKAISFQoN" + "UnVuU3RhdHVzVHlwZRgKIAEoBRIbCg9Db250cm9sUmVnaW9uSWQYCyADKAVC" + "AhABEhQKDElzTG93QmF0dGVyeRgMIAEoCBITCgtTdGF0ZU9mU3RvcBgNIAEo" + "BRISCgpJc0NoYXJnaW5nGA4gASgIEhUKDUN1cnJlbnRUYXNrSWQYDyABKAMS" + "FAoMUmVwb3J0VGFza0lkGBAgASgDEhgKEFJlcG9ydFRhc2tTdGF0dXMYESAB" + "KAUSRgoQUmVwb3J0VGFza1N0cmluZxgSIAMoCzIsLkFHVi5Qcm90b2J1Zi5D" + "Q1VwbG9hZC5SZXBvcnRUYXNrU3RyaW5nRW50cnkSDQoFTGlmdFoYGSABKAIS" + "DQoFTGlmdFgYGiABKAISDQoFTGlmdFkYGyABKAISDQoFTGlmdFQYHCABKAIS" + "MQoKQnJlYWtkb3ducxgeIAMoCzIdLkFHVi5Qcm90b2J1Zi5CcmVha2Rvd25S" + "ZXBvcnQSLgoLRXZlbnRSZXBvcnQYHyABKAsyGS5BR1YuUHJvdG9idWYuRXZl" + "bnRSZXBvcnQSGgoSTWFya2VyTWVzc2FnZUluZGV4GCMgASgFEhwKEERldGVj" + "dGVkTWFya2VySWQYJCADKAVCAhABEhgKDExvc3RNYXJrZXJJZBglIAMoBUIC" + "EAESFgoKQ3RybFBhdGhObxgmIAMoBUICEAESFQoJRXJyb3JDb2RlGCcgAygF" + "QgIQARo3ChVSZXBvcnRUYXNrU3RyaW5nRW50cnkSCwoDa2V5GAEgASgJEg0K" + "BXZhbHVlGAIgASgJOgI4AWIGcHJvdG8z"), new FileDescriptor[0], new GeneratedClrTypeInfo(null, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(Task), Task.Parser, new string[8] { "TaskOperateType", "TaskId", "TaskType", "PathNo", "Cancelable", "SpecialInformation", "Description", "CtrlPathNo" }, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(EventReport), EventReport.Parser, new string[6] { "Code", "State", "Time", "Detail", "EndTime", "EventId" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(BreakdownReport), BreakdownReport.Parser, new string[4] { "EnventId", "Code", "State", "Time" }, null, null, null),
			new GeneratedClrTypeInfo(typeof(CCDown), CCDown.Parser, new string[12]
			{
				"ReplyIndex", "MaxVelocity", "ControlRegionId", "ServerTime", "ReplyEventId", "ReportTaskId", "ReportTaskStatus", "Task", "EnventId", "EnventState",
				"EnventCode", "EnventTime"
			}, null, null, null),
			new GeneratedClrTypeInfo(typeof(CCUpload), CCUpload.Parser, new string[29]
			{
				"MessageIndex", "AGVId", "X", "Y", "Theata", "Confidency", "District", "Velocity", "Battery", "RunStatusType",
				"ControlRegionId", "IsLowBattery", "StateOfStop", "IsCharging", "CurrentTaskId", "ReportTaskId", "ReportTaskStatus", "ReportTaskString", "LiftZ", "LiftX",
				"LiftY", "LiftT", "Breakdowns", "EventReport", "MarkerMessageIndex", "DetectedMarkerId", "LostMarkerId", "CtrlPathNo", "ErrorCode"
			}, null, null, new GeneratedClrTypeInfo[1])
		}));
	}
}
