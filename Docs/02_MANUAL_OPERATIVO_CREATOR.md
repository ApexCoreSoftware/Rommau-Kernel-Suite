\# 02. MANUAL OPERATIVO — ARCHITECT STUDIO (RommauCreator.exe)



\## Acceso y Atajos

\- \*\*Credencial Inicial:\*\* `ROMMAU-CREATOR-MASTER-KEY-2026` (validada con hash criptográfico SHA-256 en `Bin\\admin\_auth.dat`).

\- \*\*Pantalla Completa:\*\* Tecla `F11` o botón superior `\[ ] Pantalla Completa (F11)`.



\## Las 8 Pestañas

1\. \*\*Inicio (Centro de Control):\*\* Muestra sensores verificados (ej. `5/6`), semáforo de alertas (`Verde / Amarillo / Rojo`) y tabla con la API exacta de cada sensor.

2\. \*\*Escáner Forense:\*\* Separa procesos activos (RAM) de eventos reales de Windows. Correlaciona cada evento con el servicio o componente implicado para no culpar procesos inocentes.

3\. \*\*Reparaciones (Flujo Comprobable en 4 Pasos):\*\*

&#x20;  - \*\*Paso 1 (`Simular y Evaluar`):\*\* Comprueba compatibilidad y evalúa el riesgo antes de actuar.

&#x20;  - \*\*Paso 2 (`Backup y Aplicar`):\*\* Guarda instantánea verificada en `Bin\\Backups\\` y deja estado `APLICADO (SIN VERIFICAR)`.

&#x20;  - \*\*Paso 3 (`Verificar Resultado`):\*\* Comprueba estabilidad post-parche y actualiza el estado a `VERIFICADO CON ÉXITO`.

&#x20;  - \*\*Paso 4 (`Revertir`):\*\* Restaura la última copia de seguridad y deja el motor en reposo.

4\. \*\*Vista PRO:\*\* Monitorización incrustada al 100% con gráficas históricas en vivo y bitácora filtrable.

5\. \*\*Clientes:\*\* Alta, búsqueda por nombre o correo, corrección de correos equivocados, fechas de vencimiento y suspensión confirmada (guardado en `Bin\\licenses\_db.json`).

6\. \*\*Git y Actualizaciones:\*\* Firmado SHA-256 de reglas, retirada de parches defectuosos y sincronización Git (`$0`).

7\. \*\*Historial:\*\* Auditoría completa y exportación de informes profesionales anonimizados (ocultando datos privados del cliente).

8\. \*\*Configuración:\*\* Cambio de contraseña maestra SHA-256 y diagnóstico de compatibilidad y permisos del sistema.



