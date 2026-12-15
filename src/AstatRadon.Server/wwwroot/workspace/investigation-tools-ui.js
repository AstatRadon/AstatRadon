(() => {
  'use strict';

  const previousRunTool = window.runTool;
  const store = () => window.astatInvestigationTools;
  const make = (tag, text, className) => { const element = document.createElement(tag); if (text !== undefined) element.textContent = text; if (className) element.className = className; return element; };
  let localDialogSequence = 0;

  function localDialog(title, description) {
    const dialog = make('dialog', undefined, 'panel');
    dialog.style.cssText = 'position:fixed;inset:5% 4%;max-width:980px;width:92%;max-height:88vh;overflow:auto;color:var(--text);background:var(--panel);border:1px solid var(--line)';
    const heading = make('h2', title), hint = make('p', `${description} Данные сохраняются только в локальном хранилище браузера. Локальные данные и JSON-резервные копии не зашифрованы; не сохраняйте секреты и храните резервные копии в защищённом месте.`, 'hint');
    heading.id = `local-tool-title-${++localDialogSequence}`; hint.id = `${heading.id}-description`; heading.tabIndex = -1;
    dialog.setAttribute('aria-labelledby', heading.id); dialog.setAttribute('aria-describedby', hint.id);
    const toolbar = make('div', undefined, 'actions'), exportButton = make('button', 'Экспорт локальной копии', 'secondary');
    const importButton = make('button', 'Объединить копию', 'secondary'), importFile = document.createElement('input');
    importFile.type = 'file'; importFile.accept = '.json,application/json'; importFile.hidden = true;
    toolbar.append(exportButton, importButton, importFile);
    const status = make('p', '', 'hint'); status.setAttribute('role', 'status');
    const body = make('div');
    const close = make('button', 'Закрыть', 'secondary'); close.type = 'button';
    const footer = make('div', undefined, 'actions'); footer.append(close);
    dialog.append(heading, hint, toolbar, status, body, footer); document.body.append(dialog);
    let downloadUrl = null;
    exportButton.onclick = () => {
      try {
        if (downloadUrl) URL.revokeObjectURL(downloadUrl);
        const blob = new Blob([JSON.stringify(store().list(), null, 2)], { type: 'application/json' });
        downloadUrl = URL.createObjectURL(blob);
        const link = make('a', 'Скачать JSON резервную копию', 'secondary'); link.href = downloadUrl; link.download = `astat-local-investigations-${new Date().toISOString().slice(0, 10)}.json`;
        status.replaceChildren(link);
      } catch (error) { status.textContent = error.message; }
    };
    importButton.onclick = () => importFile.click();
    importFile.onchange = async () => {
      const file = importFile.files?.[0]; if (!file) return;
      try {
        if (file.size > 1_000_000) throw new Error('Файл резервной копии ограничен 1 МБ.');
        const merged = store().mergeBackup(await file.text());
        status.textContent = `Объединение завершено: сущностей ${merged.entities.length}, связей ${merged.links.length}, событий ${merged.events.length}. Совпадающие идентификаторы сохранены без перезаписи.`;
        render();
      } catch (error) { status.textContent = error.message || 'Импорт не выполнен.'; }
      finally { importFile.value = ''; }
    };
    const render = () => body.dispatchEvent(new CustomEvent('astat-render'));
    close.onclick = () => { if (downloadUrl) URL.revokeObjectURL(downloadUrl); dialog.close(); dialog.remove(); };
    dialog.addEventListener('close', () => { if (downloadUrl) URL.revokeObjectURL(downloadUrl); dialog.remove(); });
    dialog.showModal(); heading.focus();
    return { dialog, body, status, render };
  }

  function field(labelText, tag = 'input', type = 'text', maxLength = 2000) {
    const label = make('label', labelText), input = document.createElement(tag);
    if (tag === 'input') input.type = type;
    input.maxLength = maxLength;
    if (tag === 'textarea') { input.rows = 3; input.maxLength = maxLength; }
    label.append(input); return { label, input };
  }

  function actionButton(label, action, className = 'secondary') {
    const button = make('button', label, className); button.type = 'button'; button.onclick = action; return button;
  }

  let deletionDialogSequence = 0;
  function confirmLocalDeletion(message) {
    return new Promise(resolve => {
      const dialog = make('dialog', undefined, 'panel'), title = make('h2', 'Подтвердите удаление'), description = make('p', message, 'hint'), actions = make('div', undefined, 'actions');
      dialog.style.cssText = 'position:fixed;inset:50% auto auto 50%;transform:translate(-50%,-50%);width:min(440px,calc(100vw - 32px));color:var(--text);background:var(--panel);border:1px solid var(--line)';
      title.id = `local-delete-title-${++deletionDialogSequence}`; description.id = `${title.id}-description`;
      dialog.setAttribute('aria-labelledby', title.id); dialog.setAttribute('aria-describedby', description.id);
      const cancel = actionButton('Отмена', () => dialog.close('cancelled'));
      const remove = actionButton('Удалить', () => dialog.close('confirmed'));
      cancel.className = 'secondary'; remove.className = 'primary';
      actions.append(cancel, remove); dialog.append(title, description, actions);
      dialog.addEventListener('close', () => { resolve(dialog.returnValue === 'confirmed'); dialog.remove(); }, { once: true });
      dialog.addEventListener('click', event => { if (event.target === dialog) dialog.close('cancelled'); });
      document.body.append(dialog); dialog.showModal(); cancel.focus();
    });
  }

  function renderCaseManager(ui) {
    const form = make('form', undefined, 'form-grid'), title = field('Название дела', 'input', 'text', 180), status = field('Статус', 'select'), summary = field('Описание и цель', 'textarea', 'text', 2000), submit = make('button', 'Создать дело', 'primary'), cancel = actionButton('Отмена', () => { editing = null; form.reset(); submit.textContent = 'Создать дело'; cancel.hidden = true; });
    for (const [value, caption] of [['open', 'Активно'], ['paused', 'Приостановлено'], ['closed', 'Закрыто']]) { const option = make('option', caption); option.value = value; status.input.append(option); }
    let editing = null; cancel.hidden = true;
    const list = make('div', undefined, 'cards'), empty = make('p', 'Дел пока нет. Создайте дело и сохраните его только в этом браузере.', 'hint');
    form.append(title.label, status.label, summary.label, submit, cancel);
    const render = () => {
      const data = store().list(), query = title.input.value.trim().toLocaleLowerCase(); list.replaceChildren();
      const rows = [...data.cases].filter(item => `${item.title} ${item.summary}`.toLocaleLowerCase().includes(query)).sort((a,b) => b.updatedAt.localeCompare(a.updatedAt));
      empty.textContent = data.cases.length === 0 ? 'Дел пока нет. Создайте дело и сохраните его только в этом браузере.' : rows.length === 0 ? 'По этому запросу дела не найдены.' : '';
      empty.hidden = rows.length > 0; list.hidden = rows.length === 0;
      for (const item of rows) {
        const card = make('article', undefined, 'panel'), heading = make('strong', item.title), badge = make('span', ({open:'Активно',paused:'Приостановлено',closed:'Закрыто'})[item.status] || 'Активно', 'badge'), detail = make('p', item.summary || 'Описание не добавлено.', 'hint'), updated = make('small', `Обновлено: ${new Date(item.updatedAt).toLocaleString()}`, 'hint'), actions = make('div', undefined, 'actions');
        actions.append(actionButton('Изменить', () => { editing = item.id; title.input.value = item.title; status.input.value = item.status; summary.input.value = item.summary; submit.textContent = 'Сохранить дело'; cancel.hidden = false; title.input.focus(); }), actionButton('Удалить', async () => { if (!await confirmLocalDeletion('Удалить это локальное дело?')) return; store().removeCase(item.id); ui.status.textContent = 'Дело удалено из локального хранилища этого браузера.'; render(); }));
        card.append(heading, badge, detail, updated, actions); list.append(card);
      }
    };
    title.input.placeholder = 'Поиск по названию и описанию'; title.input.oninput = render;
    form.onsubmit = event => { event.preventDefault(); try { store().upsertCase({ id: editing || undefined, title: title.input.value, status: status.input.value, summary: summary.input.value }); editing = null; form.reset(); submit.textContent = 'Создать дело'; cancel.hidden = true; ui.status.textContent = 'Дело сохранено только в локальном хранилище этого браузера.'; render(); } catch (error) { ui.status.textContent = error.message; } };
    ui.body.append(form, empty, list); ui.body.addEventListener('astat-render', render); render();
  }

  function renderResearchNotes(ui) {
    const form = make('form', undefined, 'form-grid'), title = field('Заголовок', 'input', 'text', 180), caseField = field('Связанное дело (необязательно)', 'select'), body = field('Текст заметки', 'textarea', 'text', 4000), submit = make('button', 'Сохранить заметку', 'primary'), cancel = actionButton('Отмена', () => { editing = null; form.reset(); submit.textContent = 'Сохранить заметку'; cancel.hidden = true; });
    let editing = null; cancel.hidden = true;
    const list = make('div', undefined, 'cards'), empty = make('p', 'Исследовательских заметок пока нет.', 'hint');
    form.append(title.label, caseField.label, body.label, submit, cancel);
    const render = () => {
      const data = store().list(), selected = caseField.input.value, current = editing && data.notes.find(item => item.id === editing);
      caseField.input.replaceChildren(); const noCase = make('option', 'Без привязки к делу'); noCase.value = ''; caseField.input.append(noCase);
      for (const item of data.cases) { const option = make('option', item.title); option.value = item.id; caseField.input.append(option); }
      caseField.input.value = current?.caseId ?? selected;
      list.replaceChildren(); const rows = [...data.notes].sort((a,b) => b.updatedAt.localeCompare(a.updatedAt)); empty.hidden = rows.length > 0; list.hidden = rows.length === 0;
      for (const item of rows) {
        const card = make('article', undefined, 'panel'), related = data.cases.find(row => row.id === item.caseId), heading = make('strong', item.title), context = make('small', related ? `Дело: ${related.title}` : 'Без привязки к делу', 'hint'), textBlock = make('p', item.body, 'hint'), actions = make('div', undefined, 'actions');
        actions.append(actionButton('Изменить', () => { editing = item.id; title.input.value = item.title; caseField.input.value = item.caseId; body.input.value = item.body; submit.textContent = 'Обновить заметку'; cancel.hidden = false; title.input.focus(); }), actionButton('Удалить', async () => { if (!await confirmLocalDeletion('Удалить эту локальную заметку?')) return; store().removeNote(item.id); ui.status.textContent = 'Заметка удалена из локального хранилища этого браузера.'; render(); }));
        card.append(heading, context, textBlock, actions); list.append(card);
      }
    };
    form.onsubmit = event => { event.preventDefault(); try { store().upsertNote({ id: editing || undefined, title: title.input.value, body: body.input.value, caseId: caseField.input.value }); editing = null; form.reset(); submit.textContent = 'Сохранить заметку'; cancel.hidden = true; ui.status.textContent = 'Заметка сохранена только в локальном хранилище этого браузера.'; render(); } catch (error) { ui.status.textContent = error.message; } };
    ui.body.append(form, empty, list); ui.body.addEventListener('astat-render', render); render();
  }

  function renderEntityManager(ui) {
    const form = make('form', undefined, 'form-grid'), search = field('Поиск сущностей'), type = field('Тип сущности', 'select'), label = field('Значение сущности', 'input', 'text', 240), notes = field('Заметка (необязательно)', 'textarea', 'text', 1000);
    for (const [value, caption] of [['domain','Домен'],['ip','IP-адрес'],['url','URL'],['email','Email'],['person','Персона'],['organization','Организация'],['file','Файл / хэш'],['other','Другое']]) { const option = make('option', caption); option.value = value; type.input.append(option); }
    const submit = make('button', 'Добавить сущность', 'primary'), cancel = actionButton('Отмена', () => { editing = null; form.reset(); submit.textContent = 'Добавить сущность'; cancel.hidden = true; });
    cancel.hidden = true; form.append(type.label, label.label, notes.label, submit, cancel);
    const list = make('div', undefined, 'cards'), empty = make('p', 'Сущностей пока нет. Добавьте объекты исследования, чтобы связывать их и привязывать события.', 'hint');
    let editing = null;
    const render = () => {
      const data = store().list(), query = search.input.value.trim().toLocaleLowerCase(); list.replaceChildren();
      const rows = data.entities.filter(item => `${item.label} ${item.type} ${item.notes}`.toLocaleLowerCase().includes(query));
      empty.textContent = data.entities.length === 0 ? 'Сущностей пока нет. Добавьте объекты исследования, чтобы связывать их и привязывать события.' : rows.length === 0 ? 'По этому запросу сущности не найдены.' : '';
      empty.hidden = rows.length > 0; list.hidden = rows.length === 0;
      for (const item of rows) {
        const card = make('article', undefined, 'panel'), title = make('strong', `${item.label} · ${item.type}`), detail = make('p', item.notes || 'Без заметки', 'hint'), actions = make('div', undefined, 'actions');
        actions.append(actionButton('Изменить', () => { editing = item.id; type.input.value = item.type; label.input.value = item.label; notes.input.value = item.notes; submit.textContent = 'Сохранить сущность'; cancel.hidden = false; label.input.focus(); }), actionButton('Удалить', async () => { if (!await confirmLocalDeletion('Удалить сущность и все связанные с ней связи?')) return; store().removeEntity(item.id); if (editing === item.id) cancel.onclick(); render(); }));
        card.append(title, detail, actions); list.append(card);
      }
    };
    form.onsubmit = event => { event.preventDefault(); try { store().upsertEntity({ id: editing || undefined, type: type.input.value, label: label.input.value, notes: notes.input.value }); editing = null; form.reset(); submit.textContent = 'Добавить сущность'; cancel.hidden = true; ui.status.textContent = 'Сущность сохранена только в локальном хранилище этого браузера.'; render(); } catch (error) { ui.status.textContent = error.message; } };
    search.input.placeholder = 'Поиск по типу, значению и заметке'; search.input.oninput = render;
    ui.body.append(search.label, form, empty, list);
    ui.body.addEventListener('astat-render', render); render();
  }

  function renderTimeline(ui) {
    const form = make('form', undefined, 'form-grid'), when = field('Дата и время', 'input', 'datetime-local'), title = field('Событие', 'input', 'text', 240), source = field('Источник / основание', 'input', 'text', 240), notes = field('Заметка (необязательно)', 'textarea', 'text', 1000), submit = make('button', 'Добавить событие', 'primary'), cancel = actionButton('Отмена', () => { editing = null; form.reset(); submit.textContent = 'Добавить событие'; cancel.hidden = true; });
    cancel.hidden = true; form.append(when.label, title.label, source.label, notes.label, submit, cancel);
    const list = make('div', undefined, 'cards'), empty = make('p', 'Событий пока нет. Запишите время, описание и источник каждого события.', 'hint'); let editing = null;
    const render = () => {
      const data = store().list(), rows = [...data.events].sort((a,b) => a.occurredAt.localeCompare(b.occurredAt)); list.replaceChildren(); empty.hidden = rows.length > 0; list.hidden = rows.length === 0;
      for (const item of rows) {
        const card = make('article', undefined, 'panel'), time = make('time', new Date(item.occurredAt).toLocaleString()), eventTitle = make('h3', item.title), details = make('p', [item.source, item.notes].filter(Boolean).join(' · ') || 'Источник не указан', 'hint'), actions = make('div', undefined, 'actions');
        actions.append(actionButton('Изменить', () => { editing = item.id; const date = new Date(item.occurredAt); when.input.value = new Date(date.getTime() - date.getTimezoneOffset() * 60000).toISOString().slice(0,16); title.input.value = item.title; source.input.value = item.source; notes.input.value = item.notes; submit.textContent = 'Сохранить событие'; cancel.hidden = false; title.input.focus(); }), actionButton('Удалить', async () => { if (!await confirmLocalDeletion('Удалить это событие?')) return; store().removeEvent(item.id); render(); }));
        card.append(time, eventTitle, details, actions); list.append(card);
      }
    };
    form.onsubmit = event => { event.preventDefault(); try { store().upsertEvent({ id: editing || undefined, occurredAt: when.input.value, title: title.input.value, source: source.input.value, notes: notes.input.value }); editing = null; form.reset(); submit.textContent = 'Добавить событие'; cancel.hidden = true; ui.status.textContent = 'Событие сохранено локально.'; render(); } catch (error) { ui.status.textContent = error.message; } };
    ui.body.append(form, empty, list); ui.body.addEventListener('astat-render', render); render();
  }

  function renderGraph(ui) {
    const form = make('form', undefined, 'form-grid'), from = field('Сущность A', 'select'), to = field('Сущность B', 'select'), relation = field('Тип связи', 'input', 'text', 120), notes = field('Основание / заметка', 'input', 'text', 500), submit = make('button', 'Добавить связь', 'primary');
    const zoomLabel = make('label', 'Масштаб графа'), zoom = document.createElement('input'); zoom.type = 'range'; zoom.min = '50'; zoom.max = '160'; zoom.value = '100'; zoomLabel.append(zoom);
    const svg = document.createElementNS('http://www.w3.org/2000/svg', 'svg'); svg.setAttribute('viewBox','0 0 820 430'); svg.setAttribute('role','img'); svg.setAttribute('aria-label','Граф сущностей и явно записанных связей'); svg.style.cssText='width:100%;min-height:320px;background:#090b10;border:1px solid var(--line);border-radius:8px';
    const list = make('div', undefined, 'cards'), empty = make('p', 'Для графа добавьте не менее двух сущностей.', 'hint');
    const refreshSelects = data => { for (const select of [from.input,to.input]) { const previous=select.value;select.replaceChildren();for(const entity of data.entities){const option=make('option',`${entity.label} · ${entity.type}`);option.value=entity.id;select.append(option)}if(data.entities.some(x=>x.id===previous))select.value=previous; } };
    const render = () => {
      const data=store().list(), entities=data.entities.slice(0,40), entityMap=new Map(data.entities.map(item=>[item.id,item]));refreshSelects(data);list.replaceChildren();svg.replaceChildren();
      empty.textContent=entities.length<2?'Для графа добавьте не менее двух сущностей.':data.entities.length>40?'Граф показывает первые 40 сущностей; остальной каталог остаётся доступен в Entity Manager.':'';
      empty.hidden=entities.length>=2&&data.entities.length<=40;svg.hidden=entities.length<2;
      const scale=Number(zoom.value)/100, group=document.createElementNS(svg.namespaceURI,'g');group.setAttribute('transform',`translate(410 215) scale(${scale}) translate(-410 -215)`);svg.append(group);
      const points=new Map(entities.map((entity,index)=>{const angle=(Math.PI*2*index/entities.length)-Math.PI/2;return[entity.id,{x:410+Math.cos(angle)*155,y:215+Math.sin(angle)*155}]}));
      for(const link of data.links){const a=points.get(link.fromId),b=points.get(link.toId);if(!a||!b)continue;const line=document.createElementNS(svg.namespaceURI,'line');line.setAttribute('x1',a.x);line.setAttribute('y1',a.y);line.setAttribute('x2',b.x);line.setAttribute('y2',b.y);line.setAttribute('stroke','#ff7849');line.setAttribute('stroke-width','2');group.append(line);const text=document.createElementNS(svg.namespaceURI,'text');text.setAttribute('x',(a.x+b.x)/2);text.setAttribute('y',(a.y+b.y)/2-5);text.setAttribute('fill','#cbd5e1');text.setAttribute('font-size','12');text.setAttribute('text-anchor','middle');text.textContent=link.label;group.append(text)}
      for(const entity of entities){const point=points.get(entity.id),circle=document.createElementNS(svg.namespaceURI,'circle');circle.setAttribute('cx',point.x);circle.setAttribute('cy',point.y);circle.setAttribute('r','9');circle.setAttribute('fill','#ff5722');group.append(circle);const labelText=document.createElementNS(svg.namespaceURI,'text');labelText.setAttribute('x',point.x);labelText.setAttribute('y',point.y+25);labelText.setAttribute('fill','#f1f3f5');labelText.setAttribute('font-size','12');labelText.setAttribute('text-anchor','middle');labelText.textContent=entity.label.slice(0,36);group.append(labelText)}
      for(const link of data.links){const a=entityMap.get(link.fromId),b=entityMap.get(link.toId);if(!a||!b)continue;const card=make('article',undefined,'panel'),heading=make('strong',`${a.label} — ${link.label} — ${b.label}`),detail=make('p',link.notes||'Связь зафиксирована вручную; причинность не предполагается.', 'hint');card.append(heading,detail,actionButton('Удалить связь',async()=>{if(!await confirmLocalDeletion('Удалить эту связь?'))return;store().removeLink(link.id);render()}));list.append(card)}
      list.hidden=data.links.length===0;
    };
    form.onsubmit=event=>{event.preventDefault();try{store().addLink({fromId:from.input.value,toId:to.input.value,label:relation.input.value,notes:notes.input.value});relation.input.value='';notes.input.value='';ui.status.textContent='Связь добавлена вручную и хранится локально.';render()}catch(error){ui.status.textContent=error.message}};
    zoom.oninput=render;form.append(from.label,to.label,relation.label,notes.label,submit);ui.body.append(form,zoomLabel,empty,svg,list);ui.body.addEventListener('astat-render',render);render();
  }

  window.runTool = function(category, name) {
    const localTools = {
      'Case Manager': ['Менеджер дел', 'Дела и их состояние хранятся только в локальном хранилище этого браузера.'],
      'Research Notes': ['Исследовательские заметки', 'Заметки можно связать с локальным делом; содержимое не отправляется на сервер.'],
      'Entity Manager': ['Менеджер сущностей', 'Сущности, заметки и связи остаются в локальном хранилище этого браузера.'],
      'Timeline Builder': ['Временная шкала событий', 'События сортируются по времени; источник и основание записываются вручную.'],
      'Link Graph': ['Граф связей', 'Граф отражает только связи, явно добавленные исследователем; он не выводит причинность.'],
    };
    if (!localTools[name]) return previousRunTool(category, name);
    try {
      const [title, description] = localTools[name], ui = localDialog(title, description);
      if (name === 'Case Manager') renderCaseManager(ui);
      else if (name === 'Research Notes') renderResearchNotes(ui);
      else if (name === 'Entity Manager') renderEntityManager(ui);
      else if (name === 'Timeline Builder') renderTimeline(ui);
      else renderGraph(ui);
    } catch (error) {
      if (typeof window.toast === 'function') window.toast(error.message);
      else {
        const notice = document.createElement('p');
        notice.className = 'workspaceOperationError';
        notice.setAttribute('role', 'alert');
        notice.textContent = error.message;
        document.body.append(notice);
        window.setTimeout(() => notice.remove(), 5000);
      }
    }
  };
})();
