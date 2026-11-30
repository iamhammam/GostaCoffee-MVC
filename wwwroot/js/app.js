(() => {
  'use strict';

  const MENU = window.GOSTA_MENU || [];
  const $ = (id) => document.getElementById(id);
  let activeCat = 'all';
  let fulfillmentMode = 'pickup';
  const DELIVERY_FEE = 1.00;
  const cart = new Map();
  let activeOrder = null;
  let coupon = null;
  let trackerInterval = null;
  let toastTimer = null;

  const toastEl = $('toast');
  function showToast(msg) {
    toastEl.textContent = msg;
    toastEl.classList.add('show');
    clearTimeout(toastTimer);
    toastTimer = setTimeout(() => toastEl.classList.remove('show'), 2400);
  }

  const couponDisc = () => {
    if (!coupon) return 0;
    let e = 0;
    cart.forEach(({ item, qty }) => {
      if (coupon.items === 'all' || coupon.items.includes(item.id)) e += item.price * qty;
    });
    return +(e * coupon.percent / 100).toFixed(2);
  };
  function playPagerChime() {
  try {
    const AudioCtx = window.AudioContext || window.webkitAudioContext;
    if (!AudioCtx) return;
    const actx = new AudioCtx();
    const notes = [587.33, 880, 1174.66];
    notes.forEach((freq, idxNote) => {
      const osc = actx.createOscillator();
      const gain = actx.createGain();
      osc.type = 'sine';
      osc.frequency.value = freq;
      gain.gain.setValueAtTime(0.001, actx.currentTime + idxNote * 0.14);
      gain.gain.exponentialRampToValueAtTime(0.16, actx.currentTime + idxNote * 0.14 + 0.03);
      gain.gain.exponentialRampToValueAtTime(0.001, actx.currentTime + idxNote * 0.14 + 0.36);
      osc.connect(gain);
      gain.connect(actx.destination);
      osc.start(actx.currentTime + idxNote * 0.14);
      osc.stop(actx.currentTime + idxNote * 0.14 + 0.38);
    });
  } catch (err) {
    // Audio blocked or unsupported
  }
}

  function setFulfillmentMode(mode) {
    fulfillmentMode = mode;
    const isPickup = mode === 'pickup';
    $('modePickupBtn').classList.toggle('active', isPickup);
    $('modeDeliveryBtn').classList.toggle('active', !isPickup);
    $('pickupFields').hidden = !isPickup;
    $('deliveryFields').hidden = isPickup;
    renderCart();
  }

  $('modePickupBtn')?.addEventListener('click', () => setFulfillmentMode('pickup'));
  $('modeDeliveryBtn')?.addEventListener('click', () => setFulfillmentMode('delivery'));

  function renderMenu() {
    const grid = $('menuGrid');
    if (!grid) return;
    const items = activeCat === 'all' ? MENU : MENU.filter((m) => m.cat === activeCat);
    grid.innerHTML = items.map((item) => {
      const entry = cart.get(item.id);
      const qty = entry ? entry.qty : 0;
      return `
        <article class="panel m-card">
          <div>
            <div class="m-top">
              <span class="m-cat">${item.catLabel}</span>
              ${item.badge ? `<span class="m-badge">${item.badge}</span>` : ''}
            </div>
            <h3>${item.name}</h3>
            <p>${item.desc}</p>
          </div>
          <div class="m-foot">
            <span class="m-price">${item.price.toFixed(2)} د.أ</span>
            ${qty === 0
              ? `<button type="button" class="add-btn" onclick="addItem('${item.id}')">+ أضف للطلب</button>`
              : `<div class="qty-box">
                   <button type="button" onclick="changeQty('${item.id}', -1)">−</button>
                   <span>${qty}</span>
                   <button type="button" class="plus" onclick="changeQty('${item.id}', 1)">+</button>
                 </div>`
            }
          </div>
        </article>
      `;
    }).join('');
  }

  function renderCart() {
    let count = 0, sub = 0;
    cart.forEach(({ item, qty }) => { count += qty; sub += item.price * qty; });

    const fee = (fulfillmentMode === 'delivery' && count > 0) ? DELIVERY_FEE : 0;
    const disc = couponDisc();
    const total = Math.max(0, sub - disc + fee);

    $('cartDiscount').textContent = disc ? `− ${disc.toFixed(2)} د.أ` : '0.00 د.أ';
    $('cartCount').textContent = String(count);
    $('cartSubtotal').textContent = `${sub.toFixed(2)} د.أ`;
    $('deliveryFeeLabel').textContent = fulfillmentMode === 'delivery' ? 'رسوم التوصيل (الزرقاء):' : 'رسوم الاستلام من الفرع:';
    $('cartDeliveryFee').textContent = `${fee.toFixed(2)} د.أ`;
    $('cartTotal').textContent = `${total.toFixed(2)} د.أ`;

    const list = $('cartList');
    if (cart.size === 0) {
      list.innerHTML = `<p style="text-align:center;color:#C8BBA8;padding:18px 0;">سلتك فارغة حالياً — اختر مشروبك من منيو جوستا.</p>`;
      return;
    }

    const rows = [];
    cart.forEach(({ item, qty }) => {
      rows.push(`
        <div class="cart-row">
          <div>
            <strong style="display:block;font-family:var(--display);color:#F5EFE6;">${item.name}</strong>
            <span style="font-size:0.82rem;color:#D4A359;">${(item.price * qty).toFixed(2)} د.أ</span>
          </div>
          <div class="qty-box">
            <button type="button" onclick="changeQty('${item.id}', -1)">−</button>
            <span>${qty}</span>
            <button type="button" class="plus" onclick="changeQty('${item.id}', 1)">+</button>
          </div>
        </div>
      `);
    });
    list.innerHTML = rows.join('');
  }

  window.addItem = (id) => {
    const item = MENU.find((m) => m.id === id);
    if (!item) return;
    const cur = cart.get(id);
    if (cur) cur.qty += 1; else cart.set(id, { item, qty: 1 });
    renderMenu(); renderCart();
    showToast(`تمت إضافة "${item.name}" للسلة`);
  };

  window.changeQty = (id, delta) => {
    const cur = cart.get(id);
    if (!cur) return;
    cur.qty += delta;
    if (cur.qty <= 0) cart.delete(id);
    renderMenu(); renderCart();
  };

  window.pickBranch = (branchName) => {
    $('branchSelect').value = branchName;
    $('deliveryBranchSelect').value = branchName;
    setFulfillmentMode('pickup');
    $('cartModal').hidden = false;
    document.body.classList.add('lock');
    showToast(`تم اختيار ${branchName}`);
  };

  document.querySelectorAll('.cat-btn').forEach((btn) => {
    btn.addEventListener('click', () => {
      activeCat = btn.dataset.cat || 'all';
      document.querySelectorAll('.cat-btn').forEach((b) => b.classList.toggle('active', b === btn));
      renderMenu();
    });
  });

  $('openCartBtn')?.addEventListener('click', () => { $('cartModal').hidden = false; document.body.classList.add('lock'); });
  $('closeCartBtn')?.addEventListener('click', () => { $('cartModal').hidden = true; document.body.classList.remove('lock'); });

  // Coupon Validation via API
  $('couponBtn')?.addEventListener('click', async () => {
    const code = $('couponInput').value.trim();
    if (!code) return;
    const res = await fetch(`/api/orders/validate-coupon?code=${encodeURIComponent(code)}`);
    if (!res.ok) {
      coupon = null; renderCart();
      showToast('كود الخصم غير صحيح أو غير فعال');
      return;
    }
    coupon = await res.json();
    renderCart();
    showToast(`تم تطبيق الكود ${coupon.code} (${coupon.percent}%)`);
  });

  // Submit Order to ASP.NET MVC Controller
  $('confirmOrderBtn')?.addEventListener('click', async () => {
    if (cart.size === 0) { showToast('أضف مشروبات للسلة أولاً'); return; }

    const isPickup = fulfillmentMode === 'pickup';
    const branch = isPickup ? $('branchSelect').value : $('deliveryBranchSelect').value;
    const address = $('deliveryAddressInput').value.trim();
    const phone = $('deliveryPhoneInput').value.trim();

    if (!isPickup && !address) {
      showToast('يرجى إدخال الحي أو العنوان في الزرقاء للتوصيل');
      return;
    }

    const items = [];
    cart.forEach(({ item, qty }) => items.push({ menuItemId: item.id, quantity: qty }));

    const payload = {
      mode: fulfillmentMode,
      branch,
      note: $('pickupNoteInput').value.trim(),
      address,
      phone,
      couponCode: coupon ? coupon.code : null,
      items
    };

    const res = await fetch('/api/orders', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload)
    });

    if (!res.ok) { showToast('حدث خطأ أثناء إرسال الطلب'); return; }

    const orderObj = await res.json();
    localStorage.setItem('gosta_my_order', orderObj.id);
    coupon = null; $('couponInput').value = '';
    cart.clear(); renderMenu(); renderCart();
    showToast(`تم تأكيد الطلب ${orderObj.id} بنجاح!`);
    startLiveTracker(orderObj, false);
  });

  const PICKUP_STAGES = [
    { title: 'تم استلام الطلب', desc: 'تم تأكيد طلبك وإرساله مباشرة إلى شاشة الباريستا في الفرع.' },
    { title: 'جاري التحضير والطحن', desc: 'الباريستا يقوم بطحن البن الطازج واستخلاص جرعة الإسبريسو الآن.' },
    { title: 'التغليف والتجهيز على الكاونتر', desc: 'يتم وضع الغطاء الحراري وتجهيز طلبك على منصة الاستلام.' },
    { title: 'جاهز للاستلام!', desc: 'بيجر جوستا يرن الآن! تفضل إلى الكاونتر لاستلام طلبك ساخناً.' }
  ];

  const DELIVERY_STAGES = [
    { title: 'تم استلام الطلب', desc: 'تم قبول طلبك وتأكيد عنوان التوصيل في الزرقاء.' },
    { title: 'جاري تحضير القهوة والتغليف الحراري', desc: 'نحضر مشروباتك ونغلف الأكواب بإحكام للحفاظ على الحرارة والبرودة.' },
    { title: 'خرج مع الكابتن للتوصيل', desc: 'الكابتن في طريقه إليك عبر شوارع الزرقاء الآن.' },
    { title: 'تم التوصيل، صحة وعافية!', desc: 'وصل طلبك لباب البيت. نتمنى لك تجربة رائعة مع جوستا كوفي!' }
  ];

  function renderTracker() {
    if (!activeOrder) return;
    const isPickup = activeOrder.mode === 'pickup';
    const stages = isPickup ? PICKUP_STAGES : DELIVERY_STAGES;
    const stageIdx = activeOrder.stageIndex;
    const isComplete = stageIdx >= stages.length - 1;

    $('trackerFabLabel').textContent = isComplete
      ? `${activeOrder.id} · ${isPickup ? 'جاهز للاستلام!' : 'تم التوصيل ✓'}`
      : `تتبع ${activeOrder.id} · ${stages[stageIdx].title}`;

    const stepsHtml = stages.map((st, idxStep) => {
      const stateClass = idxStep < stageIdx ? 'done' : idxStep === stageIdx ? 'active' : '';
      return `
        <div class="step-item ${stateClass}">
          <div class="step-num">${idxStep < stageIdx ? '✓' : idxStep + 1}</div>
          <div class="step-info"><h4>${st.title}</h4><p>${st.desc}</p></div>
        </div>
      `;
    }).join('');

    $('trackerBody').innerHTML = `
      <div class="tracker-hero-card">
        <div class="tracker-top-meta">
          <span class="order-id-pill">${activeOrder.id} · ${isPickup ? 'استلام من الفرع' : 'توصيل للمنزل'}</span>
          <span class="eta-badge">${isComplete ? 'مكتمل ✓' : 'قيد التنفيذ'}</span>
        </div>
        <div style="font-size:0.86rem;color:#DFD4C3;">
          <strong>الأصناف:</strong> ${activeOrder.items.map(i => `${i.name} (×${i.qty})`).join(' · ')}
        </div>
        <div style="font-size:0.84rem;color:#D4A359;font-weight:700;">
          المجموع: ${Number(activeOrder.total).toFixed(2)} د.أ ${isPickup ? `· كود الكاونتر: ${activeOrder.pickupCode}` : ''}
        </div>
      </div>
      <div class="steps-list">${stepsHtml}</div>
    `;
  }

  async function syncMyOrder() {
    if (!activeOrder) return;
    try {
      const res = await fetch(`/api/orders/${encodeURIComponent(activeOrder.id)}`);
      if (!res.ok) return;
      const fresh = await res.json();
      if (fresh.stageIndex !== activeOrder.stageIndex) {
  activeOrder.stageIndex = fresh.stageIndex;
  if (fresh.stageIndex === 3) {
    if (activeOrder.mode === 'pickup') {
      playPagerChime();
      setTimeout(playPagerChime, 1300);
    }
    showToast(`🔔 طلبك ${activeOrder.id} جاهز!`);
  }
  renderTracker();
}
    } catch (e) {}
  }

  function startLiveTracker(order, silent) {
    activeOrder = order;
    $('openTrackerBtn').hidden = false;
    $('cartModal').hidden = true;
    $('trackerModal').hidden = !!silent;
    if (!silent) document.body.classList.add('lock');
    renderTracker();
    clearInterval(trackerInterval);
    trackerInterval = setInterval(syncMyOrder, 3000);
  }

  $('openTrackerBtn')?.addEventListener('click', () => { $('trackerModal').hidden = false; document.body.classList.add('lock'); renderTracker(); });
  $('closeTrackerBtn')?.addEventListener('click', () => { $('trackerModal').hidden = true; document.body.classList.remove('lock'); });
  $('newOrderBtn')?.addEventListener('click', () => { $('trackerModal').hidden = true; document.body.classList.remove('lock'); });

  // Resume active order from localStorage if exists
  const savedOrderId = localStorage.getItem('gosta_my_order');
  if (savedOrderId) {
    fetch(`/api/orders/${encodeURIComponent(savedOrderId)}`)
      .then(r => r.ok ? r.json() : null)
      .then(o => { if (o && o.stageIndex < 3) startLiveTracker(o, true); });
  }

  renderMenu();
  renderCart();
})();
