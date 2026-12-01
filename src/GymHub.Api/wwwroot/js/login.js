'use strict';
const formulario = document.getElementById('login-form');

formulario.addEventListener('submit', async (e) => {
  e.preventDefault();
  try {
    await Api.request('POST', '/api/auth/login', {
      username: document.getElementById('username').value,
      password: document.getElementById('password').value,
    });
    window.location.href = '/';
  } catch (err) {
    Api.message(err.message);
  }
});
