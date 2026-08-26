(function () {
  var LOGIN_URL = window.location.origin + '/api/v1/Auth/login';

  function waitForSwaggerUI(callback) {
    var check = setInterval(function () {
      var topbar = document.querySelector('.topbar-wrapper');
      if (topbar) {
        clearInterval(check);
        callback(topbar);
      }
    }, 200);
  }

  waitForSwaggerUI(function (topbar) {
    var bar = topbar.querySelector('.topbar') || topbar;

    var loginBox = document.createElement('div');
    loginBox.style.cssText =
      'display:flex;align-items:center;gap:6px;margin-left:auto;padding:0 16px;font-size:12px;';

    loginBox.innerHTML =
      '<input id="pv-user" type="text" placeholder="Username" style="padding:4px 8px;border:1px solid #ccc;border-radius:3px;font-size:12px;width:140px;" />' +
      '<input id="pv-pass" type="password" placeholder="Password" style="padding:4px 8px;border:1px solid #ccc;border-radius:3px;font-size:12px;width:120px;" />' +
      '<button id="pv-login-btn" style="padding:4px 12px;background:#4990e2;color:#fff;border:none;border-radius:3px;font-size:12px;cursor:pointer;white-space:nowrap;">Login</button>' +
      '<span id="pv-msg" style="font-size:11px;white-space:nowrap;"></span>';

    bar.appendChild(loginBox);

    var loginBtn = document.getElementById('pv-login-btn');
    var msgEl = document.getElementById('pv-msg');

    // Show saved token status
    var savedToken = localStorage.getItem('pv_jwt_token');
    if (savedToken) {
      showMsg(msgEl, 'Token saved', '#27ae60');
    }

    loginBtn.addEventListener('click', async function () {
      var username = document.getElementById('pv-user').value.trim();
      var password = document.getElementById('pv-pass').value.trim();
      if (!username || !password) {
        showMsg(msgEl, 'Nhap username & password', '#e74c3c');
        return;
      }
      loginBtn.disabled = true;
      loginBtn.textContent = '...';
      try {
        var res = await fetch(LOGIN_URL, {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({ username: username, password: password }),
        });
        var data = await res.json();
        if (!res.ok) {
          showMsg(msgEl, data.message || 'Failed', '#e74c3c');
          return;
        }

        localStorage.setItem('pv_jwt_token', data.token);
        showMsg(msgEl, 'Login OK!', '#27ae60');
      } catch (e) {
        showMsg(msgEl, 'Error: ' + e.message, '#e74c3c');
      } finally {
        loginBtn.disabled = false;
        loginBtn.textContent = 'Login';
      }
    });

    document.getElementById('pv-pass').addEventListener('keydown', function (e) {
      if (e.key === 'Enter') loginBtn.click();
    });
  });

  function showMsg(el, text, color) {
    el.textContent = text;
    el.style.color = color;
    setTimeout(function () { el.textContent = ''; }, 5000);
  }
})();
