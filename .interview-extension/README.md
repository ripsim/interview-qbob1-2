# RipSim interview tools

A VS Code extension for this workspace. It adds the command **Add finding for the selected lines** to the files of the question 02 pull request.

To change it, edit `extension.js` or `package.json`, then make the package again:

```bash
npx -y @vscode/vsce package --no-dependencies --allow-missing-repository --out interview-tools.vsix
```

Commit the new `interview-tools.vsix`. The workspace installs that file when it opens.
