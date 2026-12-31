#pragma once
#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <stdint.h>

#pragma pack(push, 1)

struct RealHardwareTelemetry {
    uint32_t signature;
    uint32_t crc32Integrity;

    char machineType[32];
    char cpuName[64];
    char gpuName[64];
    char igpuName[64];
    uint8_t igpuActive;

    uint8_t diskFreePercent;
    uint8_t diskHealthy;
    uint8_t ramTotalGB;
    uint8_t ramHealthy;
    uint8_t tpmPresent;
    uint8_t antiCheatSafe;
    uint8_t architectureCompatible;
    uint8_t systemStable;
    uint8_t isEngineOn;
    uint8_t forcePercent;
    uint32_t optimizationsApplied;

    float baselineCpuPercent;
    float baselineGpuPercent;
    float baselineRamPercent;
    uint32_t baselinePingMs;

    float liveCpuPercent;
    float liveGpuPercent;
    float liveRamPercent;
    uint64_t realRamFreedBytes;
    uint32_t livePingMs;
    float liveTempCelsius;
    char powerModeText[48];
    char activeTargetText[64];
};

#pragma pack(pop)

extern "C" {
    __declspec(dllexport) bool RK_Real_Init();
    __declspec(dllexport) void RK_Real_SetPowerState(bool turnOn, uint8_t targetForcePercent);
    __declspec(dllexport) void RK_Real_StepTelemetry();
    __declspec(dllexport) void RK_Real_Shutdown();
}
