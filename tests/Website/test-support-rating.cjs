const fs = require('fs');
const path = require('path');
const root = path.resolve(__dirname, '../..');
const read = file => fs.readFileSync(path.join(root, file), 'utf8');
const api = read('src/AstatRadon.Server/CommunityEndpoints.cs');
const schema = read('src/AstatRadon.Server/Program.cs');
const desktopClient = read('src/AstatRadon.Desktop/CommunityApiClient.cs');
const desktopUi = read('src/AstatRadon.Desktop/MainWindow.cs');
const websiteUi = read('sites/astatradon/src/support/support.js');
const integration = read('scripts/Test-CommunityApi.ps1');
const serverChecks = read('tests/AstatRadon.ServerChecks/ServerChecks.cs');

const start = api.indexOf('app.MapPut("/support/tickets/{id:long}/rating"');
const end = api.indexOf('app.MapPost("/support/tickets/{id:long}/attachments"', start);
if (start < 0 || end < 0) throw new Error('Support satisfaction-rating API route is missing.');
const route = api.slice(start, end);
for (const [pattern, description] of [
  [/if \(db is null\) return Results\.StatusCode\(503\)/, 'fails closed without a database'],
  [/var actor = await Actor\(db, ctx, ct\); if \(actor is null\) return Results\.Unauthorized\(\)/, 'requires an authenticated account'],
  [/request\.Rating is < 1 or > 5/, 'bounds the score to one through five'],
  [/WHERE id=\$1 AND owner=\$2 FOR UPDATE/, 'locks only a ticket owned by the actor'],
  [/status is not \("Resolved" or "Closed"\)/, 'requires a completed ticket'],
  [/SET rating=\$3,updated_at=now\(\) WHERE id=\$1 AND owner=\$2/, 'persists the owner rating'],
  [/await tx\.CommitAsync\(ct\)/, 'commits the transaction']
]) if (!pattern.test(route)) throw new Error(`Rating route does not ${description}.`);

if (!/ALTER TABLE astatradon\.support_tickets ADD COLUMN IF NOT EXISTS rating smallint CHECK\(rating IS NULL OR rating BETWEEN 1 AND 5\)/.test(schema))
  throw new Error('Support rating must use a safe additive migration with a database range constraint.');
if (!/t\.assignee,assignee\.name,t\.rating/.test(api) || !/rating=rd\.IsDBNull\(11\)\?\(int\?\)null:rd\.GetInt16\(11\)/.test(api))
  throw new Error('Ticket listing must return the nullable saved rating.');
if (!desktopClient.includes('RateSupportTicketAsync') || !desktopClient.includes('support/tickets/{id}/rating') || !desktopClient.includes('int? Rating=null'))
  throw new Error('Desktop support client/model is missing rating support.');
if (!desktopUi.includes('DesktopText.Get("Support.RatingTitle")') || !read('src/AstatRadon.Desktop/Localization/Strings.resx').includes('name="Support.RatingTitle"') || !desktopUi.includes('RateSupportTicketAsync(ticket.Id, score)'))
  throw new Error('Desktop ticket owner UI is missing rating controls.');
if (!websiteUi.includes("'/support/tickets/'+ticket.id+'/rating'") || !websiteUi.includes('ticket.owner===currentUser?.userName'))
  throw new Error('Website ticket owner UI is missing the owner-scoped rating action.');
for (const phrase of ['Open support ticket cannot be rated','Other account cannot rate a private support ticket','Support rating range is enforced','Ticket owner can rate a resolved support ticket','Ticket owner can update a support rating'])
  if (!integration.includes(phrase)) throw new Error(`Community API integration does not cover: ${phrase}.`);
if (!serverChecks.includes('/support/tickets/1/rating') || !serverChecks.includes('support ticket rating fails closed'))
  throw new Error('ServerChecks is missing the rating route database-unavailable check.');

console.log('PASS support satisfaction ratings are owner-scoped, bounded, status-limited, additive, returned to clients, and covered by API/ServerChecks regression assertions');
