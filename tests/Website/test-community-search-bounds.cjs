const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const workspaceHtml = fs.readFileSync(path.join(root, 'sites/astatradon/src/workspace/index.html'), 'utf8');
const workspace = fs.readFileSync(path.join(root, 'sites/astatradon/src/workspace/workspace.js'), 'utf8');
const apiWorkspaceHtml = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/wwwroot/workspace/index.html'), 'utf8');
const apiWorkspace = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/wwwroot/workspace/workspace.js'), 'utf8');
const forumHtml = fs.readFileSync(path.join(root, 'sites/astatradon/src/forum/index.html'), 'utf8');
const forum = fs.readFileSync(path.join(root, 'sites/astatradon/src/forum/forum.js'), 'utf8');
const community = fs.readFileSync(path.join(root, 'src/AstatRadon.Server/CommunityEndpoints.cs'), 'utf8');

assert.match(workspaceHtml, /<input id="search" maxlength="100" placeholder="Поиск сообщений \(2–100 символов\)">/);
assert.match(workspaceHtml, /workspace\.js\?v=20261214-role-localization-r1/);
assert.match(workspace, /q\.length<2\|\|q\.length>100/);
assert.equal(apiWorkspaceHtml, workspaceHtml, 'API-served Workspace HTML must match the canonical Website source');
assert.equal(apiWorkspace, workspace, 'API-served Workspace script must match the canonical Website source');

assert.match(forumHtml, /<input id="search" maxlength="100" placeholder="Поиск по темам \(до 100 символов\)">/);
assert.match(forumHtml, /forum\.js\?v=20261215-forum-interactions-r1/);
assert.match(forumHtml, /<select id="bookmarks" aria-label="Фильтр закладок">/);
assert.match(forum, /params\.set\('bookmarked',\$\('#bookmarks'\)\.value\)/);
assert.match(community, /forum_topic_views/);
assert.match(community, /forum_bookmarks/);
assert.match(community, /forum_topic_reactions/);
assert.match(forum, /search\.length>100/);
assert.match(community, /query\?\.Length>100/);
assert.match(community, /q\.Trim\(\)\.Length is <2 or >100/);

console.log('PASS Workspace and Forum search bounds match the authorized API limits and mirrored Workspace files');
