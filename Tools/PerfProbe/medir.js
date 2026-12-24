#!/usr/bin/env node
// Medição de desempenho do build de teste web (WebGL) do Racha Brasil.
//
// Abre o jogo num Chromium sem janela com "?rbperf=1" no endereço: o jogo roda sozinho o roteiro do
// PerfProbe (menu, corrida rápida, oficina, dinamômetro e uma corrida com piloto automático) e
// escreve uma linha "[RBPERF]" por fase. Este script guarda essas linhas e, em cada fase, liga o
// perfilador de CPU do navegador para dizer quais funções gastaram o tempo. Os nomes das funções
// só aparecem se o build foi feito com RB_WEB_SIMBOLOS=1 (ver WebTestBuild).
//
// Uso:
//   node Tools/PerfProbe/medir.js <pasta do build web | endereço http> [pasta de saída]
//
// Opções por variável de ambiente:
//   RB_LARGURA, RB_ALTURA   tamanho da janela (padrão 1280x720)
//   RB_LIMITE_SEG           tempo máximo de espera pelo fim do roteiro (padrão 600)
//   RB_SEM_PERFIL=1         só as linhas do jogo, sem o perfilador
//   RB_TOPO                 quantas funções listar por fase (padrão 18)
//   RB_CHROMIUM             caminho de outro Chromium
//
// O resultado sai em <saída>/resultado.txt (e os perfis crus em <saída>/perfil-<fase>.cpuprofile).

const fs = require('fs');
const http = require('http');
const path = require('path');

const TAG = '[RBPERF]';
const TOP = parseInt(process.env.RB_TOPO || '18', 10);

const MIME = {
  '.html': 'text/html; charset=utf-8',
  '.js': 'application/javascript',
  '.wasm': 'application/wasm',
  '.data': 'application/octet-stream',
  '.json': 'application/json',
  '.css': 'text/css',
  '.png': 'image/png',
  '.jpg': 'image/jpeg',
  '.ico': 'image/x-icon',
  '.svg': 'image/svg+xml',
};

function serve(root) {
  return new Promise((resolve) => {
    const server = http.createServer((request, response) => {
      let relative = decodeURIComponent(request.url.split('?')[0]);
      if (relative.endsWith('/')) relative += 'index.html';
      const file = path.join(root, path.normalize(relative));
      if (!file.startsWith(path.resolve(root))) {
        response.writeHead(403).end();
        return;
      }
      fs.readFile(file, (error, bytes) => {
        if (error) {
          response.writeHead(404).end();
          return;
        }
        response.writeHead(200, { 'Content-Type': MIME[path.extname(file)] || 'application/octet-stream' });
        response.end(bytes);
      });
    });
    server.listen(0, '127.0.0.1', () => resolve(server));
  });
}

/** Soma o tempo próprio e o tempo total (com o que a função chama) por nome de função. */
function summarize(profile) {
  const nodes = new Map();
  for (const node of profile.nodes) nodes.set(node.id, node);
  const self = new Map();
  const deltas = profile.timeDeltas || [];
  let totalUs = 0;
  for (let i = 0; i < profile.samples.length; i++) {
    const us = Math.max(0, deltas[i] || 0);
    totalUs += us;
    self.set(profile.samples[i], (self.get(profile.samples[i]) || 0) + us);
  }

  const name = (node) => {
    const frame = node.callFrame || {};
    return frame.functionName || '(anônima ' + (frame.url || '').split('/').pop() + ':' + frame.lineNumber + ')';
  };

  const selfByName = new Map();
  const totalByName = new Map();
  const walk = (node, stack) => {
    const label = name(node);
    let sum = self.get(node.id) || 0;
    selfByName.set(label, (selfByName.get(label) || 0) + sum);
    const repeated = stack.has(label);
    if (!repeated) stack.add(label);
    for (const childId of node.children || []) sum += walk(nodes.get(childId), stack);
    if (!repeated) {
      stack.delete(label);
      totalByName.set(label, (totalByName.get(label) || 0) + sum);
    }
    return sum;
  };
  const root = profile.nodes.find((node) => !profile.nodes.some((other) => (other.children || []).includes(node.id)));
  if (root) walk(root, new Set());

  const top = (map) => [...map.entries()].sort((a, b) => b[1] - a[1]).slice(0, TOP);
  return { totalUs, self: top(selfByName), total: top(totalByName) };
}

function table(title, rows, totalUs) {
  const lines = ['  ' + title];
  for (const [label, us] of rows) {
    const percent = totalUs > 0 ? (100 * us) / totalUs : 0;
    lines.push('    ' + percent.toFixed(1).padStart(5) + '%  ' + (us / 1000).toFixed(0).padStart(7) + ' ms  ' + label.slice(0, 150));
  }
  return lines.join('\n');
}

async function main() {
  const target = process.argv[2];
  const out = path.resolve(process.argv[3] || 'rbperf-saida');
  if (!target) {
    console.error('uso: node medir.js <pasta do build web | endereço http> [pasta de saída]');
    process.exit(2);
  }

  fs.mkdirSync(out, { recursive: true });
  const width = parseInt(process.env.RB_LARGURA || '1280', 10);
  const height = parseInt(process.env.RB_ALTURA || '720', 10);
  const limitMs = 1000 * parseInt(process.env.RB_LIMITE_SEG || '600', 10);
  const profiling = process.env.RB_SEM_PERFIL !== '1';

  let server = null;
  let url = target;
  if (!/^https?:/.test(target)) {
    server = await serve(path.resolve(target));
    url = 'http://127.0.0.1:' + server.address().port + '/index.html';
  }
  url += (url.includes('?') ? '&' : '?') + 'rbperf=1';

  const { chromium } = require('playwright');
  const browser = await chromium.launch({
    executablePath: process.env.RB_CHROMIUM || undefined,
    args: ['--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--ignore-gpu-blocklist', '--autoplay-policy=no-user-gesture-required'],
  });
  const page = await browser.newPage({ viewport: { width, height } });
  const client = await page.context().newCDPSession(page);
  if (profiling) {
    await client.send('Profiler.enable');
    await client.send('Profiler.setSamplingInterval', { interval: 500 });
  }

  const report = [];
  const say = (line) => {
    report.push(line);
    console.log(line);
  };
  say('# Racha Brasil: medição ' + new Date().toISOString() + ' · ' + width + 'x' + height + ' · ' + url);

  let chain = Promise.resolve();
  let running = null;
  let finished;
  const done = new Promise((resolve) => (finished = resolve));
  const errors = [];

  const stopProfile = async (phase) => {
    if (!profiling || running !== phase) return;
    running = null;
    const { profile } = await client.send('Profiler.stop');
    fs.writeFileSync(path.join(out, 'perfil-' + phase + '.cpuprofile'), JSON.stringify(profile));
    const summary = summarize(profile);
    say(table('tempo próprio (' + (summary.totalUs / 1000).toFixed(0) + ' ms amostrados)', summary.self, summary.totalUs));
    say(table('tempo total (com o que a função chama)', summary.total, summary.totalUs));
  };

  page.on('console', (message) => {
    const text = message.text();
    const at = text.indexOf(TAG);
    if (at < 0) {
      if (message.type() === 'error') errors.push(text.slice(0, 300));
      return;
    }
    const line = text.slice(at + TAG.length).trim().split('\n')[0];
    chain = chain.then(async () => {
      const start = /^INICIO fase=(\S+)/.exec(line);
      const end = /^fase=(\S+)/.exec(line);
      if (start) {
        if (running) await stopProfile(running);
        if (profiling) {
          await client.send('Profiler.start');
          running = start[1];
        }
        return;
      }
      say(TAG + ' ' + line);
      if (end) await stopProfile(end[1]);
      if (line.startsWith('FIM')) finished(true);
    }).catch((error) => say('! erro do medidor: ' + error.message));
  });
  page.on('pageerror', (error) => errors.push(String(error).slice(0, 300)));

  await page.goto(url, { waitUntil: 'load', timeout: 120000 });
  const ok = await Promise.race([done, new Promise((resolve) => setTimeout(() => resolve(false), limitMs))]);
  await chain;
  if (!ok) say('! o roteiro não chegou ao FIM em ' + limitMs / 1000 + ' s');
  if (errors.length) say('# erros do console (' + errors.length + '):\n' + [...new Set(errors)].slice(0, 12).join('\n'));
  await page.screenshot({ path: path.join(out, 'fim.png') }).catch(() => {});
  await browser.close();
  if (server) server.close();
  fs.writeFileSync(path.join(out, 'resultado.txt'), report.join('\n') + '\n');
  console.log('\nresultado em ' + path.join(out, 'resultado.txt'));
  process.exit(ok ? 0 : 1);
}

main().catch((error) => {
  console.error(error);
  process.exit(1);
});
