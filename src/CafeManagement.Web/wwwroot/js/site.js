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

    // Tự động cập nhật trạng thái đơn đang xử lý (không làm phiền khi người dùng đang gõ).
    const autoRefresh = document.querySelector('[data-auto-refresh]');
    if (autoRefresh) {
        const seconds = Number(autoRefresh.dataset.autoRefresh) || 20;
        setInterval(() => {
            const typing = document.activeElement instanceof HTMLInputElement;
            if (document.visibilityState === 'visible' && !typing) window.location.reload();
        }, seconds * 1000);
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
