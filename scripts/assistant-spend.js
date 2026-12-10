#!/usr/bin/env node
// Prints a Markdown report of the AI assistant's token use and estimated cost, from the
// Claude Code transcripts in the folder given as the first argument.
//
// The cost is an estimate from the price table below. The Claude Console shows the billed
// amount for the workspace of the candidate's API key.
const fs = require('fs');
const path = require('path');

// USD for each million tokens: input, output, cache read. A cache write costs 1.25 times the
// input price for the 5-minute cache and 2 times for the 1-hour cache.
const PRICES = [
  ['claude-fable-5-2', 8, 40, 0.2],
  ['claude-opus-5-5', 4, 20, 0.2],
  ['claude-sonnet-5-5', 2, 10, 0.1],
  ['claude-haiku-5-5', 0.1, 0.5, 0.01],
  ['claude-opus-5', 5, 25, 0.5],
  ['claude-sonnet-5', 2, 10, 0.2],
  ['claude-haiku-4-5', 1, 5, 0.1],
];

function transcriptFiles(folder) {
  if (!fs.existsSync(folder)) return [];
  return fs.readdirSync(folder, { recursive: true })
    .filter((name) => name.endsWith('.jsonl'))
    .map((name) => path.join(folder, name));
}

// One API response is written as several lines with the same message id. The last line has
// the final usage, so a later line replaces an earlier one.
const responses = new Map();
for (const file of transcriptFiles(process.argv[2] || '')) {
  for (const line of fs.readFileSync(file, 'utf8').split('\n')) {
    if (!line.trim()) continue;
    let entry;
    try {
      entry = JSON.parse(line);
    } catch (error) {
      throw new Error(`${file} has a line that is not JSON: ${line.slice(0, 80)}`, { cause: error });
    }
    const message = entry.message;
    if (entry.type !== 'assistant' || !message || !message.usage || !message.id) continue;
    // Claude Code writes its own notices with the model '<synthetic>'. They are not API requests.
    if (message.model === '<synthetic>') continue;
    responses.set(`${message.id}|${entry.requestId}`, { model: message.model || 'unknown', usage: message.usage });
  }
}

const models = new Map();
for (const { model, usage } of responses.values()) {
  const row = models.get(model) || { requests: 0, input: 0, write5m: 0, write1h: 0, read: 0, output: 0 };
  const creation = usage.cache_creation || {};
  const write1h = creation.ephemeral_1h_input_tokens || 0;
  row.requests += 1;
  row.input += usage.input_tokens || 0;
  row.write1h += write1h;
  row.write5m += (usage.cache_creation_input_tokens || 0) - write1h;
  row.read += usage.cache_read_input_tokens || 0;
  row.output += usage.output_tokens || 0;
  models.set(model, row);
}

function cost(model, row) {
  const price = PRICES.find(([prefix]) => model.startsWith(prefix));
  if (!price) return undefined;
  const [, input, output, read] = price;
  return (row.input * input + row.write5m * input * 1.25 + row.write1h * input * 2 + row.read * read + row.output * output) / 1e6;
}

const number = (value) => value.toLocaleString('en-US');
let total = 0;
const unpriced = [];
const lines = [
  '# AI assistant spend',
  '',
  'This is an estimate from the assistant transcripts. The Claude Console shows the billed amount for the workspace of the API key.',
  '',
];

if (models.size === 0) {
  lines.push('No assistant requests are in the transcripts.', '');
} else {
  lines.push('| Model | Requests | Input | Cache write | Cache read | Output | Estimated cost (USD) |');
  lines.push('|---|---:|---:|---:|---:|---:|---:|');
  for (const [model, row] of [...models.entries()].sort()) {
    const value = cost(model, row);
    if (value === undefined) unpriced.push(model); else total += value;
    lines.push(`| ${model} | ${number(row.requests)} | ${number(row.input)} | ${number(row.write5m + row.write1h)} | ${number(row.read)} | ${number(row.output)} | ${value === undefined ? 'no price' : value.toFixed(2)} |`);
  }
  lines.push('');
}

lines.push(`**Total estimate: ${total.toFixed(2)} USD**`);
if (unpriced.length > 0) {
  lines.push('', `The total does not include ${unpriced.join(', ')}. The price table in scripts/assistant-spend.js has no price for it.`);
}
console.log(lines.join('\n'));
