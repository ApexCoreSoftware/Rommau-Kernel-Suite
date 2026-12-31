using System;
using System.Runtime.InteropServices;

namespace RommauProDev
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public unsafe struct RealHardwareTelemetry
    {
        public uint signature;
        public uint crc32Integrity;

        public fixed byte machineType[32];
        public fixed byte cpuName[64];
        public fixed byte gpuName[64];
        public fixed byte igpuName[64];
        public byte igpuActive;

        public byte diskFreePercent;
        public byte diskHealthy;
        public byte ramTotalGB;
        public byte ramHealthy;
        public byte tpmPresent;
        public byte antiCheatSafe;
        public byte architectureCompatible;
        public byte systemStable;

        public byte isEngineOn;
        public byte forcePercent;
        public uint optimizationsApplied;

        public float baselineCpuPercent;
        public float baselineGpuPercent;
        public float baselineRamPercent;
        public uint baselinePingMs;

        public float liveCpuPercent;
        public float liveGpuPercent;
        public float liveRamPercent;
        public ulong realRamFreedBytes;
        public uint livePingMs;
        public float liveTempCelsius;
        public fixed byte powerModeText[48];
        public fixed byte activeTargetText[64];
    }

    internal static class RealEngineNative
    {
        private const string DllPath = @"C:\RommauStudios\RommauReal\Bin\RealEngine.dll";

        [DllImport(DllPath, CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool RK_Real_Init();

        [DllImport(DllPath, CallingConvention = CallingConvention.Cdecl)]
        public static extern void RK_Real_SetPowerState([MarshalAs(UnmanagedType.I1)] bool turnOn, byte targetForcePercent);

        [DllImport(DllPath, CallingConvention = CallingConvention.Cdecl)]
        public static extern void RK_Real_StepTelemetry();

        [DllImport(DllPath, CallingConvention = CallingConvention.Cdecl)]
        public static extern void RK_Real_Shutdown();
    }
}
