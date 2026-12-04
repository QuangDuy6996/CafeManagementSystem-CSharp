// SGU Coffee House – tương tác phía trình duyệt (không phụ thuộc thư viện ngoài Bootstrap).
// Mọi tính năng đều là "progressive enhancement": khi tắt JavaScript, các form vẫn hoạt động bình thường.
(() => {
    'use strict';

    const toastContainer = document.getElementById('toast-container');

    function showToast(message, type = 'success') {
        if (!toastContainer || !window.bootstrap || !message) return;
        const el = document.createElement('div');
        el.className = `toast toast-${type}`;
        el.setAttribute('role', 'status');
        el.setAttribute('aria-live', 'polite');
        el.setAttribute('aria-atomic', 'true');
        el.innerHTML = '<div class="d-flex"><div class="toast-body"></div>' +
            '<button type="button" class="btn-close me-2 m-auto" data-bs-dismiss="toast" aria-label="Đóng"></button></div>';
        el.querySelector('.toast-body').textContent = message;
        toastContainer.appendChild(el);
        el.addEventListener('hidden.bs.toast', () => el.remove());
        new bootstrap.Toast(el, { delay: 3500 }).show();
    }

    // Thông báo do máy chủ gửi về (TempData).
    document.querySelectorAll('.toast[data-autoshow]').forEach(el => {
        el.addEventListener('hidden.bs.toast', () => el.remove());
        new bootstrap.Toast(el, { delay: 5000 }).show();
    });

    function updateCartBadge(count) {
        document.querySelectorAll('[data-cart-count]').forEach(badge => {
            badge.textContent = count;
            badge.classList.toggle('d-none', count <= 0);
            badge.classList.remove('bump');
            void badge.offsetWidth; // khởi động lại hiệu ứng
            badge.classList.add('bump');
        });
    }

    // Thêm vào giỏ hàng không cần tải lại trang.
    document.addEventListener('submit', async event => {
        const form = event.target;
        if (!(form instanceof HTMLFormElement) || !form.matches('[data-ajax-cart]')) return;

        event.preventDefault();
        const button = form.querySelector('[type="submit"]');
        button?.classList.add('is-loading');

        try {
            const response = await fetch(form.action, {
                method: 'POST',
                body: new FormData(form),
                headers: { 'X-Requested-With': 'XMLHttpRequest' }
            });
            if (response.status === 401) {
                // Chưa đăng nhập → sang trang đăng nhập, xong quay lại đúng trang đang xem.
                const back = location.pathname + location.search;
                location.href = `/Account/Login?reason=cart&returnUrl=${encodeURIComponent(back)}`;
                return;
            }
            if (response.status === 403) {
                showToast('Chỉ tài khoản khách hàng mới đặt món online được.', 'warning');
                return;
            }
            if (!response.ok) throw new Error(`HTTP ${response.status}`);
            const data = await response.json();
            showToast(data.message, data.success ? 'success' : 'danger');
            if (data.success) updateCartBadge(data.count);
        } catch {
            // Lỗi mạng/phiên → gửi form theo cách truyền thống.
            form.removeAttribute('data-ajax-cart');
            form.submit();
        } finally {
            button?.classList.remove('is-loading');
        }
    });

    // Chống bấm "Đặt hàng" nhiều lần tạo đơn trùng.
    document.addEventListener('submit', event => {
        const form = event.target;
        if (!(form instanceof HTMLFormElement) || !form.matches('[data-submit-once]')) return;
        if (form.dataset.submitting) {
            event.preventDefault();
            return;
        }
        form.dataset.submitting = 'true';
        form.querySelector('[type="submit"]')?.classList.add('is-loading');
    });

    // Khi người dùng bấm "Quay lại" (trang lấy từ bộ nhớ đệm) → mở khóa form.
    window.addEventListener('pageshow', event => {
        if (!event.persisted) return;
        document.querySelectorAll('form[data-submitting]').forEach(form => {
            delete form.dataset.submitting;
            form.querySelector('.is-loading')?.classList.remove('is-loading');
        });
    });

    // Nút tăng/giảm số lượng ở trang chi tiết món.
    document.querySelectorAll('[data-qty]').forEach(group => {
        const input = group.querySelector('input');
        if (!input) return;
        const clamp = value => Math.min(Number(input.max) || 50, Math.max(Number(input.min) || 1, value));
        group.querySelectorAll('[data-step]').forEach(btn => btn.addEventListener('click', () => {
            input.value = clamp((parseInt(input.value, 10) || 1) + Number(btn.dataset.step));
        }));
        input.addEventListener('change', () => { input.value = clamp(parseInt(input.value, 10) || 1); });
    });

    // Sao chép mã đơn hàng.
    document.querySelectorAll('[data-copy]').forEach(btn => btn.addEventListener('click', async () => {
        try {
            await navigator.clipboard.writeText(btn.dataset.copy);
            showToast(`Đã sao chép mã đơn ${btn.dataset.copy}`);
        } catch {
            showToast('Trình duyệt không cho phép sao chép, vui lòng ghi lại mã đơn.', 'warning');
        }
    }));

    // Hỏi xác nhận trước thao tác quan trọng (xóa, hủy đơn...). Bắt ở pha capture để chạy trước mọi xử lý submit khác.
    document.addEventListener('submit', event => {
        const form = event.target;
        if (!(form instanceof HTMLFormElement) || !form.dataset.confirm) return;
        if (!confirm(form.dataset.confirm)) {
            event.preventDefault();
            event.stopImmediatePropagation();
        }
    }, true);

    // -----------------------------------------------------------------------
    // Thông báo đơn hàng thời gian thực (SignalR).
    // - Nhân viên/Admin: nhận mọi đơn mới / đổi trạng thái, có chuông báo đơn mới.
    // - Khách: chỉ nhận thay đổi của các đơn đang hiển thị (phần tử có data-watch-order).
    // Vùng [data-live-region] được tải lại tại chỗ, không cần F5.
    const isBackOffice = document.body.hasAttribute('data-backoffice');
    const watchedCodes = () => [...new Set([...document.querySelectorAll('[data-watch-order]')].map(el => el.dataset.watchOrder))];

    let audioCtx = null;
    const unlockAudio = () => { audioCtx ??= new (window.AudioContext || window.webkitAudioContext)(); };
    if (isBackOffice) ['click', 'keydown'].forEach(type => document.addEventListener(type, unlockAudio, { once: true }));

    function chime() {
        if (!audioCtx) return; // Trình duyệt chỉ cho phát âm thanh sau khi người dùng đã tương tác với trang.
        [880, 1320].forEach((freq, i) => {
            const osc = audioCtx.createOscillator();
            const gain = audioCtx.createGain();
            const start = audioCtx.currentTime + i * 0.18;
            osc.frequency.value = freq;
            gain.gain.setValueAtTime(0.25, start);
            gain.gain.exponentialRampToValueAtTime(0.001, start + 0.35);
            osc.connect(gain).connect(audioCtx.destination);
            osc.start(start);
            osc.stop(start + 0.4);
        });
    }

    let refreshTimer = null;
    function scheduleRefresh() {
        clearTimeout(refreshTimer);
        refreshTimer = setTimeout(refreshLiveRegions, 400); // Gộp nhiều sự kiện liên tiếp thành 1 lần tải.
    }

    async function refreshLiveRegions() {
        const regions = [...document.querySelectorAll('[data-live-region][id]')];
        if (regions.length === 0) return;
        const active = document.activeElement;
        if (active && regions.some(r => r.contains(active)) && active.matches('input, textarea, select')) {
            active.addEventListener('blur', scheduleRefresh, { once: true }); // Đang gõ → đợi gõ xong mới cập nhật.
            return;
        }
        try {
            const response = await fetch(location.href, { headers: { 'X-Live-Refresh': '1' } });
            if (!response.ok || response.redirected) return;
            const doc = new DOMParser().parseFromString(await response.text(), 'text/html');
            regions.forEach(region => {
                const fresh = doc.getElementById(region.id);
                if (fresh) region.replaceWith(fresh);
            });
        } catch { /* Mất mạng tạm thời: bỏ qua, lần thông báo sau sẽ cập nhật. */ }
    }

    let newOrderCount = 0;
    const baseTitle = document.title;
    document.addEventListener('visibilitychange', () => {
        if (document.visibilityState === 'visible') { newOrderCount = 0; document.title = baseTitle; }
    });

    function handleOrderChanged(e) {
        const isNew = e.status === 'Chờ xác nhận';
        if (isBackOffice) {
            if (isNew) {
                showToast(`🔔 Có đơn mới ${e.orderCode} vừa được đặt!`, 'warning');
                chime();
                if (document.visibilityState !== 'visible') document.title = `(${++newOrderCount}) Đơn mới · ${baseTitle}`;
            } else {
                showToast(`Đơn ${e.orderCode} → ${e.status}`, e.status === 'Đã hủy' ? 'danger' : 'success');
            }
        } else if (!isNew) {
            showToast(`Đơn ${e.orderCode} của bạn: ${e.status}`, e.status === 'Đã hủy' ? 'danger' : 'success');
        }
        scheduleRefresh();
    }

    if (window.signalR && (isBackOffice || watchedCodes().length > 0)) {
        const connection = new signalR.HubConnectionBuilder()
            .withUrl('/hubs/orders')
            .withAutomaticReconnect()
            .configureLogging(signalR.LogLevel.Warning)
            .build();
        const subscribe = () => {
            const codes = watchedCodes();
            return codes.length ? connection.invoke('WatchOrders', codes) : Promise.resolve();
        };
        connection.on('orderChanged', handleOrderChanged);
        connection.onreconnected(() => { subscribe(); scheduleRefresh(); });
        connection.start().then(subscribe).catch(() => { /* Không kết nối được: trang vẫn dùng bình thường. */ });
    }
})();

// ---------------------------------------------------------------------------
// Giới hạn ký tự ngay khi gõ/dán: ô số điện thoại chỉ nhận chữ số (tối đa 10, bắt đầu bằng 0),
// ô họ tên chỉ nhận chữ cái, khoảng trắng và dấu . ' -
(function () {
    function filterInput(input, cleaner) {
        input.addEventListener('input', function () {
            const cleaned = cleaner(input.value);
            if (cleaned !== input.value) {
                const pos = input.selectionStart - (input.value.length - cleaned.length);
                input.value = cleaned;
                try { input.setSelectionRange(Math.max(pos, 0), Math.max(pos, 0)); } catch (e) { /* type=tel không hỗ trợ ở vài trình duyệt */ }
            }
            input.setCustomValidity('');
        });
    }

    document.querySelectorAll('input[data-digits-only]').forEach(function (input) {
        const max = parseInt(input.getAttribute('maxlength') || '10', 10);
        filterInput(input, function (v) { return v.replace(/\D/g, '').slice(0, max); });
        input.addEventListener('invalid', function () {
            if (input.value && !/^0\d{9}$/.test(input.value)) {
                input.setCustomValidity('Số điện thoại phải gồm đúng 10 chữ số và bắt đầu bằng số 0 (VD: 0912345678).');
            }
        });
    });

    document.querySelectorAll('input[data-name-only]').forEach(function (input) {
        filterInput(input, function (v) { return v.replace(/[^\p{L}\p{M}\s.'\-]/gu, ''); });
    });
})();

// ---------------------------------------------------------------------------
// Xem trước ảnh món ngay khi Admin chọn file (trước khi bấm Lưu).
(function () {
    'use strict';
    document.querySelectorAll('input[data-image-input]').forEach(function (input) {
        const box = input.closest('form')?.querySelector('[data-image-preview]');
        const img = box?.querySelector('img');
        if (!box || !img) return;
        input.addEventListener('change', function () {
            const file = input.files && input.files[0];
            if (!file) return;
            if (file.size > 2 * 1024 * 1024) {
                alert('Ảnh tối đa 2 MB. Vui lòng chọn ảnh nhỏ hơn.');
                input.value = '';
                return;
            }
            img.src = URL.createObjectURL(file);
            img.hidden = false;
            box.classList.remove('is-empty');
        });
    });
})();
