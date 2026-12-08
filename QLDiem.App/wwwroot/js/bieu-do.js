// Tooltip cho biểu đồ và ẩn nhãn không vừa khối.
(function () {
    'use strict';

    var tip = null;

    function layTip() {
        if (!tip) {
            tip = document.createElement('div');
            tip.className = 'bd-tip';
            tip.setAttribute('role', 'tooltip');
            document.body.appendChild(tip);
        }
        return tip;
    }

    function hien(el, x, y) {
        var t = layTip();
        t.innerHTML = '';
        var tieuDe = document.createElement('div');
        tieuDe.className = 'bd-tip-tieu-de';
        tieuDe.textContent = el.getAttribute('data-tieu-de');
        var noiDung = document.createElement('div');
        noiDung.textContent = el.getAttribute('data-noi-dung');
        t.appendChild(tieuDe);
        t.appendChild(noiDung);
        t.classList.add('hien');
        datViTri(x, y);
        el.classList.add('dang-chon');
    }

    function datViTri(x, y) {
        var t = layTip();
        var rong = t.offsetWidth, cao = t.offsetHeight;
        var left = x + 14, top = y - cao - 12;
        if (left + rong > window.innerWidth - 8) left = x - rong - 14;
        if (top < 8) top = y + 18;
        t.style.left = left + 'px';
        t.style.top = top + 'px';
    }

    function an(el) {
        if (tip) tip.classList.remove('hien');
        if (el) el.classList.remove('dang-chon');
    }

    document.addEventListener('mouseover', function (e) {
        var el = e.target.closest && e.target.closest('[data-tieu-de]');
        if (el) hien(el, e.clientX, e.clientY);
    });
    document.addEventListener('mousemove', function (e) {
        if (tip && tip.classList.contains('hien') && e.target.closest('[data-tieu-de]')) {
            datViTri(e.clientX, e.clientY);
        }
    });
    document.addEventListener('mouseout', function (e) {
        var el = e.target.closest && e.target.closest('[data-tieu-de]');
        if (el && !el.contains(e.relatedTarget)) an(el);
    });
    document.addEventListener('focusin', function (e) {
        var el = e.target.closest && e.target.closest('[data-tieu-de]');
        if (!el) return;
        var r = el.getBoundingClientRect();
        hien(el, r.left + r.width / 2, r.top);
    });
    document.addEventListener('focusout', function (e) {
        var el = e.target.closest && e.target.closest('[data-tieu-de]');
        if (el) an(el);
    });

    // Nhãn trong khối chỉ hiện khi vừa khít, không bao giờ bị cắt chữ.
    function canNhan() {
        document.querySelectorAll('.bd-khoi > span').forEach(function (s) {
            s.style.visibility = 'visible';
            if (s.scrollWidth + 12 > s.parentElement.clientWidth) s.style.visibility = 'hidden';
        });
    }

    var hen;
    window.addEventListener('resize', function () {
        clearTimeout(hen);
        hen = setTimeout(canNhan, 100);
    });
    document.addEventListener('DOMContentLoaded', canNhan);
})();
