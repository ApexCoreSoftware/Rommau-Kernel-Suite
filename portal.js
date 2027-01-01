async function consultarLicenciaCliente() {
  const input = document.querySelector('#clientes input, input[type="email"], input[type="text"]');
  if (!input) return;
  const email = input.value.trim().toLowerCase();
  if (!email.includes('@')) { alert('Ingresa un correo electrónico válido.'); return; }

  let box = document.getElementById('portal-live-box');
  if (!box) {
    box = document.createElement('div');
    box.id = 'portal-live-box';
    box.style.cssText = 'margin-top:14px;padding:14px;border-radius:10px;background:#0f131c;font-size:13.5px;';
    input.parentElement.appendChild(box);
  }

  box.style.border = '1px solid #00d2ff';
  box.innerHTML = '<span style="color:#00d2ff;">Consultando registro de licencias...</span>';

  try {
    const u = 'https://githubusercontent.com' + Date.now();
    const res = await fetch(u);
    const lista = await res.json();
    const lic = lista.find(c => (c.Correo || '').toLowerCase() === email && (c.Estado || '').toUpperCase() === 'ACTIVO');

    if (lic) {
      box.style.border = '1px solid #00e68a';
      box.innerHTML = `<div style="color:#00e68a;font-weight:700;">✔ Licencia Activa — ${lic.Nombre} (${lic.Edicion})</div>
        <div style="color:#cbd5e1;margin:6px 0;">Tu licencia ya está habilitada en Rommau Studios.</div>
        <div style="background:#080a0f;padding:8px 12px;border-radius:6px;font-family:monospace;color:#00d2ff;">Código: <strong>${lic.CodigoActivacion}</strong></div>`;
    } else {
      box.style.border = '1px solid #f87171';
      box.innerHTML = `<div style="color:#f87171;font-weight:700;">✖ No se encontró una licencia activa para ${email}</div>
        <div style="color:#94a3b8;margin-top:4px;">Si acabas de comprar, aguarda unos minutos o envía tu comprobante a <strong>soporte@rommaustudios.com</strong>.</div>`;
    }
  } catch (e) {
    box.innerHTML = '<span style="color:#facc15;">Error de red al consultar licencias.</span>';
  }
}

document.addEventListener('DOMContentLoaded', () => {
  const btns = Array.from(document.querySelectorAll('button'));
  const btn = btns.find(b => b.textContent.includes('Consultar Licencia'));
  if (btn) {
    const clone = btn.cloneNode(true);
    btn.parentNode.replaceChild(clone, btn);
    clone.addEventListener('click', (e) => { e.preventDefault(); consultarLicenciaCliente(); });
  }
});
