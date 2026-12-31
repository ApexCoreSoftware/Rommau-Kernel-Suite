\# 04. DIAGNÓSTICO DE ERRORES Y SOLUCIONES RÁPIDAS (TROUBLESHOOTING)



\## 1. Errores de Compilación (C++ y C#)

\- \*\*Error `CS0103` o `CS0246` (`RealEngineNative` o `RealHardwareTelemetry` no existe):\*\*

&#x20; \* \*\*Causa:\*\* Falta el archivo puente `NativeBridge.cs` en esa carpeta de aplicación o tiene un `namespace` distinto.

&#x20; \* \*\*Solución:\*\* Verificar que `NativeBridge.cs` exista en la carpeta y tenga el mismo `namespace` que el proyecto (`RommauFree`, `RommauPro`, `RommauProDev` o `RommauCreator`).

\- \*\*Error `redefinition of ...` al compilar `RealEngine.cpp`:\*\*

&#x20; \* \*\*Causa:\*\* Se pegó dos veces la misma función dentro del archivo `.cpp`.

&#x20; \* \*\*Solución:\*\* Revisar el número de línea que indica `g++` y eliminar la copia repetida.

\- \*\*Error `MSB3027` / Archivo bloqueado al compilar (`Rommau...exe está siendo usado`):\*\*

&#x20; \* \*\*Causa:\*\* El programa sigue abierto en pantalla o minimizado en la bandeja del reloj.

&#x20; \* \*\*Solución:\*\* Cerrarlo desde el icono junto al reloj o ejecutar `taskkill /F /IM RommauFree.exe` (o el `.exe` correspondiente) antes de compilar.



\## 2. Errores en Ejecución (En tu PC o en la del Cliente)

\- \*\*`DllNotFoundException: RealEngine.dll`:\*\*

&#x20; \* \*\*Causa:\*\* Se entregó al cliente solo el `.exe` sin acompañarlo de `RealEngine.dll` (y las librerías `.dll` de MinGW si la PC del cliente no tiene compilador).

&#x20; \* \*\*Solución:\*\* Empaquetar siempre el `.exe` junto con `RealEngine.dll`, `logo\_rs.png` y las dependencias nativas en la misma carpeta de distribución.

\- \*\*Sensores en `0.0%` o Temperatura en `No disponible (BIOS)`:\*\*

&#x20; \* \*\*Causa:\*\* No es un fallo del programa; las laptops modernas protegen la lectura térmica ACPI por seguridad del fabricante o el contador PDH tarda 1 segundo en estabilizarse.

&#x20; \* \*\*Solución:\*\* Esperar 2 segundos tras abrir la app; el sistema nunca inventará valores falsos si el hardware no los expone.

\- \*\*Olvido de Contraseña en `RommauCreator.exe`:\*\*

&#x20; \* \*\*Causa:\*\* El archivo `Bin\\admin\_auth.dat` contiene el hash SHA-256 de una clave personalizada olvidada.

&#x20; \* \*\*Solución:\*\* Borrar `C:\\RommauStudios\\RommauReal\\Bin\\admin\_auth.dat` y volver a abrir `RommauCreator.exe`; se restablecerá automáticamente a la clave maestra inicial (`ROMMAU-CREATOR-MASTER-KEY-2026`).



\## 3. Checklist de Test Rápido Antes de Entregar a un Cliente

1\. Verificar que `RealEngine.dll` y `logo\_rs.png` estén en `Bin\\`.

2\. Comprobar que el botón `ENCENDER` cambie el estado a verde y libere RAM real (`+XX MB`).

3\. Confirmar en `RommauCreator` -> Pestaña 7 (`Historial`) que las reparaciones pasen a estado `VERIFICADO CON ÉXITO` y el informe exportado oculte datos privados.



