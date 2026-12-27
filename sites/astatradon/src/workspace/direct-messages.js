let currentDirectDialogId = null;

const baseWorkspaceLoadChannels = loadChannels;
loadChannels = async function () {
    await baseWorkspaceLoadChannels();
    try { await refreshDirectDialogs(); }
    catch (error) {
        $('#direct-section').classList.add('hidden');
        if (!/\b404\b|not found|не найден/i.test(error.message)) toast(`Личные сообщения недоступны: ${error.message}`);
    }
};

const baseWorkspaceClearSession = clearSession;
clearSession = function (message) {
    currentDirectDialogId = null;
    $('#direct-section')?.classList.add('hidden');
    $('#direct-dialogs')?.replaceChildren();
    return baseWorkspaceClearSession(message);
};

const baseWorkspaceLoadMessages = loadMessages;
loadMessages = async function () {
    if (currentDirectDialogId === null) return baseWorkspaceLoadMessages();
    const rows = await api(`/community/dialogs/${currentDirectDialogId}/messages`);
    renderDirectMessages(rows);
};

const baseWorkspaceStartChatStream = startChatStream;
startChatStream = function () {
    if (currentDirectDialogId !== null) return;
    baseWorkspaceStartChatStream();
};

const channelsRoot = $('#channels');
channelsRoot.addEventListener('click', event => {
    if (!event.target.closest('button')) return;
    currentDirectDialogId = null;
    $('#direct-dialogs').querySelectorAll('button').forEach(button => button.classList.remove('active'));
    $('#role-filter').disabled = false;
    $('#search').disabled = false;
    $('#search-button').disabled = false;
});

$('#direct-open').addEventListener('click', async () => {
    const value = $('#direct-recipient').value.trim();
    const recipientAstatId = Number(value);
    if (!/^\d{1,15}$/.test(value) || !Number.isSafeInteger(recipientAstatId) || recipientAstatId <= 0) return toast('Введите корректный ASTAT ID.');
    const button = $('#direct-open');
    button.disabled = true;
    try {
        const dialog = await api('/community/dialogs', { method: 'POST', body: JSON.stringify({ recipientAstatId }) });
        await refreshDirectDialogs(dialog.id);
        await openDirectDialog(dialog.id);
        $('#direct-recipient').value = '';
    } catch (error) { toast(error.message); }
    finally { button.disabled = false; }
});

async function refreshDirectDialogs(selectedId = currentDirectDialogId) {
    const rows = await api('/community/dialogs');
    $('#direct-section').classList.remove('hidden');
    const root = $('#direct-dialogs');
    root.replaceChildren();
    for (const dialog of rows) {
        const button = document.createElement('button');
        button.type = 'button';
        button.classList.toggle('active', dialog.id === selectedId);
        button.dataset.dialogId = String(dialog.id);
        button.textContent = `${dialog.username} · #${String(dialog.astatId).padStart(15, '0')}`;
        if (dialog.lastMessage) button.title = dialog.lastMessage;
        button.setAttribute('aria-current', dialog.id === selectedId ? 'true' : 'false');
        button.onclick = () => openDirectDialog(dialog.id).catch(error => toast(error.message));
        root.append(button);
    }
}

async function openDirectDialog(id) {
    currentDirectDialogId = id;
    chatStreamController?.abort();
    chatStreamGeneration++;
    $('#direct-dialogs').querySelectorAll('button').forEach(button => {
        const selected = Number(button.dataset.dialogId) === id;
        button.classList.toggle('active', selected);
        button.setAttribute('aria-current', selected ? 'true' : 'false');
    });
    $('#role-filter').disabled = true;
    $('#search').disabled = true;
    $('#search-button').disabled = true;
    $('#reply').classList.add('hidden');
    replyTo = null;
    await loadMessages();
    $('#message').placeholder = 'Личное сообщение…';
}

function renderDirectMessages(rows) {
    const root = $('#messages');
    root.replaceChildren();
    for (const message of rows.slice().reverse()) {
        const card = document.createElement('article');
        card.className = 'message direct-message';
        const head = document.createElement('div');
        head.className = 'message-head';
        const author = document.createElement('strong');
        author.textContent = message.author;
        const astatId = document.createElement('code');
        astatId.textContent = `#${String(message.astatId).padStart(15, '0')}`;
        const time = document.createElement('time');
        time.textContent = new Date(message.createdAt).toLocaleString();
        head.append(author, astatId, time);
        const body = document.createElement('p');
        body.textContent = message.body;
        const label = document.createElement('small');
        label.textContent = 'ЛИЧНОЕ СООБЩЕНИЕ';
        card.append(head, body, label);
        root.append(card);
    }
    root.scrollTop = root.scrollHeight;
}

const messageForm = $('#message-form');
const baseMessageSubmit = messageForm.onsubmit;
messageForm.onsubmit = async event => {
    if (currentDirectDialogId === null) return baseMessageSubmit.call(messageForm, event);
    event.preventDefault();
    const input = $('#message');
    const body = input.value.trim();
    if (!body || body.length > 4000) return toast('Сообщение должно содержать от 1 до 4000 символов.');
    const submit = messageForm.querySelector('button[type="submit"],button:not([type])');
    if (submit) submit.disabled = true;
    try {
        await api(`/community/dialogs/${currentDirectDialogId}/messages`, { method: 'POST', body: JSON.stringify({ body }) });
        input.value = '';
        await loadMessages();
        await refreshDirectDialogs(currentDirectDialogId);
    } catch (error) { toast(error.message); }
    finally { if (submit) submit.disabled = false; }
};

const directStyles = document.createElement('link');
directStyles.rel = 'stylesheet';
directStyles.href = 'direct-messages.css?v=20261213-direct-messages-r1';
document.head.append(directStyles);
