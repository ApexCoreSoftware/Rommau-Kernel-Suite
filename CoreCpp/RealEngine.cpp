// ==================== PARTE 1 DE 10: RealEngine.cpp ====================
#include "RealEngine.h"
#include <pdh.h>
#include <psapi.h>
#include <iphlpapi.h>
#include <icmpapi.h>
#include <tlhelp32.h>
#include <wbemidl.h>
#include <comdef.h>
#include <mmsystem.h>
#include <stdio.h>
#include <string.h>

static const wchar_t* SHARED_NAME = L"Local\\RommauRealTelemetry_v1";
static HANDLE hMap = NULL;
static RealHardwareTelemetry* pTel = nullptr;

static PDH_HQUERY hGpuQuery = NULL;
static PDH_HCOUNTER hGpuCounter = NULL;
static bool pdhReady = false;

static uint64_t prevIdle = 0;
static uint64_t prevKernel = 0;
static uint64_t prevUser = 0;
static uint32_t tickStep = 0;
// ==================== FIN PARTE 1 DE 10 ====================

// ==================== PARTE 2 DE 10: RealEngine.cpp ====================
static void InitRealGpuCounter() {
    if (PdhOpenQueryW(NULL, 0, &hGpuQuery) == ERROR_SUCCESS) {
        if (PdhAddEnglishCounterW(hGpuQuery, L"\\GPU Engine(*)\\Utilization Percentage", 0, &hGpuCounter) == ERROR_SUCCESS) {
            PdhCollectQueryData(hGpuQuery);
            pdhReady = true;
        }
    }
}

static float ReadRealGpuPercent() {
    if (!pdhReady || !hGpuQuery) return 0.0f;
    if (PdhCollectQueryData(hGpuQuery) != ERROR_SUCCESS) return 0.0f;

    DWORD bufSize = 0;
    DWORD itemCount = 0;
    PdhGetFormattedCounterArrayW(hGpuCounter, PDH_FMT_DOUBLE, &bufSize, &itemCount, NULL);
    if (bufSize == 0) return 0.0f;

    auto items = (PPDH_FMT_COUNTERVALUE_ITEM_W)HeapAlloc(GetProcessHeap(), HEAP_ZERO_MEMORY, bufSize);
    if (!items) return 0.0f;

    double total = 0.0;
    if (PdhGetFormattedCounterArrayW(hGpuCounter, PDH_FMT_DOUBLE, &bufSize, &itemCount, items) == ERROR_SUCCESS) {
        for (DWORD i = 0; i < itemCount; i++) {
            if (items[i].FmtValue.CStatus == ERROR_SUCCESS) {
                total += items[i].FmtValue.doubleValue;
            }
        }
    }
    HeapFree(GetProcessHeap(), 0, items);
    return (total > 100.0) ? 100.0f : (float)total;
}
// ==================== FIN PARTE 2 DE 10 ====================
// ==================== PARTE 3 DE 10: RealEngine.cpp ====================
static float ReadRealCpuPercent() {
    FILETIME id, ke, us;
    if (!GetSystemTimes(&id, &ke, &us)) return 0.0f;

    uint64_t i = (((uint64_t)id.dwHighDateTime) << 32) | id.dwLowDateTime;
    uint64_t k = (((uint64_t)ke.dwHighDateTime) << 32) | ke.dwLowDateTime;
    uint64_t u = (((uint64_t)us.dwHighDateTime) << 32) | us.dwLowDateTime;

    uint64_t sysDiff = (k - prevKernel) + (u - prevUser);
    uint64_t idDiff = (i - prevIdle);
    prevIdle = i;
    prevKernel = k;
    prevUser = u;

    if (sysDiff == 0) return 0.0f;
    float pct = (float)(sysDiff - idDiff) * 100.0f / (float)sysDiff;
    if (pct < 0.0f) return 0.0f;
    if (pct > 100.0f) return 100.0f;
    return pct;
}

static uint32_t ReadRealPingMs() {
    HANDLE hIcmp = IcmpCreateFile();
    if (hIcmp == INVALID_HANDLE_VALUE) return 0;

    char sendData[16] = "RommauReal";
    char replyBuf[128] = { 0 };
    DWORD ret = IcmpSendEcho(hIcmp, 0x01010101, sendData, sizeof(sendData), NULL, replyBuf, sizeof(replyBuf), 300);
    IcmpCloseHandle(hIcmp);

    if (ret != 0) {
        auto rep = (PICMP_ECHO_REPLY)replyBuf;
        return (rep->RoundTripTime > 0) ? (uint32_t)rep->RoundTripTime : 1;
    }
    return 0;
}
// ==================== FIN PARTE 3 DE 10 ====================
// ==================== PARTE 4 DE 10: RealEngine.cpp ====================
static float ReadRealAcpiTempCelsius() {
    float tempC = -1.0f;
    HRESULT hr = CoInitializeEx(0, COINIT_MULTITHREADED);
    IWbemLocator* pLoc = NULL;
    if (SUCCEEDED(CoCreateInstance(CLSID_WbemLocator, 0, CLSCTX_INPROC_SERVER, IID_IWbemLocator, (LPVOID*)&pLoc))) {
        IWbemServices* pSvc = NULL;
        if (SUCCEEDED(pLoc->ConnectServer(_bstr_t(L"ROOT\\WMI"), NULL, NULL, 0, 0, 0, 0, &pSvc))) {
            CoSetProxyBlanket(pSvc, RPC_C_AUTHN_WINNT, RPC_C_AUTHZ_NONE, NULL, RPC_C_AUTHN_LEVEL_CALL, RPC_C_IMP_LEVEL_IMPERSONATE, NULL, EOAC_NONE);
            IEnumWbemClassObject* pEnum = NULL;
            if (SUCCEEDED(pSvc->ExecQuery(bstr_t("WQL"), bstr_t("SELECT CurrentTemperature FROM MSAcpi_ThermalZoneTemperature"), WBEM_FLAG_FORWARD_ONLY | WBEM_FLAG_RETURN_IMMEDIATELY, NULL, &pEnum))) {
                IWbemClassObject* pObj = NULL;
                ULONG uRet = 0;
                if (pEnum->Next(WBEM_INFINITE, 1, &pObj, &uRet) == S_OK && uRet > 0) {
                    VARIANT vt;
                    VariantInit(&vt);
                    if (SUCCEEDED(pObj->Get(L"CurrentTemperature", 0, &vt, 0, 0)) && vt.vt == VT_I4) {
                        tempC = (vt.lVal / 10.0f) - 273.15f;
                    }
                    VariantClear(&vt);
                    pObj->Release();
                }
                pEnum->Release();
            }
            pSvc->Release();
        }
        pLoc->Release();
    }
    if (SUCCEEDED(hr)) CoUninitialize();
    return tempC;
}

static uint32_t ComputeCrc32Integrity(const RealHardwareTelemetry* data) {
    uint32_t hash = 0x811C9DC5u;
    const uint8_t* p = (const uint8_t*)data;
    size_t limit = sizeof(RealHardwareTelemetry);
    for (size_t idx = 8; idx < limit; ++idx) {
        hash ^= p[idx];
        hash *= 0x01000193u;
    }
    return hash;
}
// ==================== FIN PARTE 4 DE 10 ====================
// ==================== PARTE 5 DE 10: RealEngine.cpp ====================
static void ScanRealCpuAndMachineType() {
    if (!pTel) return;

    SYSTEM_POWER_STATUS pwr;
    if (GetSystemPowerStatus(&pwr) && pwr.BatteryFlag != 128 && pwr.BatteryFlag != 255) {
        strcpy_s(pTel->machineType, "Laptop");
    } else {
        strcpy_s(pTel->machineType, "PC de Escritorio");
    }

    HKEY hCpu;
    strcpy_s(pTel->cpuName, "Procesador x64");
    if (RegOpenKeyExA(HKEY_LOCAL_MACHINE, "HARDWARE\\DESCRIPTION\\System\\CentralProcessor\\0", 0, KEY_READ, &hCpu) == ERROR_SUCCESS) {
        char buf[128] = { 0 };
        DWORD sz = sizeof(buf);
        if (RegQueryValueExA(hCpu, "ProcessorNameString", NULL, NULL, (LPBYTE)buf, &sz) == ERROR_SUCCESS) {
            strncpy_s(pTel->cpuName, buf, sizeof(pTel->cpuName) - 1);
        }
        RegCloseKey(hCpu);
    }
}
// ==================== FIN PARTE 5 DE 10 ====================
// ==================== PARTE 6 DE 10: RealEngine.cpp ====================
static void ScanRealGpus() {
    if (!pTel) return;

    strcpy_s(pTel->gpuName, "Grafica Estandar");
    strcpy_s(pTel->igpuName, "No detectada");
    pTel->igpuActive = 0;

    HKEY hDisp;
    if (RegOpenKeyExA(HKEY_LOCAL_MACHINE, "SYSTEM\\CurrentControlSet\\Control\\Class\\{4d36e968-e325-11ce-bfc1-08002be10318}", 0, KEY_READ, &hDisp) == ERROR_SUCCESS) {
        char foundGpus[2][64] = { {0}, {0} };
        int gpuCount = 0;
        for (int idx = 0; idx < 8 && gpuCount < 2; ++idx) {
            char sub[16];
            sprintf_s(sub, "%04d", idx);
            HKEY hSub;
            if (RegOpenKeyExA(hDisp, sub, 0, KEY_READ, &hSub) == ERROR_SUCCESS) {
                char desc[128] = { 0 };
                DWORD sz = sizeof(desc);
                if (RegQueryValueExA(hSub, "DriverDesc", NULL, NULL, (LPBYTE)desc, &sz) == ERROR_SUCCESS && strlen(desc) > 2) {
                    strncpy_s(foundGpus[gpuCount], desc, 63);
                    gpuCount++;
                }
                RegCloseKey(hSub);
            }
        }
        RegCloseKey(hDisp);

        if (gpuCount == 1) {
            strcpy_s(pTel->gpuName, foundGpus[0]);
            if (strstr(foundGpus[0], "Radeon") || strstr(foundGpus[0], "Intel") || strstr(foundGpus[0], "UHD") || strstr(foundGpus[0], "Iris")) {
                strcpy_s(pTel->igpuName, foundGpus[0]);
                pTel->igpuActive = 1;
            }
        } else if (gpuCount >= 2) {
            strcpy_s(pTel->gpuName, foundGpus[0]);
            strcpy_s(pTel->igpuName, foundGpus[1]);
            pTel->igpuActive = 1;
        }
    }
}
// ==================== FIN PARTE 6 DE 10 ====================
// ==================== PARTE 7 DE 10: RealEngine.cpp ====================
static void ScanRealStorageMemoryAndSecurity() {
    if (!pTel) return;

    ULARGE_INTEGER freeB, totalB, totFreeB;
    if (GetDiskFreeSpaceExW(L"C:\\", &freeB, &totalB, &totFreeB) && totalB.QuadPart > 0) {
        uint8_t freePct = (uint8_t)((freeB.QuadPart * 100ULL) / totalB.QuadPart);
        pTel->diskFreePercent = freePct;
        pTel->diskHealthy = (freePct >= 10) ? 1 : 0;
    }

    MEMORYSTATUSEX mem = { sizeof(MEMORYSTATUSEX) };
    if (GlobalMemoryStatusEx(&mem)) {
        pTel->ramTotalGB = (uint8_t)((mem.ullTotalPhys + (512ULL * 1024 * 1024)) / (1024ULL * 1024 * 1024));
        pTel->ramHealthy = (pTel->ramTotalGB > 8) ? 1 : 0;
        pTel->baselineRamPercent = (float)mem.dwMemoryLoad;
        pTel->liveRamPercent = (float)mem.dwMemoryLoad;
    }

    HKEY hTpm;
    if (RegOpenKeyExA(HKEY_LOCAL_MACHINE, "SYSTEM\\CurrentControlSet\\Services\\TPM", 0, KEY_READ, &hTpm) == ERROR_SUCCESS) {
        pTel->tpmPresent = 1;
        RegCloseKey(hTpm);
    } else {
        pTel->tpmPresent = 0;
    }

    pTel->antiCheatSafe = 1;
    pTel->architectureCompatible = 1;
    pTel->systemStable = (pTel->diskHealthy == 1 && pTel->ramHealthy == 1) ? 1 : 0;
}
// ==================== FIN PARTE 7 DE 10 ====================
// ==================== PARTE 8 DE 10: RealEngine.cpp ====================
static uint64_t PerformRealRamTrim() {
    MEMORYSTATUSEX before = { sizeof(MEMORYSTATUSEX) };
    GlobalMemoryStatusEx(&before);

    HANDLE hSnap = CreateToolhelp32Snapshot(TH32CS_SNAPPROCESS, 0);
    if (hSnap != INVALID_HANDLE_VALUE) {
        PROCESSENTRY32W pe = { sizeof(PROCESSENTRY32W) };
        DWORD myPid = GetCurrentProcessId();
        if (Process32FirstW(hSnap, &pe)) {
            do {
                if (pe.th32ProcessID > 4 && pe.th32ProcessID != myPid) {
                    HANDLE hProc = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION | PROCESS_SET_QUOTA, FALSE, pe.th32ProcessID);
                    if (hProc) {
                        EmptyWorkingSet(hProc);
                        CloseHandle(hProc);
                    }
                }
            } while (Process32NextW(hSnap, &pe));
        }
        CloseHandle(hSnap);
    }

    MEMORYSTATUSEX after = { sizeof(MEMORYSTATUSEX) };
    GlobalMemoryStatusEx(&after);
    return (after.ullAvailPhys > before.ullAvailPhys) ? (after.ullAvailPhys - before.ullAvailPhys) : 0;
}
// ==================== FIN PARTE 8 DE 10 ====================
// ==================== PARTE 9 DE 10: RealEngine.cpp ====================
extern "C" __declspec(dllexport) bool RK_Real_Init() {
    hMap = CreateFileMappingW(INVALID_HANDLE_VALUE, NULL, PAGE_READWRITE, 0, sizeof(RealHardwareTelemetry), SHARED_NAME);
    if (!hMap) return false;

    pTel = (RealHardwareTelemetry*)MapViewOfFile(hMap, FILE_MAP_ALL_ACCESS, 0, 0, sizeof(RealHardwareTelemetry));
    if (!pTel) {
        CloseHandle(hMap);
        hMap = NULL;
        return false;
    }

    ZeroMemory(pTel, sizeof(RealHardwareTelemetry));
    pTel->signature = 0x524D524C;
    pTel->forcePercent = 30;

    InitRealGpuCounter();
    ReadRealCpuPercent();
    ScanRealCpuAndMachineType();
    ScanRealGpus();
    ScanRealStorageMemoryAndSecurity();

    Sleep(150);
    pTel->baselineCpuPercent = ReadRealCpuPercent();
    pTel->baselineGpuPercent = ReadRealGpuPercent();
    pTel->baselinePingMs = ReadRealPingMs();
    pTel->liveTempCelsius = ReadRealAcpiTempCelsius();
    pTel->crc32Integrity = ComputeCrc32Integrity(pTel);
    return true;
}

extern "C" __declspec(dllexport) void RK_Real_SetPowerState(bool turnOn, uint8_t targetForcePercent) {
    if (!pTel) return;
    pTel->isEngineOn = turnOn ? 1 : 0;
    pTel->forcePercent = targetForcePercent;

    if (turnOn) {
        pTel->baselineCpuPercent = (pTel->liveCpuPercent > 0.1f) ? pTel->liveCpuPercent : ReadRealCpuPercent();
        pTel->baselineGpuPercent = pTel->liveGpuPercent;
        pTel->baselineRamPercent = pTel->liveRamPercent;
        pTel->baselinePingMs = pTel->livePingMs;

        timeBeginPeriod(1);
        uint64_t freed = PerformRealRamTrim();
        pTel->realRamFreedBytes += freed;
        pTel->optimizationsApplied++;
        sprintf_s(pTel->activeTargetText, "Optimizacion Real Activa (%d%%)", targetForcePercent);
    } else {
        timeEndPeriod(1);
        strcpy_s(pTel->activeTargetText, "En Espera (Apagado)");
    }
    pTel->crc32Integrity = ComputeCrc32Integrity(pTel);
}
// ==================== FIN PARTE 9 DE 10 ====================
// ==================== PARTE 10 DE 10: RealEngine.cpp ====================
extern "C" __declspec(dllexport) void RK_Real_StepTelemetry() {
    if (!pTel) return;
    tickStep++;

    pTel->liveCpuPercent = ReadRealCpuPercent();
    pTel->liveGpuPercent = ReadRealGpuPercent();

    MEMORYSTATUSEX mem = { sizeof(MEMORYSTATUSEX) };
    if (GlobalMemoryStatusEx(&mem)) {
        pTel->liveRamPercent = (float)mem.dwMemoryLoad;
    }

    SYSTEM_POWER_STATUS pwr;
    if (GetSystemPowerStatus(&pwr)) {
        if (pwr.ACLineStatus == 1) {
            if (pwr.BatteryFlag != 128 && pwr.BatteryLifePercent <= 100) {
                sprintf_s(pTel->powerModeText, "Corriente AC (%d%%)", pwr.BatteryLifePercent);
            } else {
                strcpy_s(pTel->powerModeText, "Corriente Directa AC");
            }
        } else {
            sprintf_s(pTel->powerModeText, "Modo Bateria (%d%%)", pwr.BatteryLifePercent);
        }
    }

    if ((tickStep % 4) == 0) {
        uint32_t ping = ReadRealPingMs();
        if (ping > 0) pTel->livePingMs = ping;
        pTel->liveTempCelsius = ReadRealAcpiTempCelsius();
    }

    if (pTel->isEngineOn == 1) {
        HWND hFg = GetForegroundWindow();
        if (hFg) {
            DWORD pid = 0;
            GetWindowThreadProcessId(hFg, &pid);
            if (pid > 4 && pid != GetCurrentProcessId()) {
                HANDLE hProc = OpenProcess(PROCESS_QUERY_LIMITED_INFORMATION | PROCESS_SET_INFORMATION, FALSE, pid);
                if (hProc) {
                    SetPriorityClass(hProc, ABOVE_NORMAL_PRIORITY_CLASS);
                    wchar_t exePath[MAX_PATH] = { 0 };
                    DWORD sz = MAX_PATH;
                    if (QueryFullProcessImageNameW(hProc, 0, exePath, &sz)) {
                        wchar_t* fileName = wcsrchr(exePath, L'\\');
                        fileName = fileName ? fileName + 1 : exePath;
                        char narrowName[48] = { 0 };
                        WideCharToMultiByte(CP_UTF8, 0, fileName, -1, narrowName, sizeof(narrowName) - 1, NULL, NULL);
                        sprintf_s(pTel->activeTargetText, "Acelerando: %s", narrowName);
                    }
                    CloseHandle(hProc);
                }
            }
        }

        uint32_t interval = (pTel->forcePercent >= 100) ? 4 : 12; if ((tickStep % interval) == 0) {
            uint64_t freed = PerformRealRamTrim();
            if (freed > 0) {
                pTel->realRamFreedBytes += freed;
                pTel->optimizationsApplied++;
            }
        }
    }

    pTel->systemStable = (pTel->diskHealthy == 1 && pTel->ramHealthy == 1 && pTel->liveCpuPercent < 95.0f) ? 1 : 0;
    pTel->crc32Integrity = ComputeCrc32Integrity(pTel);
}

extern "C" __declspec(dllexport) void RK_Real_Shutdown() {
    timeEndPeriod(1);
    if (hGpuQuery) {
        PdhCloseQuery(hGpuQuery);
        hGpuQuery = NULL;
    }
    if (pTel) {
        UnmapViewOfFile(pTel);
        pTel = nullptr;
    }
    if (hMap) {
        CloseHandle(hMap);
        hMap = NULL;
    }
}
// ==================== FIN PARTE 10 DE 10 ====================
