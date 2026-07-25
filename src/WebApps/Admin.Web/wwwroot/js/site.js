(function () {
    'use strict';

    // Mirrors Admin.Web.Helpers.Icons.Render's output for the handful of icons that get
    // swapped client-side (server-rendered markup covers everything else).
    var ICONS = {
        moon: '<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="icon" aria-hidden="true"><path d="M21 12.79A9 9 0 1 1 11.21 3 7 7 0 0 0 21 12.79z"></path></svg>',
        sun: '<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="icon" aria-hidden="true"><circle cx="12" cy="12" r="5"></circle><line x1="12" y1="1" x2="12" y2="3"></line><line x1="12" y1="21" x2="12" y2="23"></line><line x1="4.22" y1="4.22" x2="5.64" y2="5.64"></line><line x1="18.36" y1="18.36" x2="19.78" y2="19.78"></line><line x1="1" y1="12" x2="3" y2="12"></line><line x1="21" y1="12" x2="23" y2="12"></line><line x1="4.22" y1="19.78" x2="5.64" y2="18.36"></line><line x1="18.36" y1="5.64" x2="19.78" y2="4.22"></line></svg>'
    };

    function getAntiforgeryToken() {
        var meta = document.querySelector('meta[name="request-verification-token"]');
        return meta ? meta.getAttribute('content') : null;
    }

    function showToast(message, type) {
        type = type || 'success';
        var id = 'toast-' + Date.now();
        var $toast = $(
            '<div id="' + id + '" class="toast align-items-center text-bg-' + type + ' border-0" role="alert" aria-live="assertive" aria-atomic="true">' +
                '<div class="d-flex">' +
                    '<div class="toast-body"></div>' +
                    '<button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button>' +
                '</div>' +
            '</div>');
        $toast.find('.toast-body').text(message);
        $('#toast-container').append($toast);
        var toast = new bootstrap.Toast($toast[0], { delay: 3500 });
        toast.show();
        $toast.on('hidden.bs.toast', function () { $toast.remove(); });
    }

    function initThemeToggle() {
        var $icon = $('#theme-toggle-icon');

        function syncIcon() {
            var current = document.documentElement.getAttribute('data-bs-theme');
            $icon.html(current === 'dark' ? ICONS.sun : ICONS.moon);
        }

        syncIcon();

        $('#theme-toggle').on('click', function () {
            var current = document.documentElement.getAttribute('data-bs-theme');
            var next = current === 'dark' ? 'light' : 'dark';
            document.documentElement.setAttribute('data-bs-theme', next);
            localStorage.setItem('theme', next);
            syncIcon();
        });
    }

    function initDeleteConfirm() {
        $(document).on('submit', 'form[data-confirm]', function (e) {
            var message = $(this).data('confirm');
            if (!window.confirm(message)) {
                e.preventDefault();
            }
        });
    }

    // ---------------- AJAX delete (admin tables) ----------------
    // Buttons with class="ajax-delete-btn" inside a <tr data-id="..."> post to the current
    // page's "Delete" handler and fade the row out on success, instead of a full navigation —
    // this is what makes the admin tables feel like an app rather than a stack of static forms.
    function initAjaxDelete() {
        $(document).on('click', '.ajax-delete-btn', function () {
            var $btn = $(this);
            var $row = $btn.closest('tr');
            var id = $row.data('id');
            var message = $btn.data('confirm') || 'Are you sure you want to delete this?';

            if (!window.confirm(message)) {
                return;
            }

            $btn.prop('disabled', true);

            $.ajax({
                url: window.location.pathname + '?handler=Delete&id=' + encodeURIComponent(id),
                method: 'POST',
                headers: { 'RequestVerificationToken': getAntiforgeryToken() }
            }).done(function (result) {
                if (result && result.success === false) {
                    showToast(result.message || 'Could not delete.', 'danger');
                    $btn.prop('disabled', false);
                    return;
                }
                $row.fadeOut(200, function () { $row.remove(); });
                showToast('Deleted successfully.');
            }).fail(function (xhr) {
                var message = 'Could not delete.';
                try {
                    var body = JSON.parse(xhr.responseText);
                    if (body && body.message) {
                        message = body.message;
                    }
                } catch (e) { /* non-JSON error body, keep generic message */ }
                showToast(message, 'danger');
                $btn.prop('disabled', false);
            });
        });
    }

    // ---------------- Orders: dynamic status transitions ----------------
    // Mirrors Admin.Web.Pages.Orders.IndexModel.StatusBadgeClass/NextActions server-side —
    // duplicated here so a status change updates the row in place instead of a full reload.
    var ORDER_BADGE_CLASS = {
        Pending: 'text-bg-warning',
        Paid: 'text-bg-info',
        Shipped: 'text-bg-primary',
        Completed: 'text-bg-success',
        Cancelled: 'text-bg-danger'
    };

    var ORDER_NEXT_ACTIONS = {
        Pending: [{ status: 'Paid', label: 'Confirm payment' }, { status: 'Cancelled', label: 'Cancel' }],
        Paid: [{ status: 'Shipped', label: 'Mark shipped' }, { status: 'Cancelled', label: 'Cancel' }],
        Shipped: [{ status: 'Completed', label: 'Mark completed' }, { status: 'Cancelled', label: 'Cancel' }]
    };

    function renderOrderActions(status) {
        var actions = ORDER_NEXT_ACTIONS[status] || [];
        return actions.map(function (a) {
            var btnClass = a.status === 'Cancelled' ? 'btn-outline-danger' : 'btn-outline-primary';
            return '<button type="button" class="btn btn-sm ' + btnClass + ' order-status-btn" data-status="' + a.status + '">' + a.label + '</button>';
        }).join(' ');
    }

    function initOrderStatusButtons() {
        $(document).on('click', '.order-status-btn', function () {
            var $btn = $(this);
            var $row = $btn.closest('tr');
            var id = $row.data('id');
            var newStatus = $btn.data('status');
            var verb = newStatus === 'Cancelled' ? 'cancel this order' : 'mark this order as ' + newStatus.toLowerCase();

            if (!window.confirm('Are you sure you want to ' + verb + '?')) {
                return;
            }

            $row.find('.order-status-btn').prop('disabled', true);

            $.ajax({
                url: window.location.pathname + '?handler=UpdateStatus',
                method: 'POST',
                data: { id: id, status: newStatus },
                headers: { 'RequestVerificationToken': getAntiforgeryToken() }
            }).done(function (result) {
                if (!result || result.success === false) {
                    showToast((result && result.message) || 'Could not update order.', 'danger');
                    $row.find('.order-status-btn').prop('disabled', false);
                    return;
                }

                $row.data('status', result.status);
                $row.find('.order-status-cell').html('<span class="badge ' + (ORDER_BADGE_CLASS[result.status] || 'text-bg-secondary') + '">' + result.status + '</span>');
                $row.find('.order-actions-cell').html(renderOrderActions(result.status));
                showToast('Order updated to ' + result.status + '.');
            }).fail(function (xhr) {
                var message = 'Could not update order.';
                try {
                    var body = JSON.parse(xhr.responseText);
                    if (body && body.message) {
                        message = body.message;
                    }
                } catch (e) { /* non-JSON error body, keep generic message */ }
                showToast(message, 'danger');
                $row.find('.order-status-btn').prop('disabled', false);
            });
        });
    }

    $(function () {
        initThemeToggle();
        initDeleteConfirm();
        initAjaxDelete();
        initOrderStatusButtons();
    });
})();
