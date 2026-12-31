\# 03. GUÍA DE COMPILACIÓN Y MANTENIMIENTO (PARA APRENDER Y ESCALAR)



\## 1. Cómo Compilar el Motor C++ (`RealEngine.dll`)

```cmd

g++ -shared -O3 -std=c++20 "C:\\RommauStudios\\RommauReal\\CoreCpp\\RealEngine.cpp" -o "C:\\RommauStudios\\RommauReal\\Bin\\RealEngine.dll" -lpdh -lpsapi -lwinmm -liphlpapi -lws2\_32 -lwbemuuid -lole32 -loleaut32

```



\## 2. Cómo Compilar Cada Aplicación C# (.NET 8)

\- \*\*Free (30%):\*\* `dotnet build "C:\\RommauStudios\\RommauReal\\FreeApp\\RommauFree.csproj" -c Release`

\- \*\*Pro (100%):\*\* `dotnet build "C:\\RommauStudios\\RommauReal\\ProApp\\RommauPro.csproj" -c Release`

\- \*\*Pro/Developer:\*\* `dotnet build "C:\\RommauStudios\\RommauReal\\ProDevApp\\RommauProDev.csproj" -c Release`

\- \*\*Creator Studio:\*\* `dotnet build "C:\\RommauStudios\\RommauReal\\CreatorApp\\RommauCreator.csproj" -c Release`



\## 3. Cómo Está Organizado `CreatorApp` (Código Limpio y Modular)

\- `NativeBridge.cs`: Estructura de memoria compartida (`StructLayout Pack=1`) y llamadas `DllImport` a C++.

\- `CreatorSecurity.cs`: Hash SHA-256 con `Salt` para proteger credenciales sin secretos expuestos en el código.

\- `SafeRepairEngine.cs`: Correlación de eventos con servicios implicados, copias de seguridad (`.json`), rollback e informes anónimos.

\- `Tab1\_Home.cs` a `Tab8\_Settings.cs`: Cada pestaña vive en su propio archivo independiente (< 100 líneas) para facilitar mejoras sin romper otras pantallas.

\- `Program.cs`: Ventana principal, bucle de telemetría (1000 ms) y atajo de Pantalla Completa (`F11`).



\## 4. Buenas Prácticas para Futuras Mejoras

1\. Modifica siempre \*\*un archivo por vez\*\* y compila en modo `Release` antes de abrir el `.exe`.

2\. Mantén el empaquetado de memoria idéntico (`#pragma pack(push, 1)` en C++ y `Pack = 1` en C#) si agregas nuevos sensores.

3\. Nunca guardes contraseñas en texto plano; usa siempre `CreatorSecurity.ComputeHash()`.



