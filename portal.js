async function consultarLicenciaCliente() {
  const input = document.getElementById('clientEmail');
  const box = document.getElementById('portalResult');
  if (!input || !box) return;
  const email = input.value.trim().toLowerCase();
  if (!email.includes('@')) { alert('Ingresa un correo electrónico válido.'); return; }

  box.style.marginTop = '12px';
  box.style.padding = '12px';
  box.style.borderRadius = '8px';
  box.style.background = '#0b0d12';
  box.style.border = '1px solid #00d2ff';
  box.innerHTML = '<span style="color:#00d2ff;">Consultando estado de licencia...</span>';

  try {
    const url = 'https://githubusercontent.com' + Date.now();
    const res = await fetch(url);
    const lista = await res.json();
    const lic = lista.find(c => (c.Correo || '').toLowerCase() === email && (c.Estado || '').toUpperCase() === 'ACTIVO');

    if (lic) {
      box.style.border = '1px solid #00e68a';
      box.innerHTML = '<strong style="color:#00e68a;">✔ Licencia Activa — ' + lic.Nombre + ' (' + lic.Edicion + ')</strong><br><span style="color:#00d2ff;font-family:monospace;">Código de Activación: <strong>' + lic.CodigoActivacion + '</strong></span>';
    } else {
      box.style.border = '1px solid #f87171';
      box.innerHTML = '<strong style="color:#f87171;">✖ No se encontró una licencia activa para ' + email + '</strong><br><small style="color:#94a3b8;">Si acabas de comprar, aguarda unos minutos o envía tu comprobante a rommauestudios@outlook.com.</small>';
    }
  } catch (e) {
    box.style.border = '1px solid #facc15';
    box.innerHTML = '<span style="color:#facc15;">Error de conexión al consultar licencias.</span>';
  }
}
