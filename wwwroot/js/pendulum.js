(() => {
  'use strict';
  const QS = [
    { q: 'بدك إسبريسو؟',         s: 'تحميص طازج · كريما ذهبية · 100% بن أرابيكا',        c: [212, 163, 89],  roast: '93°C · ESPRESSO' },
    { q: 'بدك سبانيش لاتيه؟',    s: 'إسبريسو جوستا · حليب مكثف محلى · رغوة مخملية',      c: [194, 130, 72],  roast: '88°C · SPANISH'  },
    { q: 'بدك آيس كوفي؟',        s: 'آيس سبانيش لاتيه · كراميل ماكياتو · كولد برو 18 ساعة', c: [168, 114, 68],  roast: '04°C · ICED'     },
    { q: 'بدك سموذي أو موهيتو؟', s: 'باشن فروت · فراولة ونعناع طازج · مانجو طبيعي',       c: [224, 174, 92],  roast: '02°C · FRESH'    },
    { q: 'بدك حلى مع القهوة؟',   s: 'سان سيباستيان تشيز كيك · مولتن كيك · كوكيز طازج',    c: [181, 121, 74],  roast: '180°C · BAKERY'  }
  ];

  const $ = (id) => document.getElementById(id);
  const reduce = matchMedia('(prefers-reduced-motion: reduce)').matches;
  const hero = $('top'), la = $('la'), lq = $('lq'), bob = $('bob'), tele = $('tele'), cordLine = $('cordLine'), qText = $('qText'), qSub = $('qSub');
  if (!hero) return;

  const GLYPHS = 'ابتثجحخدذرزسشصضطظعغفقكلمنهوي؟';
  function decode(el, text, ms) {
    const token = (el._tok = (el._tok || 0) + 1);
    if (reduce) { el.textContent = text; return; }
    const chars = [...text], t0 = performance.now();
    (function frame(now) {
      if (el._tok !== token) return;
      const p = Math.min(1, (now - t0) / ms), reveal = Math.floor(p * chars.length);
      let out = '';
      for (let i = 0; i < chars.length; i++) out += (chars[i] === ' ' || i < reveal) ? chars[i] : GLYPHS[Math.floor(Math.random() * GLYPHS.length)];
      el.textContent = out;
      if (p < 1) requestAnimationFrame(frame); else el.textContent = text;
    })(t0);
  }

  let idx = 0;
  function showQ(i, instant) {
    if (instant) { qText.textContent = QS[i].q; qSub.textContent = QS[i].s; }
    else { decode(qText, QS[i].q, 620); decode(qSub, QS[i].s, 680); }
  }
  function advance() { idx = (idx + 1) % QS.length; showQ(idx, false); }

  let W = 0, H = 0, px = 0, py = 0, L = 0, A = 0.3, B = 164;
  function layout() {
    W = hero.clientWidth; H = hero.clientHeight; px = W / 2; py = -1.1 * H; L = 0.68 * H - py;
    A = Math.asin(Math.min((0.36 * W) / L, 0.5)) * (reduce ? 0.5 : 1);
    B = Math.max(116, Math.min(0.24 * H, 0.34 * W, 210));
    bob.style.width = bob.style.height = B + 'px';
    resizeBeans();
  }

  const PERIOD = reduce ? 10 : 6.6, W0 = (2 * Math.PI) / PERIOD;
  let phi = -Math.PI / 2 + 0.4, off = 0, theta = 0, prevTheta = 0, omega = 0, energy = 0;
  let prevSign = Math.cos(phi) >= 0 ? 1 : -1, dragging = false, dragV = 0, lastT = 0, lastA = 0, dir = 1, dragSide = 0;

  function pointerAngle(e) {
    const r = hero.getBoundingClientRect(), dx = e.clientX - r.left - px, dy = e.clientY - r.top - py, lim = A * 1.35;
    return Math.max(-lim, Math.min(lim, Math.atan2(dx, dy)));
  }

  bob.addEventListener('pointerdown', (e) => {
    dragging = true; document.body.classList.add('dragging'); bob.setPointerCapture(e.pointerId);
    lastT = performance.now(); lastA = theta; dragV = 0; dragSide = 0; e.preventDefault();
  });

  bob.addEventListener('pointermove', (e) => {
    if (!dragging) return;
    const now = performance.now(), a = pointerAngle(e), dt = Math.max((now - lastT) / 1000, 0.001);
    dragV = dragV * 0.6 + ((a - lastA) / dt) * 0.4; theta = a; lastA = a; lastT = now;
    if (a > A * 0.78 && dragSide !== 1) { dragSide = 1; advance(); }
    if (a < -A * 0.78) dragSide = -1;
  });

  function release() {
    if (!dragging) return;
    dragging = false; document.body.classList.remove('dragging');
    const s = Math.max(-1, Math.min(1, theta / A));
    if (Math.abs(dragV) > A * W0 * 0.12) dir = Math.sign(dragV);
    phi = Math.atan2(s, dir * Math.sqrt(1 - s * s)); off = theta - A * Math.sin(phi); prevSign = Math.cos(phi) >= 0 ? 1 : -1;
  }

  bob.addEventListener('pointerup', release);
  bob.addEventListener('pointercancel', release);
  bob.addEventListener('lostpointercapture', release);

  const cv = $('beans'), ctx = cv.getContext('2d', { alpha: false });
  let beans = [], rt = 0;

  function resizeBeans() {
    const dpr = Math.min(window.devicePixelRatio || 1, 2);
    cv.width = Math.round(W * dpr); cv.height = Math.round(H * dpr); ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    const count = Math.min(46, Math.max(20, Math.floor(W / 28)));
    beans = Array.from({ length: count }, () => ({
      x: Math.random() * W, y: Math.random() * H, size: 7 + Math.random() * 9,
      speed: 38 + Math.random() * 68, drift: (Math.random() - 0.5) * 24,
      rot: Math.random() * Math.PI * 2, rotSpeed: (Math.random() - 0.5) * 1.4, alpha: 0.25 + Math.random() * 0.45
    }));
  }

  function drawBean(b, rgb, boost) {
    ctx.save(); ctx.translate(b.x, b.y); ctx.rotate(b.rot);
    ctx.globalAlpha = Math.min(0.92, b.alpha + boost * 0.25);
    const rx = b.size * 0.64, ry = b.size;
    const grad = ctx.createRadialGradient(-rx * 0.25, -ry * 0.25, 1, 0, 0, ry);
    grad.addColorStop(0, '#6B4226'); grad.addColorStop(0.65, '#3B2214'); grad.addColorStop(1, '#1C1009');
    ctx.fillStyle = grad; ctx.beginPath(); ctx.ellipse(0, 0, rx, ry, 0, 0, Math.PI * 2); ctx.fill();
    ctx.strokeStyle = `rgb(${rgb[0]}, ${rgb[1]}, ${rgb[2]})`; ctx.lineWidth = 1.25;
    ctx.beginPath(); ctx.moveTo(0, -ry * 0.76); ctx.bezierCurveTo(rx * 0.34, -ry * 0.25, -rx * 0.34, ry * 0.25, 0, ry * 0.76); ctx.stroke();
    ctx.restore();
  }

  function drawBeans(dt, rgb) {
    const E = energy;
    ctx.fillStyle = '#0B2B22'; ctx.fillRect(0, 0, W, H);
    const speedMult = reduce ? 0.35 : (1 + E * 2.6);
    for (let i = 0; i < beans.length; i++) {
      const b = beans[i];
      b.y += b.speed * speedMult * dt;
      b.x += (b.drift + Math.sin(b.y * 0.015) * 14) * dt;
      b.rot += b.rotSpeed * speedMult * dt;
      if (b.y - b.size > H) { b.y = -b.size * 2; b.x = Math.random() * W; }
      if (b.x < -20) b.x = W + 20; if (b.x > W + 20) b.x = -20;
      drawBean(b, rgb, E);
    }
  }

  window.addEventListener('resize', () => { clearTimeout(rt); rt = setTimeout(layout, 120); });
  const cur = QS[0].c.slice();
  let last = performance.now(), shown = '';

  function loop(now) {
    const dt = Math.min((now - last) / 1000, 0.05); last = now;
    if (!dragging) {
      phi += W0 * dt; off *= Math.exp(-dt * 2.5); theta = A * Math.sin(phi) + off;
      const sign = Math.cos(phi) >= 0 ? 1 : -1;
      if (prevSign === 1 && sign === -1) advance();
      prevSign = sign;
    }
    const inst = (theta - prevTheta) / Math.max(dt, 0.001); prevTheta = theta;
    omega += (inst - omega) * Math.min(1, dt * 12);
    energy += (Math.min(1, Math.abs(omega) / (A * W0 * 1.1)) - energy) * Math.min(1, dt * 5);

    const tg = QS[idx].c, k = 1 - Math.exp(-dt * 2.4);
    for (let i = 0; i < 3; i++) cur[i] += (tg[i] - cur[i]) * k;
    const rgb = [Math.round(cur[0]), Math.round(cur[1]), Math.round(cur[2])];
    document.documentElement.style.setProperty('--accent', rgb.join(' '));

    const bx = px + L * Math.sin(theta), by = py + L * Math.cos(theta);
    const x0 = px + ((bx - px) * (0 - py)) / (by - py), xH = px + ((bx - px) * (H - py)) / (by - py);

    la.style.clipPath = `polygon(0 0,${x0.toFixed(1)}px 0,${xH.toFixed(1)}px ${H}px,0 ${H}px)`;
    lq.style.clipPath = `polygon(${x0.toFixed(1)}px 0,${W}px 0,${W}px ${H}px,${xH.toFixed(1)}px ${H}px)`;
    lq.style.background = `rgb(${rgb.join(',')})`;
    cordLine.setAttribute('x1', x0.toFixed(1)); cordLine.setAttribute('y1', '0');
    cordLine.setAttribute('x2', bx.toFixed(1)); cordLine.setAttribute('y2', by.toFixed(1));
    bob.style.transform = `translate3d(${(bx - B / 2).toFixed(1)}px,${(by - B / 2).toFixed(1)}px,0)`;

    const deg = (theta * 180) / Math.PI, a = deg.toFixed(1);
    if (a !== shown) { shown = a; tele.textContent = `${deg > 0 ? '+' : ''}${a}° · ${QS[idx].roast}`; }
    drawBeans(dt, rgb);
    requestAnimationFrame(loop);
  }

  layout(); showQ(0, true);
  requestAnimationFrame((t) => { last = t; loop(t); });
})();
