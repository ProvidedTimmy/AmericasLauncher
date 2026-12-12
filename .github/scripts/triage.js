'use strict';

// Triage for issues and discussions. Called from .github/workflows/triage.yml (a new post) and
// .github/workflows/triage-release.yml (a finished release).
//
// A new post gets its runner and area labels and, at most, one comment: that a newer release is out, the answer
// from docs/known-issues.md when the post matches one, and a request for the log when a bug has none.
// After a release, every open post labelled "Waiting for next update!" is told that the release is out.
// Nothing is ever closed.

const fs = require('fs');
const path = require('path');

const KNOWN_ISSUES = 'docs/known-issues.md';
const WAITING = 'Waiting for next update!';
const RETRY = 'Try with new update';
const MAX_KNOWN = 2;        // answers quoted in one comment
const MAX_PER_RELEASE = 50; // posts told about one release

// Form value (or a word in the title) -> label.
const RUNNERS = [
  ['runner: vodka', /vodka|voka/],
  ['runner: darner', /darner/],
  ['runner: victory', /sandbar|bogdy|victory/],
  ['runner: larpcity', /larpcity|larp city|community cnf/],
  ['runner: larp-amd', /larp-amd|larp amd/],
  ['runner: gimzzy', /gimzzy/],
  ['runner: cnf', /original cnf|\bcnf\b/],
];
// Saves and mods first: "cannot install mods" is about mods.
const AREAS = [
  ['area: saves', /\bsaves?\b|savegame/],
  ['area: mods', /\bmods?\b|trainer|menyoo/],
  ['area: install', /install or build|\binstall|\bbuild|exit code|download/],
  ['area: launch', /starting the game|crash|black screen|won't start|not start/],
  ['area: settings', /settings|resolution|ultrawide/],
  ['area: folders', /folders or storage|\bfolder|storage/],
  ['area: update', /launcher update|auto update/],
  ['area: translation', /translation|language/],
];

// The value under a form heading such as "### Runner", or '' when the post has no such heading.
function field(body, name) {
  const m = (body ?? '').match(new RegExp('###\\s*' + name + '\\s*\\n+([^\\n]+)', 'i'));
  return m ? m[1].trim() : '';
}

// The whole section under a form heading, up to the next heading.
function section(body, name) {
  const m = (body ?? '').match(new RegExp('###\\s*' + name + '\\s*\\n([\\s\\S]*?)(?=\\n###\\s|$)', 'i'));
  return m ? m[1] : null;
}

// What the author wrote, without links, pictures and the form's checkboxes.
function plainText(body) {
  return (body ?? '')
    .split(/\r?\n/)
    .filter(line => !/^\s*- \[[ x]\]/i.test(line))
    .join('\n')
    .replace(/<img[^>]*>/gi, ' ')
    .replace(/https?:\/\/\S+/gi, ' ');
}

function pickLabels(title, body) {
  const lowTitle = (title ?? '').toLowerCase();
  const pick = (table, name, useBody) => {
    const value = field(body, name).toLowerCase();
    if (value && !/^none|^something else|^_no response_/.test(value)) {
      return table.find(([, re]) => re.test(value))?.[0] ?? null;
    }
    const inTitle = table.find(([, re]) => re.test(lowTitle));
    if (inTitle || value || !useBody) return inTitle?.[0] ?? null;
    // No form and nothing in the title: the text, but only when it names exactly one.
    const text = plainText(body).toLowerCase();
    const inText = table.filter(([, re]) => re.test(text));
    return inText.length === 1 ? inText[0][0] : null;
  };
  // The area is not read from the text: words such as "install" and "folder" are in most posts.
  return [pick(RUNNERS, 'Runner', true), pick(AREAS, 'Part of the launcher', false)].filter(Boolean);
}

// "v3.0.4", "v.3.0.4" or "3.0.4" -> [3, 0, 4]; null when there is no such number.
function parseVersion(text) {
  const m = /(\d+)\.(\d+)\.(\d+)/.exec(text ?? '');
  return m ? [Number(m[1]), Number(m[2]), Number(m[3])] : null;
}

function compareVersions(a, b) {
  for (let i = 0; i < 3; i++) if (a[i] !== b[i]) return a[i] < b[i] ? -1 : 1;
  return 0;
}

// The entries of docs/known-issues.md that can be matched: a line in bold (the question), the lines after it
// (the answer), and a comment that says when the entry fits:
//
//   <!-- triage
//   match: exit code 255
//   where: title
//   runner: vodka
//   fixed-in: 3.0.2
//   -->
//
// "match" is a regular expression, tried on the title and the text without regard to case; with "where: title" it
// is tried on the title only, which is right for a subject ("ultrawide") and wrong for an error message, because
// a pasted log names many subjects. "runner" limits the entry to posts about that runner. "fixed-in" hides it
// from an author who already has that release.
function parseKnownIssues(markdown) {
  const entries = [];
  let entry = null;
  let inMeta = false;
  let answerDone = false;
  for (const raw of markdown.split(/\r?\n/)) {
    const line = raw.trim();
    if (inMeta) {
      if (line.includes('-->')) { inMeta = false; continue; }
      const kv = /^([a-z-]+):\s*(.+)$/.exec(line);
      if (kv && entry) entry.meta[kv[1]] = kv[2].trim();
      continue;
    }
    if (/^<!--\s*triage\b/.test(line)) { inMeta = !line.includes('-->'); continue; }
    if (line.startsWith('#')) { entry = null; continue; }
    const question = /^\*\*(.+)\*\*$/.exec(line);
    if (question) {
      entry = { question: question[1], answer: [], meta: {} };
      entries.push(entry);
      answerDone = false;
      continue;
    }
    if (!entry) continue;
    if (line === '') { answerDone = entry.answer.length > 0; continue; }
    if (!answerDone) entry.answer.push(line);
  }
  return entries.filter(e => e.meta.match && e.answer.length > 0);
}

function matchKnownIssues(entries, title, text, runner, version, warn = () => {}) {
  const hits = [];
  for (const entry of entries) {
    if (entry.meta.runner && 'runner: ' + entry.meta.runner.toLowerCase() !== runner) continue;
    const fixedIn = parseVersion(entry.meta['fixed-in']);
    if (fixedIn && version && compareVersions(version, fixedIn) >= 0) continue;
    let re;
    try {
      re = new RegExp(entry.meta.match, 'i');
    } catch (e) {
      warn(`${KNOWN_ISSUES}: bad match for "${entry.question}": ${e.message}`);
      continue;
    }
    if (re.test(entry.meta.where === 'title' ? title : title + '\n' + text)) hits.push(entry);
  }
  return hits.slice(0, MAX_KNOWN);
}

// A bug form about installing or starting, with an empty Log box and no picture or file attached.
function lacksLog(body, labels) {
  const log = section(body, 'Log');
  if (log === null || section(body, 'What happened') === null) return false;
  if (!labels.includes('area: install') && !labels.includes('area: launch')) return false;
  if (log.replace(/```\w*/g, '').replace(/_No response_/i, '').trim() !== '') return false;
  return !/<img|user-attachments|\.(png|jpe?g|txt|log|zip)\b/i.test(body);
}

// The one comment for a new post, or null when there is nothing to say.
function buildReply({ version, latest, known, askLog, repoUrl }) {
  const parts = [];
  if (version && latest && compareVersions(version, latest.version) < 0) {
    parts.push(`**A newer release is out.** You are on v${version.join('.')}; the newest is [${latest.tag}](${latest.url}). ` +
      'Please update the launcher and say here whether the problem is still there.');
  }
  if (known.length > 0) {
    const quoted = known.map(e => `> **${e.question}**\n> ${e.answer.join('\n> ')}`).join('\n\n');
    parts.push(`**This may already be answered** on the [known issues](${repoUrl}/blob/main/${KNOWN_ISSUES}) page:\n\n${quoted}`);
  }
  if (askLog) {
    parts.push('**There is no log yet.** Please paste the text from the launcher\'s log box. For a crash of the game, ' +
      'also the end of `%LOCALAPPDATA%\\AmericasLauncher\\logs\\game.log`; for a crash of the launcher, ' +
      '`%LOCALAPPDATA%\\AmericasLauncher\\crash.log`.');
  }
  if (parts.length === 0) return null;
  parts.push('_This is an automatic reply. If it does not fit, ignore it: a person still reads every post, and nothing is closed automatically._');
  return parts.join('\n\n');
}

// The label, or null when the repository does not have it.
async function findLabel(github, owner, repo, name) {
  try {
    return (await github.rest.issues.getLabel({ owner, repo, name })).data;
  } catch (e) {
    if (e.status !== 404) throw e;
    return null;
  }
}

// One call for both kinds: an issue and a discussion are both "labelable".
async function addLabels(github, id, labelIds) {
  await github.graphql(
    'mutation($id: ID!, $labels: [ID!]!) { addLabelsToLabelable(input: { labelableId: $id, labelIds: $labels }) { clientMutationId } }',
    { id, labels: labelIds });
}

async function comment(github, isIssue, id, body) {
  await github.graphql(isIssue
    ? 'mutation($id: ID!, $body: String!) { addComment(input: { subjectId: $id, body: $body }) { clientMutationId } }'
    : 'mutation($id: ID!, $body: String!) { addDiscussionComment(input: { discussionId: $id, body: $body }) { clientMutationId } }',
    { id, body });
}

// A new issue or discussion.
async function onPost({ github, context, core }) {
  const isIssue = Boolean(context.payload.issue);
  const item = context.payload.issue ?? context.payload.discussion;
  const { owner, repo } = context.repo;
  const repoUrl = `https://github.com/${owner}/${repo}`;
  const body = item.body ?? '';

  const labels = pickLabels(item.title, body);
  const ids = [];
  for (const name of labels) {
    const label = await findLabel(github, owner, repo, name)
      ?? (await github.rest.issues.createLabel({ owner, repo, name, color: name.startsWith('runner') ? '1d76db' : 'c5def5' })).data;
    ids.push(label.node_id);
  }
  if (ids.length > 0) {
    await addLabels(github, item.node_id, ids);
    core.info('Added: ' + labels.join(', '));
  }

  // The maintainers and the bots do not need the reply.
  if (['OWNER', 'MEMBER', 'COLLABORATOR'].includes(item.author_association) || item.user?.type === 'Bot') return;

  let latest = null;
  try {
    const release = (await github.rest.repos.getLatestRelease({ owner, repo })).data;
    const version = parseVersion(release.tag_name);
    if (version) latest = { version, tag: release.tag_name, url: release.html_url };
  } catch (e) {
    if (e.status !== 404) throw e;
  }

  let entries = [];
  try {
    entries = parseKnownIssues(fs.readFileSync(path.join(process.env.GITHUB_WORKSPACE ?? '.', KNOWN_ISSUES), 'utf8'));
  } catch (e) {
    core.warning(`Could not read ${KNOWN_ISSUES}: ${e.message}`);
  }

  const version = parseVersion(field(body, 'Launcher version'));
  const known = matchKnownIssues(entries, item.title ?? '', plainText(body), labels.find(l => l.startsWith('runner: ')), version, m => core.warning(m));
  const reply = buildReply({ version, latest, known, askLog: lacksLog(body, labels), repoUrl });
  if (!reply) return;

  await comment(github, isIssue, item.node_id, reply);
  core.info('Replied: ' + [known.map(e => e.question).join(' | '), reply.includes('newer release') ? 'newer release' : ''].filter(Boolean).join(' | '));

  // The maintainer's own label for "try it on the new release". It is not created when it is missing.
  if (isIssue && reply.includes('A newer release is out')) {
    const retry = await findLabel(github, owner, repo, RETRY);
    if (retry) await addLabels(github, item.node_id, [retry.node_id]);
  }
}

// A release was published: tell the open posts that waited for it.
async function onRelease({ github, context, core }) {
  const tag = context.payload.workflow_run?.head_branch ?? '';
  if (!/^v\d+\.\d+\.\d+$/.test(tag)) {
    core.info(`"${tag}" is not a release tag.`);
    return;
  }
  const { owner, repo } = context.repo;
  const waiting = await findLabel(github, owner, repo, WAITING);
  if (!waiting) return;
  const retry = await findLabel(github, owner, repo, RETRY);

  const text = `**[${tag}](https://github.com/${owner}/${repo}/releases/tag/${tag}) is out.** This was marked "${WAITING}": ` +
    'please update the launcher and say here whether it is right now.\n\n_This is an automatic reply._';

  let told = 0;
  for (const kind of ['issue', 'discussion']) {
    const found = await github.graphql(
      `query($q: String!) { search(query: $q, type: ${kind === 'issue' ? 'ISSUE' : 'DISCUSSION'}, first: ${MAX_PER_RELEASE}) {
         nodes { ... on Issue { id number } ... on Discussion { id number } } } }`,
      { q: `repo:${owner}/${repo} is:open ${kind === 'issue' ? 'is:issue ' : ''}label:"${WAITING}"` });
    for (const node of found.search.nodes) {
      if (!node?.id || told >= MAX_PER_RELEASE) continue;
      await comment(github, kind === 'issue', node.id, text);
      await github.graphql(
        'mutation($id: ID!, $labels: [ID!]!) { removeLabelsFromLabelable(input: { labelableId: $id, labelIds: $labels }) { clientMutationId } }',
        { id: node.id, labels: [waiting.node_id] });
      if (retry) await addLabels(github, node.id, [retry.node_id]);
      core.info(`Told ${kind} #${node.number} about ${tag}`);
      told++;
    }
  }
}

module.exports = {
  onPost, onRelease,
  field, plainText, pickLabels, parseVersion, compareVersions, parseKnownIssues, matchKnownIssues, lacksLog, buildReply,
};
