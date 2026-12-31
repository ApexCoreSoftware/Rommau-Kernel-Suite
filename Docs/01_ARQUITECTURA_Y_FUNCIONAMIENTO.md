\# 01. ARQUITECTURA TÉCNICA — ROMMAU REAL ECOSYSTEM



\## 1. Visión General del Sistema

El ecosistema RommauReal se divide en un núcleo nativo de bajo nivel (C++20) y cuatro aplicaciones de interfaz (.NET 8 Windows Forms), comunicados en tiempo real mediante Memoria Compartida (Memory-Mapped Files) sin depender de servidores externos.



\## 2. Componentes Principales (C:\\RommauStudios\\RommauReal)

\- \*\*CoreCpp\\RealEngine.cpp / RealEngine.h\*\* -> Compila en `Bin\\RealEngine.dll`.

&#x20; \* \*\*CPU Real:\*\* Lee tiempos del procesador mediante Win32 `GetSystemTimes`.

&#x20; \* \*\*GPU / iGPU Real:\*\* Lee contadores de hardware mediante Windows PDH (`\\GPU Engine(\*)\\Utilization Percentage`).

&#x20; \* \*\*RAM Física Real:\*\* Lee memoria con `GlobalMemoryStatusEx` y libera Working Set inactivo con `EmptyWorkingSet`.

&#x20; \* \*\*Red Real:\*\* Mide latencia real con paquetes ICMP Echo (`IcmpSendEcho`).

&#x20; \* \*\*Temperatura Real:\*\* Consulta `MSAcpi\_ThermalZoneTemperature` vía WMI. Si la BIOS la bloquea, devuelve `-1.0` para nunca inventar datos.

\- \*\*FreeApp\*\* -> Compila en `Bin\\RommauFree.exe` (Edición Gratuita al 30% de fuerza).

\- \*\*ProApp\*\* -> Compila en `Bin\\RommauPro.exe` (Edición Comercial al 100% con auto-encendido al abrir).

\- \*\*ProDevApp\*\* -> Compila en `Bin\\RommauProDev.exe` (Edición Entusiastas al 100% + Ajuste Variable + Guía de Seguridad).

\- \*\*CreatorApp\*\* -> Compila en `Bin\\RommauCreator.exe` (Architect Studio — Consola Maestro de 8 Pestañas).



\## 3. Regla de Honestidad de Datos

Ningún módulo fabrica métricas falsas. Si un sensor no está disponible, se reporta explícitamente como `No disponible (Protegido por BIOS)`.



