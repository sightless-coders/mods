// ==UserScript==
// @name         LILIS Boxing Manager - screen reader announcements
// @namespace    local.lbm.a11y
// @version      1.0.0
// @description  Makes LILIS Boxing Manager usable with NVDA: speaks results and messages, keeps focus on the screen you were on, and exposes which choice is selected. Patches the live page only; nothing of the game is copied or re-hosted.
// @match        https://namfo25.itch.io/lilis-boxing-manager*
// @match        https://*.itch.zone/html/*
// @homepageURL  https://github.com/sightless-coders/mods/tree/main/lilis-boxing-manager
// @downloadURL  https://raw.githubusercontent.com/sightless-coders/mods/main/lilis-boxing-manager/lilis-boxing-manager-announcer.user.js
// @updateURL    https://raw.githubusercontent.com/sightless-coders/mods/main/lilis-boxing-manager/lilis-boxing-manager-announcer.user.js
// @run-at       document-idle
// @grant        none
// ==/UserScript==

(function () {
  'use strict';

  if (window.__lbmA11y) return;
  // Only act inside the game itself. The itch.io page that hosts the frame has
  // none of these containers, and the game frame has no sandbox attribute, so
  // this script lands directly in the game document.
  if (!document.getElementById('gamewrap') || !document.getElementById('splash')) return;
  window.__lbmA11y = true;

  /* ------------------------------------------------------------------ *
   * helpers
   * ------------------------------------------------------------------ */
  function norm(s) { return String(s == null ? '' : s).replace(/\s+/g, ' ').trim(); }
  function visible(el) { return !!el && el.getClientRects().length > 0; }
  // textContent jams words together across <br> ("LILIS BOXING" + "MANAGER");
  // walk the text nodes and put a space between them.
  function flat(el) {
    if (!el) return '';
    var out = [];
    (function walk(n) {
      var c = n.firstChild;
      while (c) {
        if (c.nodeType === 3) { var t = norm(c.textContent); if (t) out.push(t); }
        else if (c.nodeType === 1 && c.tagName !== 'BR') walk(c);
        else if (c.nodeType === 1) out.push(' ');
        c = c.nextSibling;
      }
    })(el);
    return norm(out.join(' '));
  }

  /* ------------------------------------------------------------------ *
   * live regions - kept on <body>, outside every container the game
   * re-renders, so they survive and only their text changes.
   * ------------------------------------------------------------------ */
  var style = document.createElement('style');
  style.textContent =
    '.lbm-sr{position:absolute!important;width:1px!important;height:1px!important;' +
    'margin:-1px!important;padding:0!important;overflow:hidden!important;' +
    'clip:rect(0 0 0 0)!important;clip-path:inset(50%)!important;' +
    'white-space:nowrap!important;border:0!important;}';
  (document.head || document.documentElement).appendChild(style);

  function makeRegion(id, live) {
    var el = document.getElementById(id);
    if (!el) {
      el = document.createElement('div');
      el.id = id;
      el.className = 'lbm-sr';
      el.setAttribute('role', live === 'assertive' ? 'alert' : 'status');
      el.setAttribute('aria-live', live);
      el.setAttribute('aria-atomic', 'true');
      document.body.appendChild(el);
    }
    return el;
  }
  var polite = makeRegion('lbm-live-polite', 'polite');
  var urgent = makeRegion('lbm-live-alert', 'assertive');
  var log = (window.__lbmLog = []);

  function say(el, text) {
    text = norm(text);
    if (!text) return;
    log.push({ at: Date.now(), region: el.id, text: text });
    if (log.length > 200) log.shift();
    clearTimeout(el.__t);
    if (el.textContent) {
      // clear first so a repeated message is still spoken
      el.textContent = '';
      el.__t = setTimeout(function () { el.textContent = text; }, 60);
    } else {
      el.textContent = text;
    }
  }

  /* ------------------------------------------------------------------ *
   * readable text: walk the tree and join text nodes with '. ' so that
   * "Purse earned" + "€1,150" do not run together as "earned€1,150".
   * ------------------------------------------------------------------ */
  function readable(root, dropDirectButtons) {
    var clone = root.cloneNode(true);
    if (dropDirectButtons) {
      Array.prototype.slice.call(clone.children).forEach(function (c) {
        if (c.tagName === 'BUTTON') clone.removeChild(c);
      });
    }
    var parts = [];
    (function walk(node) {
      var n = node.firstChild;
      while (n) {
        if (n.nodeType === 3) {
          var t = norm(n.textContent);
          if (t) parts.push(t);
        } else if (n.nodeType === 1) {
          if (n.tagName !== 'BR') walk(n);
        }
        n = n.nextSibling;
      }
    })(clone);
    var out = '';
    parts.forEach(function (p) {
      if (!out) { out = p; return; }
      out += /[.!?:;,]$/.test(out) ? ' ' + p : '. ' + p;
    });
    return out;
  }

  /* ------------------------------------------------------------------ *
   * status snapshot: what the game shows about the career. The game never
   * prints a line after a week action, so a diff of these values is the
   * only thing there is to announce.
   * ------------------------------------------------------------------ */
  function readStatus() {
    var s = { values: {}, labels: {}, bars: [] };
    var sub = document.querySelector('#topbar .sub');
    if (sub) {
      var raw = norm(sub.textContent);
      s.raw = raw;
      // English status line: "Yr 1 . Week 4/52 . 0-1-0 (0 KO)". In French the
      // shape differs, so the line is announced as written instead.
      var m = raw.match(/Yr\s*(\d+)\s*\u00b7\s*Week\s*(\d+)\s*\/\s*(\d+)\s*\u00b7\s*([\d\-]+)/i);
      if (m) { s.year = m[1]; s.week = m[2]; s.weeks = m[3]; s.record = m[4]; }
    }
    function put(label, value, isBar) {
      if (!label || !value) return;
      var k = label.toLowerCase();
      s.values[k] = value;
      s.labels[k] = label;
      if (isBar) s.bars.push(k);
    }
    Array.prototype.forEach.call(document.querySelectorAll('#topbar .sb'), function (t) {
      put(norm((t.querySelector('span') || {}).textContent), norm((t.querySelector('b') || {}).textContent));
    });
    Array.prototype.forEach.call(document.querySelectorAll('#gamewrap .barcard'), function (c) {
      var l = c.querySelector('.lbl span');
      var v = c.querySelector('.lbl b');
      if (l && v) put(norm(l.textContent), norm(v.textContent), true);
    });
    return s;
  }

  function statusMessage(prev, now) {
    var parts = [];
    if (now.week && now.week !== prev.week) {
      parts.push('Week ' + now.week + (now.year ? ' of year ' + now.year : ''));
    }
    if (now.record && now.record !== prev.record) {
      var r = now.record.split('-');
      parts.push('Record ' + r[0] + ' wins, ' + r[1] + ' losses' + (r[2] ? ', ' + r[2] + ' draws' : ''));
    }
    if (!now.week && now.raw && now.raw !== prev.raw) parts.push(now.raw);
    // tiles and bars, spoken with the game's own labels so both languages work
    var pv = prev.values || {};
    Object.keys(now.values).forEach(function (k) {
      if (now.values[k] !== pv[k]) parts.push(now.labels[k] + ' ' + now.values[k]);
    });
    return parts.join('. ');
  }

  // said when a dialog closes and the week screen comes back
  function resumeMessage(now) {
    var parts = [];
    if (now.week) parts.push('Week ' + now.week + (now.year ? ' of year ' + now.year : ''));
    if (now.record) {
      var r = now.record.split('-');
      parts.push('Record ' + r[0] + ' wins, ' + r[1] + ' losses' + (r[2] ? ', ' + r[2] + ' draws' : ''));
    }
    if (!now.week && now.raw) parts.push(now.raw);
    now.bars.forEach(function (k) {
      if (now.values[k]) parts.push(now.labels[k] + ' ' + now.values[k]);
    });
    return parts.join('. ');
  }

  /* ------------------------------------------------------------------ *
   * training gains: the game shows a week action's effect on the
   * attributes only on another tab, and never as a sentence. It does
   * write them to its own local save, so diff that.
   * ------------------------------------------------------------------ */
  var SAVE_KEY = 'lilisBoxingManagerSave_v1';
  var ATTRS = { power: 'Power', chin: 'Chin', speed: 'Speed', footwork: 'Footwork',
                stamina: 'Stamina', ringIQ: 'Ring IQ', defense: 'Defense', accuracy: 'Accuracy' };

  function readSave() {
    try {
      var raw = localStorage.getItem(SAVE_KEY);
      if (!raw) return null;
      var o = JSON.parse(raw);
      return o && o.player && o.player.attrs ? o : null;
    } catch (e) { return null; }
  }

  function attrMessage(prev, now) {
    if (!prev || !now) return '';
    var parts = [];
    Object.keys(now.player.attrs).forEach(function (k) {
      var a = prev.player.attrs[k], b = now.player.attrs[k];
      if (typeof a !== 'number' || typeof b !== 'number') return;
      if (Math.abs(b - a) < 0.05) return;
      var f = function (n) { return String(Math.round(n * 10) / 10); };
      parts.push((ATTRS[k] || k) + ' ' + f(b) + (b > a ? ', up from ' + f(a) : ', down from ' + f(a)));
    });
    return parts.join('. ');
  }

  /* ------------------------------------------------------------------ *
   * screens
   * ------------------------------------------------------------------ */
  var PANEL_IDS = ['splash', 'home', 'create', 'game'];
  function activePanel() {
    for (var i = 0; i < PANEL_IDS.length; i++) {
      var el = document.getElementById(PANEL_IDS[i]);
      if (visible(el)) return el;
    }
    return null;
  }
  function panelTitle() {
    var p = activePanel();
    if (!p) return '';
    var h = p.querySelector('h1, h2, h3');
    return h ? flat(h) : '';
  }
  function panelKey() {
    var p = activePanel();
    var tab = document.querySelector('#navtabs button.active');
    return (p ? p.id : '-') + '|' + (tab ? norm(tab.textContent) : '-');
  }

  /* ------------------------------------------------------------------ *
   * focus memory: the game re-renders a whole container, so the focused
   * node disappears and focus falls to <body>. Remember what was focused
   * and find its replacement after the render.
   * ------------------------------------------------------------------ */
  var lastFocusKey = null;

  function keyOf(el) {
    if (!el || el.nodeType !== 1 || el === document.body) return null;
    if (el.id) return 'id:' + el.id;
    var a = el.getAttribute && (el.getAttribute('data-tab') || el.getAttribute('data-attr') || el.getAttribute('data-lang'));
    if (a) return 'attr:' + a;
    return 'txt:' + el.tagName + ':' + norm(el.textContent).slice(0, 90);
  }

  document.addEventListener('focusin', function (e) {
    var k = keyOf(e.target);
    if (k) lastFocusKey = k;
  }, true);

  function findByKey(k) {
    if (!k) return null;
    if (k.indexOf('id:') === 0) {
      var byId = document.getElementById(k.slice(3));
      return visible(byId) ? byId : null;
    }
    var all = document.querySelectorAll('button, a[href], input, select, textarea, [tabindex]');
    for (var i = 0; i < all.length; i++) {
      if (keyOf(all[i]) === k && visible(all[i])) return all[i];
    }
    return null;
  }

  /* ------------------------------------------------------------------ *
   * selection state
   * ------------------------------------------------------------------ */
  function applyStates() {
    var groups = [];
    Array.prototype.forEach.call(document.querySelectorAll('button.choice-btn'), function (b) {
      var p = b.parentElement;
      if (!p) return;
      var g = null;
      for (var i = 0; i < groups.length; i++) if (groups[i].parent === p) { g = groups[i]; break; }
      if (!g) { g = { parent: p, buttons: [] }; groups.push(g); }
      g.buttons.push(b);
    });
    groups.forEach(function (g) {
      var anySelected = g.buttons.some(function (b) { return b.classList.contains('selected'); });
      g.buttons.forEach(function (b) {
        if (anySelected) b.setAttribute('aria-pressed', b.classList.contains('selected') ? 'true' : 'false');
        else b.removeAttribute('aria-pressed');   // one-shot action buttons, not toggles
      });
    });
    Array.prototype.forEach.call(document.querySelectorAll('#navtabs button'), function (b) {
      if (b.classList.contains('active')) b.setAttribute('aria-current', 'page');
      else b.removeAttribute('aria-current');
    });
    Array.prototype.forEach.call(document.querySelectorAll('.langtoggle button'), function (b) {
      b.setAttribute('aria-pressed', b.classList.contains('active') ? 'true' : 'false');
    });
  }

  /* ------------------------------------------------------------------ *
   * modal: dialog semantics, spoken content, focus inside
   * ------------------------------------------------------------------ */
  var lastModalText = '';

  function handleModal() {
    var root = document.getElementById('modalRoot');
    var modal = root ? root.querySelector('.modal') : null;
    if (!modal) { lastModalText = ''; return false; }

    var text = readable(modal, true);
    if (!text || text === lastModalText) return true;
    lastModalText = text;

    if (!modal.hasAttribute('role')) modal.setAttribute('role', 'dialog');
    modal.setAttribute('aria-modal', 'true');
    modal.setAttribute('tabindex', '-1');
    var h = modal.querySelector('h1, h2, h3, h4');
    if (h) {
      if (!h.id) h.id = 'lbm-dialog-title';
      modal.setAttribute('aria-labelledby', h.id);
    }
    say(urgent, text);

    var first = modal.querySelector('button, input, select, textarea, a[href]');
    setTimeout(function () { (first || modal).focus(); }, 120);
    return true;
  }

  /* ------------------------------------------------------------------ *
   * toasts (if the game ever uses them)
   * ------------------------------------------------------------------ */
  var seenToasts = new Set();
  function handleToasts() {
    var root = document.getElementById('toastRoot');
    if (!root) return;
    Array.prototype.forEach.call(root.children, function (c) {
      if (seenToasts.has(c)) return;
      seenToasts.add(c);
      var t = norm(c.textContent);
      if (t) say(polite, t);
    });
  }

  /* ------------------------------------------------------------------ *
   * focus restore
   * ------------------------------------------------------------------ */
  function restoreFocus(modalOpen) {
    var a = document.activeElement;
    var lost = !a || a === document.body || a === document.documentElement || !a.isConnected;
    if (!lost) return null;
    if (modalOpen) {
      var modal = document.querySelector('#modalRoot .modal');
      if (modal && !modal.contains(document.activeElement)) {
        (modal.querySelector('button') || modal).focus();
      }
      return 'modal';
    }
    var target = findByKey(lastFocusKey);
    if (target && !target.closest('#modalRoot')) { target.focus(); return 'key'; }
    var panel = activePanel();
    var h = panel && panel.querySelector('h1, h2, h3');
    if (h) { h.setAttribute('tabindex', '-1'); h.focus(); return 'heading'; }
    return null;
  }

  /* ------------------------------------------------------------------ *
   * keyboard: keep Tab inside an open modal
   * ------------------------------------------------------------------ */
  document.addEventListener('keydown', function (e) {
    if (e.key !== 'Tab') return;
    var modal = document.querySelector('#modalRoot .modal');
    if (!modal) return;
    var f = modal.querySelectorAll('button, a[href], input, select, textarea, [tabindex]:not([tabindex="-1"])');
    if (!f.length) return;
    var first = f[0], last = f[f.length - 1];
    if (e.shiftKey && (document.activeElement === first || document.activeElement === modal)) {
      e.preventDefault(); last.focus();
    } else if (!e.shiftKey && document.activeElement === last) {
      e.preventDefault(); first.focus();
    }
  }, true);

  /* ------------------------------------------------------------------ *
   * the tick: one debounced pass after any DOM change
   * ------------------------------------------------------------------ */
  var snap = {};
  var saveSnap = null;
  var lastPanel = panelKey();
  var modalWasOpen = false;
  var firstTick = true;
  var queued = false;

  function tick() {
    if (queued) return;
    queued = true;
    setTimeout(run, 40);
  }

  function run() {
    queued = false;
    // the game must never be able to remove our regions
    if (!polite.isConnected) document.body.appendChild(polite);
    if (!urgent.isConnected) document.body.appendChild(urgent);

    applyStates();
    var modalOpen = handleModal();
    handleToasts();

    var where = restoreFocus(modalOpen);

    var msgs = [];
    var pk = panelKey();
    var newPanel = pk !== lastPanel;
    if (newPanel) lastPanel = pk;

    var now = readStatus();
    var nowSave = readSave();
    // a career that went backwards in time is a new career: its attributes are
    // reset, and announcing that as "Power down from 53.7" would be nonsense
    var restart = !!(saveSnap && nowSave &&
      (nowSave.player.year < saveSnap.player.year ||
       (nowSave.player.year === saveSnap.player.year && nowSave.player.week < saveSnap.player.week)));

    if (!firstTick && !modalOpen) {
      if (modalWasOpen) {
        var r = resumeMessage(now);
        if (r) msgs.push(r);
      } else {
        var s = statusMessage(snap, now);
        if (s) msgs.push(s);
      }
      if (!restart) {
        var a = attrMessage(saveSnap, nowSave);
        if (a) msgs.push(a);
      }
    }
    modalWasOpen = modalOpen;
    saveSnap = nowSave;
    // a title that focus is about to land on is spoken by the screen reader
    // as part of the focus change, so do not repeat it in the live region
    if (newPanel && !firstTick && where !== 'heading') {
      var title = panelTitle();
      if (title) msgs.unshift(title);
    }
    snap = now;
    firstTick = false;

    if (msgs.length) say(polite, msgs.join('. '));
  }

  var obs = new MutationObserver(function (muts) {
    for (var i = 0; i < muts.length; i++) {
      var t = muts[i].target;
      var el = t.nodeType === 1 ? t : t.parentElement;
      if (el && el.closest && el.closest('.lbm-sr')) continue;  // our own regions
      tick();
      return;
    }
  });
  obs.observe(document.body, {
    childList: true, subtree: true, characterData: true,
    attributes: true, attributeFilter: ['class', 'style']
  });

  run();
  window.addEventListener('load', tick);
})();
