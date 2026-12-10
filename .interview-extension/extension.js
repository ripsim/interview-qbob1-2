// Opens the question 02 pull request as one diff of all its files, and lets the candidate leave
// review comments on its lines. The comments are saved to answers/02.md.
const vscode = require('vscode');
const path = require('path');

const PR_FOLDER = 'questions/02-pull-request/';
const REPORT = 'answers/02.md';
const HEADER = '# Review comments\n\nThis file is written from the comments in the pull request view. A change you make here is lost.\n';
const ENTRY = /- \*\*Severity:\*\* (.+)\n  \*\*Where:\*\* `(.+):(\d+)(?:-(\d+))?`\n  \*\*Comment:\*\* (.+)/g;

/** Saved threads, each mapped to its severity and comment text. */
const saved = new Map();
let controller;

function workspaceFolder() {
  return vscode.workspace.workspaceFolders && vscode.workspace.workspaceFolders[0];
}

function prPath(uri) {
  if (!uri || uri.scheme !== 'file') return undefined;
  const relative = vscode.workspace.asRelativePath(uri, false);
  return relative.startsWith(PR_FOLDER) && relative.endsWith('.cs') ? relative.slice(PR_FOLDER.length) : undefined;
}

function lineText(start, end) {
  return start === end ? `line ${start}` : `lines ${start}-${end}`;
}

function show(thread, severity, text) {
  thread.comments = [{
    body: new vscode.MarkdownString(text),
    mode: vscode.CommentMode.Preview,
    author: { name: severity },
  }];
  thread.label = severity;
  thread.canReply = false;
  thread.collapsibleState = vscode.CommentThreadCollapsibleState.Expanded;
  saved.set(thread, { severity, text });
}

async function save() {
  const entries = [...saved.entries()]
    .map(([thread, value]) => {
      const where = prPath(thread.uri).replace(/^after\//, '');
      const start = thread.range.start.line + 1;
      const end = thread.range.end.line + 1;
      return { where, start, end, ...value };
    })
    .sort((a, b) => a.where.localeCompare(b.where) || a.start - b.start);

  const body = entries.length === 0
    ? '\nNo comments yet.\n'
    : entries.map((e) => `\n- **Severity:** ${e.severity}\n  **Where:** \`${e.where}:${e.start === e.end ? e.start : `${e.start}-${e.end}`}\`\n  **Comment:** ${e.text}\n`).join('');

  const report = vscode.Uri.joinPath(workspaceFolder().uri, REPORT);
  await vscode.workspace.fs.writeFile(report, Buffer.from(HEADER + body, 'utf8'));
}

async function restore() {
  const folder = workspaceFolder();
  if (!folder) return;
  const report = vscode.Uri.joinPath(folder.uri, REPORT);
  const text = await vscode.workspace.fs.readFile(report).then((bytes) => Buffer.from(bytes).toString('utf8'), () => '');
  for (const match of text.matchAll(ENTRY)) {
    const [, severity, where, start, end, comment] = match;
    const relative = where.startsWith('before/') ? where : `after/${where}`;
    const uri = vscode.Uri.joinPath(folder.uri, PR_FOLDER, relative);
    const range = new vscode.Range(Number(start) - 1, 0, Number(end || start) - 1, 0);
    show(controller.createCommentThread(uri, range, []), severity, comment);
  }
}

function addComment(severity) {
  return async (reply) => {
    const text = reply.text.trim().replace(/\s+/g, ' ');
    if (!text) {
      vscode.window.showWarningMessage('Write the comment first, then select the severity.');
      return;
    }
    show(reply.thread, severity, text);
    await save();
  };
}

async function deleteComment(thread) {
  saved.delete(thread);
  thread.dispose();
  await save();
}

async function openPullRequest() {
  const folder = workspaceFolder();
  if (!folder) return;
  const after = vscode.Uri.joinPath(folder.uri, PR_FOLDER, 'after');
  const before = vscode.Uri.joinPath(folder.uri, PR_FOLDER, 'before');
  const files = await vscode.workspace.findFiles(new vscode.RelativePattern(after, '**/*.cs'));
  if (files.length === 0) {
    vscode.window.showErrorMessage(`No code files are in ${PR_FOLDER}after. Restore the folder from the repository.`);
    return;
  }

  const changes = [];
  for (const file of files.sort((a, b) => a.path.localeCompare(b.path))) {
    const relative = path.posix.relative(after.path, file.path);
    const original = vscode.Uri.joinPath(before, relative);
    const exists = await vscode.workspace.fs.stat(original).then(() => true, () => false);
    changes.push([file, exists ? original : undefined, file]);
  }
  await vscode.commands.executeCommand('vscode.changes', 'Pull request: Add order progress endpoint', changes);
}

function activate(context) {
  controller = vscode.comments.createCommentController('interview-review', 'Review comments');
  controller.options = {
    prompt: 'Review comment',
    placeHolder: 'What is wrong, which request fails, and the fix. Then select the severity. Critical: security, or wrong data to a customer. Must fix: wrong on a normal request. Bug: wrong on an unusual input.',
  };
  controller.commentingRangeProvider = {
    provideCommentingRanges(document) {
      return prPath(document.uri) ? [new vscode.Range(0, 0, Math.max(document.lineCount - 1, 0), 0)] : [];
    },
  };

  const hint = vscode.window.createTextEditorDecorationType({
    after: {
      margin: '0 0 0 3em',
      color: new vscode.ThemeColor('editorCodeLens.foreground'),
      fontStyle: 'italic',
    },
  });
  const open = vscode.window.createStatusBarItem(vscode.StatusBarAlignment.Left, 1001);
  open.command = 'interview.openPullRequest';
  open.text = '$(git-pull-request) Open pull request';
  open.tooltip = 'Question 2: open all files of the pull request as one diff';
  open.show();
  const button = vscode.window.createStatusBarItem(vscode.StatusBarAlignment.Left, 1000);
  button.command = 'interview.addComment';
  button.backgroundColor = new vscode.ThemeColor('statusBarItem.warningBackground');

  function refresh() {
    const editor = vscode.window.activeTextEditor;
    const inPr = Boolean(editor && prPath(editor.document.uri));
    vscode.commands.executeCommand('setContext', 'interview.inPrFile', inPr);
    for (const visible of vscode.window.visibleTextEditors) {
      if (visible !== editor) visible.setDecorations(hint, []);
    }
    if (!inPr || editor.selection.isEmpty) {
      if (editor) editor.setDecorations(hint, []);
      button.hide();
      return;
    }
    const start = editor.selection.start.line + 1;
    let end = editor.selection.end.line + 1;
    if (end > start && editor.selection.end.character === 0) end -= 1;
    const lastLine = editor.document.lineAt(end - 1);
    editor.setDecorations(hint, [{
      range: new vscode.Range(lastLine.range.end, lastLine.range.end),
      renderOptions: { after: { contentText: `Comment on ${lineText(start, end)}: right-click, or Ctrl+Alt+F` } },
    }]);
    button.text = `$(comment-discussion) Comment on ${lineText(start, end)}`;
    button.tooltip = 'Question 2: add a review comment for the selected lines';
    button.show();
  }

  context.subscriptions.push(
    controller, hint, open, button,
    vscode.commands.registerCommand('interview.openPullRequest', openPullRequest),
    vscode.commands.registerCommand('interview.addComment', () => vscode.commands.executeCommand('workbench.action.addComment')),
    vscode.commands.registerCommand('interview.commentCritical', addComment('Critical')),
    vscode.commands.registerCommand('interview.commentMustFix', addComment('Must fix')),
    vscode.commands.registerCommand('interview.commentBug', addComment('Bug')),
    vscode.commands.registerCommand('interview.deleteComment', deleteComment),
    vscode.window.onDidChangeTextEditorSelection(refresh),
    vscode.window.onDidChangeActiveTextEditor(refresh),
  );
  refresh();
  return restore();
}

module.exports = { activate, deactivate() {} };
