const element = (id) => document.getElementById(id);
const status = element('request-status');
let token = '';

function setBusy(busy) {
  element('api-tester').setAttribute('aria-busy', String(busy));
  document.querySelectorAll('button').forEach((button) => { button.disabled = busy; });
}

function setAuth(username = '') {
  element('auth-status').dataset.authenticated = String(Boolean(token));
  element('auth-status').textContent = token ? `Выполнен вход: ${username}` : 'Вход не выполнен';
}

async function request(action, path, method = 'GET', body) {
  status.dataset.action = action;
  status.dataset.code = '';
  status.dataset.state = 'pending';
  status.textContent = `${method} ${path} — выполняется…`;
  element('response-body').textContent = '';
  const headers = {};
  if (token) headers.Authorization = `Bearer ${token}`;
  if (body !== undefined) headers['Content-Type'] = 'application/json';
  const response = await fetch(path, { method, headers, body: body === undefined ? undefined : JSON.stringify(body) });
  const text = await response.text();
  let data = text;
  try { data = JSON.parse(text); } catch { /* Empty or non-JSON response. */ }
  status.dataset.code = String(response.status);
  status.dataset.state = response.ok ? 'success' : 'error';
  status.textContent = `${method} ${path} — HTTP ${response.status}`;
  element('response-body').textContent = text ? JSON.stringify(data, null, 2) : '(пустое тело ответа)';
  return { response, data };
}

async function run(action) {
  if (element('api-tester').getAttribute('aria-busy') === 'true') return;
  setBusy(true);
  try {
    await action();
  } catch (error) {
    status.dataset.code = '';
    status.dataset.state = 'error';
    status.textContent = 'Не удалось выполнить запрос';
    element('response-body').textContent = error.message;
  } finally {
    setBusy(false);
  }
}

function renderCatalog(animes) {
  const rows = animes.map((anime) => {
    const row = document.createElement('tr');
    row.id = `anime-row-${anime.id}`;
    for (const value of [anime.id, anime.title, anime.genre, anime.year, anime.rating]) {
      const cell = document.createElement('td');
      cell.textContent = value;
      row.append(cell);
    }
    const cell = document.createElement('td');
    const button = document.createElement('button');
    button.type = 'button';
    button.id = `delete-anime-${anime.id}`;
    button.className = 'danger';
    button.textContent = 'Удалить';
    button.setAttribute('aria-label', `Удалить ${anime.title}`);
    button.addEventListener('click', () => run(async () => {
      const { response } = await request('delete', `/anime/${anime.id}`, 'DELETE');
      if (response.ok) await reloadCatalog();
    }));
    cell.append(button);
    row.append(cell);
    return row;
  });
  element('anime-list').replaceChildren(...rows);
  element('catalog-status').textContent = animes.length ? `Записей: ${animes.length}` : 'Каталог пуст';
}

// Keep the mutation's HTTP result visible while updating the table.
async function reloadCatalog() {
  try {
    const response = await fetch('/anime');
    if (!response.ok) throw new Error(`HTTP ${response.status}`);
    renderCatalog(await response.json());
  } catch (error) {
    element('catalog-status').textContent = `Не удалось обновить каталог: ${error.message}`;
  }
}

element('login-form').addEventListener('submit', (event) => {
  event.preventDefault();
  const username = element('username').value.trim();
  if (!username) {
    element('username').setCustomValidity('Введите имя пользователя');
    element('username').reportValidity();
    return;
  }
  run(async () => {
    const { response, data } = await request('login', `/token?username=${encodeURIComponent(username)}`, 'POST');
    if (response.ok) {
      token = data.token;
      setAuth(username);
    }
  });
});
element('username').addEventListener('input', () => element('username').setCustomValidity(''));
element('logout-button').addEventListener('click', () => { token = ''; setAuth(); });
element('hello-button').addEventListener('click', () => run(() => request('hello', '/hello')));
element('refresh-button').addEventListener('click', () => run(async () => {
  const { response, data } = await request('list', '/anime');
  if (response.ok) renderCatalog(data);
}));
element('anime-form').addEventListener('submit', (event) => {
  event.preventDefault();
  const anime = {
    title: element('title').value.trim(),
    genre: element('genre').value.trim(),
    year: Number(element('year').value),
    rating: Number(element('rating').value),
  };
  run(async () => {
    const { response } = await request('create', '/anime', 'POST', anime);
    if (response.ok) {
      element('anime-form').reset();
      await reloadCatalog();
    }
  });
});
