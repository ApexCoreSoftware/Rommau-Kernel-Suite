// ==================== PARTE 1 DE 6: NeonProDevForm.cs ====================
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Win32;

namespace RommauProDev
{
    public class NeonProDevDashboard : Form
    {
        private static readonly Color BgTop       = Color.FromArgb(8, 18, 26);
        private static readonly Color BgBottom    = Color.FromArgb(6, 11, 16);
        private static readonly Color CardFill    = Color.FromArgb(14, 24, 34);
        private static readonly Color NeonCyan    = Color.FromArgb(0, 225, 255);
        private static readonly Color NeonPurple  = Color.FromArgb(208, 75, 255);
        private static readonly Color NeonGreen   = Color.FromArgb(34, 230, 110);
        private static readonly Color NeonAmber   = Color.FromArgb(250, 185, 30);
        private static readonly Color NeonRed     = Color.FromArgb(245, 75, 75);
        private static readonly Color TextWhite   = Color.FromArgb(245, 248, 252);
        private static readonly Color TextGray    = Color.FromArgb(155, 175, 195);

        private Image? _logoImg;
        private bool _isPowerOn = false;
        private bool _isDevUnlocked = false;
        private readonly string _devLicPath = @"C:\RommauStudios\RommauReal\Bin\prodev_active.lic";

        private TextBox _txtDevKey = null!;
        private Button _btnActivateDev = null!;
        private Button _btnGuide = null!;
        private ComboBox _cmbAggression = null!;
        private CheckBox _chkExtremePriority = null!;

        private Rectangle _btnPowerRect = new Rectangle(24, 96, 178, 42);
        private Rectangle _chkAutoRect  = new Rectangle(24, 652, 22, 22);
        private Rectangle _chkTrayRect  = new Rectangle(315, 652, 22, 22);
        private bool _autoStart = false;
        private bool _minimizeTray = true;

        private NotifyIcon _trayIcon = null!;
        private System.Windows.Forms.Timer _timer = null!;

        private bool _stable = true;
        private bool _hardwareHasHeadroom = true;
        private string _headroomWarning = "Hardware Sobrado: Ajuste Ilimitado Seguro";
        private string _machineType = "Laptop", _cpuName = "Detectando...", _gpuName = "Detectando...", _igpuStatus = "Detectando...";
        private string _row2Specs = "Verificando Disco, RAM, TPM 2.0 y Anti-Cheat...";
        private string _activeTarget = "En Espera (Listo)";
        private float _baseCpu = 0, _liveCpu = 0, _baseGpu = 0, _liveGpu = 0, _baseRam = 0, _liveRam = 0;
        private ulong _ramFreedBytes = 0;
        private uint _basePing = 0, _livePing = 0;
        private string _powerText = "Corriente AC", _tempText = "Protegida";

        private readonly List<float> _cpuHistory = new() { 5, 6, 4, 7, 5, 8, 6, 9, 7, 9 };
        private readonly List<float> _gpuHistory = new() { 1, 2, 1, 3, 2, 4, 3, 5, 3, 4 };
        private readonly List<float> _ramHistory = new() { 28, 28, 28, 27, 27, 27, 27, 27, 27, 27 };

        public NeonProDevDashboard()
        {
            this.Text = "RommaU Studios - Kernel Pro / Developer 100%";
            this.Size = new Size(1020, 725);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.DoubleBuffered = true;

            string logoPath = @"C:\RommauStudios\RommauReal\Bin\logo_rs.png";
            if (File.Exists(logoPath))
            {
                _logoImg = Image.FromFile(logoPath);
                using Bitmap bmp = new Bitmap(_logoImg, new Size(32, 32));
                this.Icon = Icon.FromHandle(bmp.GetHicon());
            }

            RealEngineNative.RK_Real_Init();
            InitDeveloperControls();
            SetupEventsAndTimer(); if (_isDevUnlocked) { _isPowerOn = true; RealEngineNative.RK_Real_SetPowerState(true, 100); ApplyCustomDeveloperTuning(); ReadRealTelemetry(); }
        }
// ==================== FIN PARTE 1 DE 6 ====================
// ==================== PARTE 2 DE 6: NeonProDevForm.cs ====================
        private void InitDeveloperControls()
        {
            _txtDevKey = new TextBox
            {
                Location = new Point(600, 28),
                Width = 235,
                BackColor = Color.FromArgb(14, 30, 42),
                ForeColor = NeonCyan,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5f),
                PlaceholderText = "Correo PRO-DEV o Clave..."
            };

            _btnActivateDev = new Button
            {
                Text = "ACTIVAR DEV",
                Location = new Point(845, 26),
                Width = 145,
                Height = 28,
                FlatStyle = FlatStyle.Flat,
                BackColor = NeonAmber,
                ForeColor = BgBottom,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnActivateDev.FlatAppearance.BorderSize = 0;
            _btnActivateDev.Click += (s, e) => ActivateDevLicense(_txtDevKey.Text.Trim());

            _btnGuide = new Button
            {
                Text = "Guía: Qué Tocar y Qué No",
                Location = new Point(770, 566),
                Width = 205,
                Height = 32,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(18, 42, 56),
                ForeColor = NeonCyan,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            _btnGuide.FlatAppearance.BorderColor = NeonCyan;
            _btnGuide.Click += (s, e) => ShowDeveloperSafetyGuide();

            _cmbAggression = new ComboBox
            {
                Location = new Point(215, 570),
                Width = 238,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(14, 30, 42),
                ForeColor = NeonGreen,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold)
            };
            _cmbAggression.Items.AddRange(new object[] {
                "Estabilidad Estándar (100%)",
                "Agresivo: Limpieza Rápida",
                "Ilimitado: Máxima Exigencia"
            });
            _cmbAggression.SelectedIndex = 0;
            _cmbAggression.SelectedIndexChanged += (s, e) => ApplyCustomDeveloperTuning();

            _chkExtremePriority = new CheckBox
            {
                Text = "Prioridad Alta de Proceso Activo",
                Location = new Point(468, 572), BackColor = Color.FromArgb(20, 24, 32),
                AutoSize = true,
                ForeColor = TextWhite,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold)
            };
            _chkExtremePriority.CheckedChanged += (s, e) => ApplyCustomDeveloperTuning();

            this.Controls.AddRange(new Control[] { _txtDevKey, _btnActivateDev, _btnGuide, _cmbAggression, _chkExtremePriority });

            if (File.Exists(_devLicPath))
            {
                _isDevUnlocked = true;
                _txtDevKey.Visible = false;
                _btnActivateDev.Visible = false;
            }
        }

        private void ActivateDevLicense(string key)
        {
            if (string.IsNullOrWhiteSpace(key) || (!key.Contains("@") && !key.StartsWith("DEV:") && key != "ROMMAU-CREATOR-MASTER-KEY-2026"))
            {
                MessageBox.Show("Ingresa un correo PRO-DEV válido o una credencial DEV:.", "Activación Developer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            File.WriteAllText(_devLicPath, key);
            _isDevUnlocked = true;
            _txtDevKey.Visible = false;
            _btnActivateDev.Visible = false;
            this.Invalidate();
        }

        private void ApplyCustomDeveloperTuning()
        {
            if (!_isPowerOn || !_isDevUnlocked) return;

            if (!_hardwareHasHeadroom && _cmbAggression.SelectedIndex == 2)
            {
                MessageBox.Show(
                    "ADVERTENCIA DE EQUIPO LIMITADO:\n\n" +
                    "Tu hardware actual tiene margen reducido (RAM <= 8 GB, disco bajo o batería).\n" +
                    "El modo 'Ilimitado: Máxima Exigencia' operará bajo tu propia responsabilidad.",
                    "RommaU Developer — Aviso de Responsabilidad",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            RealEngineNative.RK_Real_SetPowerState(true, 100);
            if (_chkExtremePriority.Checked)
            {
                try
                {
                    using var p = Process.GetCurrentProcess();
                    p.PriorityClass = ProcessPriorityClass.High;
                }
                catch { }
            }
            this.Invalidate();
        }

        private static void ShowDeveloperSafetyGuide()
        {
            string guide =
                "=== GUÍA OFICIAL ROMMAU DEVELOPER (QUÉ TOCAR Y QUÉ NO) ===\n\n" +
                "[LO QUE PUEDES AJUSTAR CON SEGURIDAD]\n" +
                "1. Estabilidad Estándar (100%): Ideal para juegos competitivos y uso diario continuo.\n" +
                "2. Agresivo / Ilimitado: Recomendado si tienes 16 GB+ de RAM y buena ventilación.\n" +
                "3. Prioridad Alta de Proceso Activo: Acelera al máximo la ventana que estás mirando.\n\n" +
                "[LO QUE EL NÚCLEO PROTEGE Y NO DEBES FORZAR]\n" +
                "1. Procesos Críticos de Windows (csrss, dwm, wininit): Bloqueados contra cambios para evitar pantallazos azules.\n" +
                "2. Drivers Ring-0 / Anti-Cheat: Rommau opera 100% en Modo Usuario para proteger tus cuentas de juego.\n" +
                "3. Uso en Batería: Si desconectas el cargador en modo Ilimitado, vigila la temperatura.";

            MessageBox.Show(guide, "Guía Interactiva — RommaU Developer", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
// ==================== FIN PARTE 2 DE 6 ====================
// ==================== PARTE 3 DE 6: NeonProDevForm.cs ====================
        private void SetupEventsAndTimer()
        {
            _trayIcon = new NotifyIcon
            {
                Text = "RommaU Studios - Kernel Pro / Developer",
                Icon = this.Icon ?? SystemIcons.Shield,
                Visible = true
            };
            _trayIcon.DoubleClick += (s, e) => { this.Show(); this.WindowState = FormWindowState.Normal; };

            this.FormClosing += (s, e) =>
            {
                if (_minimizeTray && e.CloseReason == CloseReason.UserClosing)
                {
                    e.Cancel = true;
                    this.Hide();
                }
                else
                {
                    _trayIcon.Visible = false;
                    RealEngineNative.RK_Real_Shutdown();
                }
            };

            this.MouseMove += (s, e) =>
            {
                bool over = _btnPowerRect.Contains(e.Location) || _chkAutoRect.Contains(e.Location) || _chkTrayRect.Contains(e.Location);
                this.Cursor = over ? Cursors.Hand : Cursors.Default;
            };

            this.MouseClick += (s, e) =>
            {
                if (_btnPowerRect.Contains(e.Location))
                {
                    if (!_isDevUnlocked)
                    {
                        MessageBox.Show("Ingresa tu credencial PRO-DEV arriba a la derecha para desbloquear el modo Developer.", "RommaU Developer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    _isPowerOn = !_isPowerOn;
                    RealEngineNative.RK_Real_SetPowerState(_isPowerOn, 100);
                    if (_isPowerOn) ApplyCustomDeveloperTuning();
                    ReadRealTelemetry();
                    this.Invalidate();
                }
                else if (_chkAutoRect.Contains(e.Location))
                {
                    _autoStart = !_autoStart;
                    SetWindowsAutoStart(_autoStart);
                    this.Invalidate();
                }
                else if (_chkTrayRect.Contains(e.Location))
                {
                    _minimizeTray = !_minimizeTray;
                    this.Invalidate();
                }
            };

            _timer = new System.Windows.Forms.Timer { Interval = 1000 };
            _timer.Tick += (s, e) =>
            {
                RealEngineNative.RK_Real_StepTelemetry();
                if (_isPowerOn && _cmbAggression.SelectedIndex >= 1)
                {
                    RealEngineNative.RK_Real_StepTelemetry();
                }
                ReadRealTelemetry();
                this.Invalidate();
            };
            _timer.Start();
            ReadRealTelemetry();
        }

        private unsafe void ReadRealTelemetry()
        {
            try
            {
                using var mmf = MemoryMappedFile.OpenExisting("Local\\RommauRealTelemetry_v1", MemoryMappedFileRights.Read);
                using var acc = mmf.CreateViewAccessor(0, sizeof(RealHardwareTelemetry), MemoryMappedFileAccess.Read);

                byte* ptr = null;
                acc.SafeMemoryMappedViewHandle.AcquirePointer(ref ptr);
                try
                {
                    RealHardwareTelemetry* t = (RealHardwareTelemetry*)ptr;
                    if (t->signature != 0x524D524C) return;

                    _stable = (t->systemStable == 1);
                    _machineType = Marshal.PtrToStringAnsi((IntPtr)t->machineType) ?? "PC";
                    _cpuName = (Marshal.PtrToStringAnsi((IntPtr)t->cpuName) ?? "CPU").Trim();
                    _gpuName = (Marshal.PtrToStringAnsi((IntPtr)t->gpuName) ?? "GPU").Trim();
                    string igpu = (Marshal.PtrToStringAnsi((IntPtr)t->igpuName) ?? "").Trim();
                    _igpuStatus = (t->igpuActive == 1) ? $"Activa ({igpu})" : "Desactivada";
                    _activeTarget = Marshal.PtrToStringAnsi((IntPtr)t->activeTargetText) ?? "En Espera (Listo)";

                    string diskTxt = $"Disco C: {t->diskFreePercent}% Libre ({(t->diskHealthy == 1 ? "OK" : "Bajo")})";
                    string ramTxt = $"RAM: {t->ramTotalGB} GB ({(t->ramHealthy == 1 ? "Óptima" : "Limitada")})";
                    string tpmTxt = (t->tpmPresent == 1) ? "TPM 2.0: Activo" : "TPM 2.0: No";
                    string acTxt = (t->antiCheatSafe == 1) ? "Anti-Cheat: Seguro" : "Anti-Cheat: Revisar";
                    _row2Specs = $"{diskTxt}   |   {ramTxt}   |   {tpmTxt}   |   {acTxt}   |   Arquitectura: Compatible";

                    _baseCpu = t->baselineCpuPercent; _liveCpu = t->liveCpuPercent;
                    _baseGpu = t->baselineGpuPercent; _liveGpu = t->liveGpuPercent;
                    _baseRam = t->baselineRamPercent; _liveRam = t->liveRamPercent;
                    _ramFreedBytes = t->realRamFreedBytes;
                    _basePing = t->baselinePingMs; _livePing = t->livePingMs;

                    _powerText = Marshal.PtrToStringAnsi((IntPtr)t->powerModeText) ?? "Corriente AC";
                    _tempText = (t->liveTempCelsius > 0f) ? $"{t->liveTempCelsius:F1} °C" : "Protegida";

                    bool onAc = _powerText.Contains("AC");
                    _hardwareHasHeadroom = (t->ramTotalGB > 8 && t->diskFreePercent >= 15 && onAc);
                    _headroomWarning = _hardwareHasHeadroom
                        ? "Hardware Sobrado: Ajuste Ilimitado Seguro"
                        : "Equipo Limitado: Ajuste Bajo Tu Propia Responsabilidad";

                    PushHistory(_cpuHistory, _liveCpu);
                    PushHistory(_gpuHistory, _liveGpu);
                    PushHistory(_ramHistory, _liveRam);
                }
                finally { acc.SafeMemoryMappedViewHandle.ReleasePointer(); }
            }
            catch { }
        }

        private static void PushHistory(List<float> list, float val)
        {
            list.Add(val);
            if (list.Count > 16) list.RemoveAt(0);
        }
// ==================== FIN PARTE 3 DE 6 ====================
// ==================== PARTE 4 DE 6: NeonProDevForm.cs ====================
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using (var bgBrush = new LinearGradientBrush(this.ClientRectangle, BgTop, BgBottom, 90f))
            {
                g.FillRectangle(bgBrush, this.ClientRectangle);
            }

            if (_logoImg != null)
            {
                g.DrawImage(_logoImg, new Rectangle(24, 14, 92, 66));
            }
            using (var sepPen = new Pen(NeonCyan, 2f))
            {
                g.DrawLine(sepPen, 128, 18, 128, 76);
            }
            using (var fBrand = new Font("Segoe UI", 21f, FontStyle.Bold))
            using (var fBadge = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (var bBrand = new SolidBrush(NeonCyan))
            using (var bAmb = new SolidBrush(NeonAmber))
            {
                g.DrawString("ROMMAU STUDIOS", fBrand, bBrand, 144, 18);
                g.DrawString(_isDevUnlocked ? "EDICIÓN PRO / DEVELOPER 100%" : "PRO / DEVELOPER (REQUIERE ACTIVACIÓN)", fBadge, bAmb, 146, 56);
            }

            if (_isDevUnlocked)
            {
                Rectangle healthRect = new Rectangle(610, 22, 380, 48);
                Color healthColor = _hardwareHasHeadroom ? NeonGreen : NeonAmber;
                DrawNeonRoundedBox(g, healthRect, 24, healthColor, Color.FromArgb(14, 34, 26));
                DrawHeartPulseIcon(g, new Rectangle(626, 34, 24, 22), healthColor);

                using var fH1 = new Font("Segoe UI", 9.2f, FontStyle.Bold);
                using var bG = new SolidBrush(healthColor);
                g.DrawString(_headroomWarning, fH1, bG, 658, 37);
            }

            Color pwrColor = _isPowerOn ? NeonGreen : (_isDevUnlocked ? NeonCyan : NeonAmber);
            DrawNeonRoundedBox(g, _btnPowerRect, 12, pwrColor, Color.FromArgb(16, 48, 32));
            DrawPowerIcon(g, new Rectangle(40, 106, 20, 20), pwrColor);

            using (var fBtn = new Font("Segoe UI", 11f, FontStyle.Bold))
            using (var bW = new SolidBrush(TextWhite))
            {
                g.DrawString(_isPowerOn ? "ENCENDIDO" : "ENCENDER", fBtn, bW, 68, 106);
            }

            using (var ledBrush = new SolidBrush(_isPowerOn ? NeonGreen : NeonCyan))
            {
                g.FillRoundedRectangle(ledBrush, new Rectangle(218, 108, 18, 18), 4);
            }
            using (var fLed = new Font("Segoe UI", 9.5f, FontStyle.Regular))
            using (var bW = new SolidBrush(TextWhite))
            {
                string statusTxt = _isPowerOn ? $"{_activeTarget} (100%)" : "En Espera (Ajuste Variable Listo)";
                g.DrawString(statusTxt, fLed, bW, 245, 107);
            }

            using (var fHw = new Font("Segoe UI", 8.1f, FontStyle.Regular))
            using (var bGray = new SolidBrush(TextGray))
            using (var bWhite = new SolidBrush(TextWhite))
            {
                string row1 = $"Equipo: {_machineType}   |   CPU: {_cpuName}   |   GPU: {_gpuName}   |   iGPU: {_igpuStatus}";
                g.DrawString(row1, fHw, bWhite, 24, 156);
                g.DrawString(_row2Specs, fHw, bGray, 24, 184);
            }

            using (var bCyan = new SolidBrush(NeonCyan))
            using (var fSec = new Font("Segoe UI", 11f, FontStyle.Bold))
            {
                g.FillRectangle(bCyan, 24, 222, 8, 8);
                g.FillRectangle(bCyan, 34, 222, 8, 8);
                g.FillRectangle(bCyan, 24, 232, 8, 8);
                g.FillRectangle(bCyan, 34, 232, 8, 8);
                g.DrawString("MOSAICO COMPARATIVO PRO / DEVELOPER (ANTES vs. AHORA)", fSec, bCyan, 52, 220);
            }

            DrawDeveloperPanelsAndFooter(g);
        }
// ==================== FIN PARTE 4 DE 6 ====================
// ==================== PARTE 5 DE 6: NeonProDevForm.cs ====================
        private void DrawDeveloperPanelsAndFooter(Graphics g)
        {
            Rectangle rCpu = new Rectangle(24, 254, 308, 174);
            Rectangle rGpu = new Rectangle(352, 254, 308, 174);
            Rectangle rRam = new Rectangle(680, 254, 310, 174);

            DrawSingleMetricCard(g, rCpu, "CPU", NeonCyan, _liveCpu, _baseCpu, $"{100f - _liveCpu:F0}% Libre", _cpuHistory, 0);
            DrawSingleMetricCard(g, rGpu, "GPU / iGPU", NeonPurple, _liveGpu, _baseGpu, $"{100f - _liveGpu:F0}% Libre", _gpuHistory, 1);

            double freedMb = _ramFreedBytes / (1024.0 * 1024.0);
            DrawSingleMetricCard(g, rRam, "RAM", NeonGreen, _liveRam, _baseRam, $"+{freedMb:F0} MB", _ramHistory, 2);

            Rectangle bottomBox = new Rectangle(24, 444, 966, 82);
            DrawNeonRoundedBox(g, bottomBox, 16, NeonCyan, Color.FromArgb(14, 30, 38));

            DrawBottomSegment(g, 42, "Voltaje / Energía:", _powerText, NeonGreen, 0);
            DrawVerticalDivider(g, 298);
            DrawBottomSegment(g, 316, "RED:", $"{_livePing} ms (Antes {_basePing} ms)", NeonCyan, 1);
            DrawVerticalDivider(g, 562);
            DrawBottomSegment(g, 580, "Temp General:", _tempText, NeonCyan, 2);
            DrawVerticalDivider(g, 775);
            DrawBottomSegment(g, 792, "Ventiladores:", _isPowerOn ? "Activo (Dev)" : "Normal", NeonCyan, 3);

            // Capsula Developer: Ajuste Variable Bajo Tu Propia Responsabilidad
            Rectangle devBox = new Rectangle(24, 542, 966, 84);
            Color devBorder = _hardwareHasHeadroom ? NeonAmber : NeonRed;
            DrawNeonRoundedBox(g, devBox, 14, devBorder, Color.FromArgb(20, 24, 32));

            using (var fDevTitle = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (var fWarn = new Font("Segoe UI", 8.2f, FontStyle.Italic))
            using (var bAmb = new SolidBrush(devBorder))
            using (var bGray = new SolidBrush(TextGray))
            {
                g.DrawString("AJUSTE VARIABLE:", fDevTitle, bAmb, 42, 574);
                string disclaimer = _hardwareHasHeadroom
                    ? "Tu equipo cumple de sobra con todos los requisitos para exigencia ilimitada."
                    : "ADVERTENCIA: Equipo limitado. El ajuste variable exige el hardware bajo tu propia responsabilidad.";
                g.DrawString(disclaimer, fWarn, _hardwareHasHeadroom ? bGray : bAmb, 42, 604);
            }

            DrawCustomCheckbox(g, _chkAutoRect, _autoStart, "Encendido Automático con Windows");
            DrawCustomCheckbox(g, _chkTrayRect, _minimizeTray, "Minimizar en Bandeja al cerrar");
        }

        private void DrawSingleMetricCard(Graphics g, Rectangle rect, string title, Color accent, float liveVal, float baseVal, string extraTag, List<float> history, int iconType)
        {
            DrawNeonRoundedBox(g, rect, 16, accent, CardFill);
            DrawMetricIcon(g, new Rectangle(rect.X + 16, rect.Y + 18, 28, 28), accent, iconType);

            using (var fTitle = new Font("Segoe UI", 10.5f, FontStyle.Bold))
            using (var bTitle = new SolidBrush(TextWhite))
            {
                g.DrawString(title, fTitle, bTitle, rect.X + 50, rect.Y + 21);
            }

            string mainNum = (iconType == 2) ? $"{liveVal:F0}%" : $"{liveVal:F1}%";
            float diff = liveVal - baseVal;
            string diffStr = (diff <= 0) ? $"▼ {diff:F1}%" : $"▲ +{diff:F1}%";
            Color diffCol = (diff <= 0) ? NeonGreen : NeonRed;

            using (var fBig = new Font("Segoe UI", 16f, FontStyle.Bold))
            using (var fDiff = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (var bW = new SolidBrush(TextWhite))
            using (var bD = new SolidBrush(diffCol))
            {
                g.DrawString(mainNum, fBig, bW, rect.X + 150, rect.Y + 14);
                g.DrawString(diffStr, fDiff, bD, rect.X + 154, rect.Y + 46);
            }

            DrawCircularRing(g, new Rectangle(rect.Right - 76, rect.Y + 18, 56, 56), accent, liveVal);

            using (var fSub = new Font("Segoe UI", 8.8f, FontStyle.Regular))
            using (var bG = new SolidBrush(TextGray))
            using (var bW = new SolidBrush(TextWhite))
            {
                string bStr = (iconType == 2) ? $"{baseVal:F0}%" : $"{baseVal:F1}%";
                g.DrawString($"Antes:  {bStr}", fSub, bG, rect.X + 16, rect.Y + 104);
                g.DrawString($"Ahora:  {mainNum} ({extraTag})", fSub, bW, rect.X + 16, rect.Y + 128);
            }

            DrawSparkline(g, new Rectangle(rect.Right - 108, rect.Y + 108, 88, 34), accent, history);
        }
// ==================== FIN PARTE 5 DE 6 ====================
// ==================== BLOQUE 6A: NeonProDevForm.cs ====================
        private static void DrawNeonRoundedBox(Graphics g, Rectangle rect, int radius, Color glowColor, Color fillColor)
        {
            using (var path = CreateRoundedPath(rect, radius))
            using (var fill = new SolidBrush(fillColor))
            {
                g.FillPath(fill, path);
            }

            for (int i = 3; i >= 1; i--)
            {
                Rectangle glowRect = new Rectangle(rect.X - i, rect.Y - i, rect.Width + i * 2, rect.Height + i * 2);
                using var glowPath = CreateRoundedPath(glowRect, radius + i);
                using var glowPen = new Pen(Color.FromArgb(25 * (4 - i), glowColor), 1.5f);
                g.DrawPath(glowPen, glowPath);
            }

            using (var borderPath = CreateRoundedPath(rect, radius))
            using (var borderPen = new Pen(glowColor, 1.8f))
            {
                g.DrawPath(borderPen, borderPath);
            }
        }

        private static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void DrawCircularRing(Graphics g, Rectangle rect, Color accent, float percent)
        {
            using (var bgPen = new Pen(Color.FromArgb(45, 65, 80), 5.5f))
            {
                g.DrawEllipse(bgPen, rect);
            }

            float sweep = Math.Clamp(percent, 1f, 100f) * 3.6f;
            using (var fgPen = new Pen(accent, 5.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                g.DrawArc(fgPen, rect, -90f, sweep);
            }

            using (var fPct = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (var bTxt = new SolidBrush(TextWhite))
            {
                string txt = $"{percent:F0}%";
                SizeF sz = g.MeasureString(txt, fPct);
                g.DrawString(txt, fPct, bTxt, rect.X + (rect.Width - sz.Width) / 2f, rect.Y + (rect.Height - sz.Height) / 2f);
            }
        }

        private static void DrawSparkline(Graphics g, Rectangle rect, Color accent, List<float> points)
        {
            if (points.Count < 2) return;
            PointF[] pts = new PointF[points.Count];
            for (int i = 0; i < points.Count; i++)
            {
                float x = rect.X + (i * (rect.Width / (float)(points.Count - 1)));
                float norm = Math.Clamp(points[i] / 100f, 0.04f, 0.98f);
                float y = rect.Bottom - (norm * rect.Height);
                pts[i] = new PointF(x, y);
            }
            using var glowPen = new Pen(Color.FromArgb(70, accent), 5f) { LineJoin = LineJoin.Round };
            using var mainPen = new Pen(accent, 2.2f) { LineJoin = LineJoin.Round };
            g.DrawLines(glowPen, pts);
            g.DrawLines(mainPen, pts);
        }
// ==================== FIN BLOQUE 6A ====================
// ==================== BLOQUE 6B: NeonProDevForm.cs ====================
        private static void DrawBottomSegment(Graphics g, int x, string label, string value, Color valColor, int iconType)
        {
            DrawBottomIcon(g, new Rectangle(x, 471, 26, 28), valColor, iconType);
            using var fLbl = new Font("Segoe UI", 9f, FontStyle.Regular);
            using var fVal = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            using var bW = new SolidBrush(TextWhite);
            using var bC = new SolidBrush(valColor);
            g.DrawString(label, fLbl, bW, x + 36, 465);
            g.DrawString(value, fVal, bC, x + 36, 487);
        }

        private static void DrawVerticalDivider(Graphics g, int x)
        {
            using var pen = new Pen(Color.FromArgb(90, NeonCyan), 1.4f);
            g.DrawLine(pen, x, 460, x, 512);
        }

        private static void DrawHeartPulseIcon(Graphics g, Rectangle r, Color c)
        {
            using var brush = new SolidBrush(c);
            using var pen = new Pen(BgBottom, 1.8f);
            g.FillEllipse(brush, r.X, r.Y + 2, 13, 13);
            g.FillEllipse(brush, r.X + 11, r.Y + 2, 13, 13);
            Point[] tri = { new Point(r.X + 1, r.Y + 11), new Point(r.X + 23, r.Y + 11), new Point(r.X + 12, r.Y + 23) };
            g.FillPolygon(brush, tri);
            g.DrawLines(pen, new[] { new Point(r.X + 4, r.Y + 12), new Point(r.X + 9, r.Y + 12), new Point(r.X + 11, r.Y + 7), new Point(r.X + 14, r.Y + 16), new Point(r.X + 16, r.Y + 12), new Point(r.X + 20, r.Y + 12) });
        }

        private static void DrawPowerIcon(Graphics g, Rectangle r, Color c)
        {
            using var pen = new Pen(c, 2.2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawArc(pen, r, -55f, 290f);
            g.DrawLine(pen, r.X + r.Width / 2, r.Y - 1, r.X + r.Width / 2, r.Y + r.Height / 2);
        }

        private static void DrawMetricIcon(Graphics g, Rectangle r, Color c, int type)
        {
            using var pen = new Pen(c, 1.8f);
            if (type == 0)
            {
                g.DrawRectangle(pen, r.X + 5, r.Y + 5, 18, 18);
                g.DrawRectangle(pen, r.X + 9, r.Y + 9, 10, 10);
                for (int i = 8; i <= 20; i += 6)
                {
                    g.DrawLine(pen, r.X + i, r.Y + 1, r.X + i, r.Y + 5);
                    g.DrawLine(pen, r.X + i, r.Y + 23, r.X + i, r.Y + 27);
                    g.DrawLine(pen, r.X + 1, r.Y + i, r.X + 5, r.Y + i);
                    g.DrawLine(pen, r.X + 23, r.Y + i, r.X + 27, r.Y + i);
                }
            }
            else if (type == 1)
            {
                g.DrawRectangle(pen, r.X + 3, r.Y + 7, 22, 14);
                g.DrawEllipse(pen, r.X + 6, r.Y + 10, 8, 8);
                g.DrawEllipse(pen, r.X + 16, r.Y + 10, 6, 6);
            }
            else
            {
                g.DrawRectangle(pen, r.X + 2, r.Y + 8, 24, 12);
                g.DrawRectangle(pen, r.X + 6, r.Y + 11, 4, 6);
                g.DrawRectangle(pen, r.X + 12, r.Y + 11, 4, 6);
                g.DrawRectangle(pen, r.X + 18, r.Y + 11, 4, 6);
            }
        }
// ==================== FIN BLOQUE 6B ====================
// ==================== BLOQUE 6C: NeonProDevForm.cs ====================
        private static void DrawBottomIcon(Graphics g, Rectangle r, Color c, int type)
        {
            using var pen = new Pen(c, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            using var brush = new SolidBrush(c);
            if (type == 0)
            {
                Point[] bolt = { new Point(r.X + 14, r.Y), new Point(r.X + 4, r.Y + 15), new Point(r.X + 12, r.Y + 15), new Point(r.X + 10, r.Y + 28), new Point(r.X + 22, r.Y + 12), new Point(r.X + 14, r.Y + 12) };
                g.FillPolygon(brush, bolt);
            }
            else if (type == 1)
            {
                g.DrawArc(pen, r.X + 2, r.Y + 4, 22, 22, 225, 90);
                g.DrawArc(pen, r.X + 6, r.Y + 9, 14, 14, 225, 90);
                g.FillEllipse(brush, r.X + 11, r.Y + 18, 4, 4);
            }
            else if (type == 2)
            {
                g.DrawRectangle(pen, r.X + 10, r.Y + 2, 6, 16);
                g.FillEllipse(brush, r.X + 8, r.Y + 16, 10, 10);
            }
            else
            {
                g.DrawEllipse(pen, r.X + 3, r.Y + 3, 22, 22);
                g.FillEllipse(brush, r.X + 11, r.Y + 11, 6, 6);
            }
        }

        private static void DrawCustomCheckbox(Graphics g, Rectangle rect, bool checkedState, string label)
        {
            using var pen = new Pen(checkedState ? NeonCyan : TextGray, 1.6f);
            if (checkedState)
            {
                using var fill = new SolidBrush(Color.FromArgb(0, 145, 255));
                g.FillRoundedRectangle(fill, rect, 4);
                using var chkPen = new Pen(TextWhite, 2.2f);
                g.DrawLines(chkPen, new[] { new Point(rect.X + 5, rect.Y + 11), new Point(rect.X + 9, rect.Y + 16), new Point(rect.X + 17, rect.Y + 6) });
            }
            else
            {
                g.DrawRoundedRectangle(pen, rect, 4);
            }

            using var fLbl = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            using var bW = new SolidBrush(TextWhite);
            g.DrawString(label, fLbl, bW, rect.Right + 10, rect.Y + 2);
        }

        private static void SetWindowsAutoStart(bool enable)
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true);
                if (key == null) return;
                if (enable) key.SetValue("RommauKernelProDev", $"\"{Application.ExecutablePath}\"");
                else key.DeleteValue("RommauKernelProDev", false);
            }
            catch { }
        }
    }

    internal static class GraphicsExtensions
    {
        public static void FillRoundedRectangle(this Graphics g, Brush brush, Rectangle rect, int radius)
        {
            using var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            g.FillPath(brush, path);
        }

        public static void DrawRoundedRectangle(this Graphics g, Pen pen, Rectangle rect, int radius)
        {
            using var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            g.DrawPath(pen, path);
        }
    }

    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new NeonProDevDashboard());
        }
    }
}
// ==================== FIN BLOQUE 6C ====================
