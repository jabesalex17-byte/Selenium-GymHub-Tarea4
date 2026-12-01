'use strict';
(async () => {
  try {
    const yo = await Api.request('GET', '/api/auth/me');
    document.getElementById('usuario-actual').textContent = yo.username;
  } catch {
    return;
  }
})();

document.getElementById('cerrar-sesion').addEventListener('click', async () => {
  await fetch('/api/auth/logout', { method: 'POST' });
  window.location.href = '/login.html';
});
