const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const read = relativePath => fs.readFileSync(path.join(root, relativePath), 'utf8');
const server = read('src/AstatRadon.Server/CommunityEndpoints.cs');
const desktopClient = read('src/AstatRadon.Desktop/CommunityApiClient.cs');
const desktopUi = read('src/AstatRadon.Desktop/MainWindow.cs');
const websiteUi = read('sites/astatradon/src/support/support.js');
const integration = read('scripts/Test-CommunityApi.ps1');

const routeStart = server.indexOf('app.MapPost("/support/tickets/{id:long}/reopen"');
const routeEnd = server.indexOf('app.MapPost("/support/tickets/{id:long}/attachments"', routeStart);
if (routeStart < 0 || routeEnd < 0) throw new Error('Support ticket reopen endpoint is missing.');
const route = server.slice(routeStart, routeEnd);
for (const [pattern, description] of [
  [/Actor\(db, ctx, ct\)/, 'requires an authenticated account'],
  [/WHERE id=\$1 AND owner=\$2 FOR UPDATE/, 'locks only a ticket owned by the caller'],
  [/status is not \("Resolved" or "Closed"\)/, 'accepts only resolved or closed tickets'],
  [/SET status='Open',updated_at=now\(\)/, 'reopens the ticket as Open'],
  [/NotifySupportStaffAsync/, 'notifies support staff'],
  [/Results\.NotFound\(\)/, 'conceals tickets owned by other accounts']
]) {
  if (!pattern.test(route)) throw new Error(`Reopen endpoint does not ${description}.`);
}

if (!desktopClient.includes('support/tickets/{id}/reopen')) throw new Error('Desktop API client is missing the reopen route.');
if (!desktopUi.includes('ticket.Owner, vm.UserName, StringComparison.OrdinalIgnoreCase') ||
    !desktopUi.includes('if (vm.CanManageSupport)')) throw new Error('Desktop support UI does not use owner and support permissions.');
if (desktopUi.includes('if(vm.CanModerateCommunity)card.Children.Add(new TextBlock{Text=ticket.Assignee')) {
  throw new Error('Support staff visibility incorrectly depends on community moderation.');
}

if (!websiteUi.includes("ticket.owner===currentUser?.userName") ||
    !websiteUi.includes("'/support/tickets/'+ticket.id+'/reopen'")) throw new Error('Website does not restrict reopening to the ticket owner.');
for (const expectation of [
  "role='SupportAgent'",
  'Other account cannot reopen a private support ticket',
  'Ticket owner can reopen a resolved support ticket',
  "status -eq 'Open'"
]) {
  if (!integration.includes(expectation)) throw new Error(`Community API integration suite is missing: ${expectation}`);
}

console.log('PASS support ticket reopening is owner-scoped, status-limited, notified, and available to authorized staff and owners');
