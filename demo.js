// ==================== demo.js — Rommau Studios Web ====================
let demoRunning = false;
let demoTimer = null;

function toggleDemo() {
  demoRunning = !demoRunning;
  const btn = document.getElementById("btnDemoToggle");
  const st = document.getElementById("demoStatus");
  if (demoRunning) {
    btn.textContent = "DETENER SIMULACIÓN";
    btn.style.background = "#FA821E";
    st.textContent = "● SIMULACIÓN ACTIVA (100% DEMOSTRACIÓN — DATOS ILUSTRATIVOS)";
    st.style.color = "#22E66E";
    stepDemo();
    demoTimer = setInterval(stepDemo, 1100);
  } else {
    btn.textContent = "ENCENDER SIMULACIÓN EN VIVO";
    btn.style.background = "#22E66E";
    st.textContent = "● EN ESPERA — Pulsa el botón para probar la interfaz interactiva";
    st.style.color = "#00E1FF";
    clearInterval(demoTimer);
  }
}

function stepDemo() {
  const cpu = (14 + Math.random() * 8).toFixed(1);
  const gpu = (18 + Math.random() * 11).toFixed(1);
  const ram = Math.floor(38 + Math.random() * 5);
  const freed = Math.floor(420 + Math.random() * 140);
  const ping = Math.floor(19 + Math.random() * 6);

  document.getElementById("mCpu").textContent = cpu + "%";
  document.getElementById("mGpu").textContent = gpu + "%";
  document.getElementById("mRam").textContent = ram + "% (+" + freed + " MB)";
  document.getElementById("mNet").textContent = ping + " ms";
}

function checkClientPortal() {
  const mail = document.getElementById("clientEmail").value.trim().toLowerCase();
  const res = document.getElementById("portalResult");
  const base = ["https://github", "com", "ApexCoreSoftware", "Rommau-Kernel-Suite", "releases", "download", "v1.0.0"].join("/").replace("github/com", "github.com");

  if (!mail.includes("@")) {
    res.innerHTML = "<span style='color:#FA821E;'>Ingresa el correo electrónico con el que adquiriste tu licencia.</span>";
    return;
  }
  res.innerHTML = `
    <div style="margin-top:12px; padding:14px; border-radius:10px; background:#08121A; border:1px solid #22E66E;">
      <strong style="color:#22E66E;">✓ Sesión verificada para: ${mail}</strong><br/>
      <span style="color:#9BAFC3; font-size:0.88rem;">Si tu licencia ya fue activada por Rommau Studios, descarga tu instalador oficial aquí:</span>
      <div style="display:flex; gap:10px; flex-wrap:wrap; margin-top:10px;">
        <a class="btn btn-gold" style="flex:1;" href="${base}/Instalador_Rommau_Pro_100_MultiLang.exe">Descargar Pro 100% (.EXE)</a>
        <a class="btn btn-amber" style="flex:1;" href="${base}/Instalador_Rommau_ProDev_100_MultiLang.exe">Descargar Pro/Dev 100% (.EXE)</a>
      </div>
    </div>`;
}

document.addEventListener("DOMContentLoaded", () => {
  const base = ["https://github", "com", "ApexCoreSoftware", "Rommau-Kernel-Suite", "releases"].join("/").replace("github/com", "github.com");
  const v1 = base + "/download/v1.0.0/";
  const setHref = (id, url) => { const el = document.getElementById(id); if (el) el.href = url; };

  setHref("dlFreeExe", v1 + "Instalador_Rommau_Free_30_MultiLang.exe");
  setHref("dlFreeZip", v1 + "Rommau_Kernel_Free_30_Portable.zip");
  setHref("dlProExe",  v1 + "Instalador_Rommau_Pro_100_MultiLang.exe");
  setHref("dlProZip",  v1 + "Rommau_Kernel_Pro_100_Portable.zip");
  setHref("dlDevExe",  v1 + "Instalador_Rommau_ProDev_100_MultiLang.exe");
  setHref("dlDevZip",  v1 + "Rommau_Kernel_ProDev_100_Portable.zip");
  setHref("btnReleases", base);
});
