(function () {
    'use strict';

    // Mirrors Shopping.Web.Helpers.Icons.Render's output for the handful of icons that get
    // swapped client-side (server-rendered markup covers everything else).
    var ICONS = {
        moon: '<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="icon" aria-hidden="true"><path d="M21 12.79A9 9 0 1 1 11.21 3 7 7 0 0 0 21 12.79z"></path></svg>',
        sun: '<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="icon" aria-hidden="true"><circle cx="12" cy="12" r="5"></circle><line x1="12" y1="1" x2="12" y2="3"></line><line x1="12" y1="21" x2="12" y2="23"></line><line x1="4.22" y1="4.22" x2="5.64" y2="5.64"></line><line x1="18.36" y1="18.36" x2="19.78" y2="19.78"></line><line x1="1" y1="12" x2="3" y2="12"></line><line x1="21" y1="12" x2="23" y2="12"></line><line x1="4.22" y1="19.78" x2="5.64" y2="18.36"></line><line x1="18.36" y1="5.64" x2="19.78" y2="4.22"></line></svg>',
        check: '<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="icon" aria-hidden="true"><polyline points="20 6 9 17 4 12"></polyline></svg>',
        heart: '<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="icon" aria-hidden="true"><path d="M20.84 4.61a5.5 5.5 0 0 0-7.78 0L12 5.67l-1.06-1.06a5.5 5.5 0 0 0-7.78 7.78l1.06 1.06L12 21.23l7.78-7.78 1.06-1.06a5.5 5.5 0 0 0 0-7.78z"></path></svg>',
        heartFill: '<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="icon" aria-hidden="true"><path fill="currentColor" d="M20.84 4.61a5.5 5.5 0 0 0-7.78 0L12 5.67l-1.06-1.06a5.5 5.5 0 0 0-7.78 7.78l1.06 1.06L12 21.23l7.78-7.78 1.06-1.06a5.5 5.5 0 0 0 0-7.78z"></path></svg>'
    };

    function getAntiforgeryToken() {
        var meta = document.querySelector('meta[name="request-verification-token"]');
        return meta ? meta.getAttribute('content') : null;
    }

    // Page handlers here bind simple parameters straight from form fields, so a plain
    // form-encoded POST (not JSON) keeps the [BindProperty]-free handler signatures simple.
    function postForm(url, data) {
        return $.ajax({
            url: url,
            method: 'POST',
            data: data,
            headers: { 'RequestVerificationToken': getAntiforgeryToken() }
        });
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
        var toast = new bootstrap.Toast($toast[0], { delay: 3000 });
        toast.show();
        $toast.on('hidden.bs.toast', function () { $toast.remove(); });
    }

    function updateCartBadge() {
        $.getJSON('/api/cart-count', function (data) {
            var $badge = $('#cart-badge');
            if (data.count > 0) {
                $badge.text(data.count).removeClass('d-none');
            } else {
                $badge.addClass('d-none');
            }
        });
    }

    function redirectToLogin() {
        window.location.href = '/Account/Login?returnUrl=' + encodeURIComponent(window.location.pathname + window.location.search);
    }

    function formatCurrency(amount) {
        return amount.toLocaleString('en-IN', { style: 'currency', currency: 'INR' });
    }

    // ---------------- Theme toggle ----------------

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

    // ---------------- Product grid ----------------

    function initProductFilters() {
        var $grid = $('#product-grid');
        if ($grid.length === 0) {
            return;
        }

        $(document).on('click', '.filter-chip', function () {
            var $chip = $(this);
            $chip.siblings('.filter-chip').removeClass('active');
            $chip.addClass('active');

            var category = $chip.data('category');
            $grid.children('.col').each(function () {
                var $col = $(this);
                var matches = category === 'all' || ($col.data('categories') || '').split('|').indexOf(category) !== -1;
                $col.toggle(matches);
            });
        });

        $('#sort-select').on('change', function () {
            var sortBy = $(this).val();
            var $cols = $grid.children('.col').get();

            $cols.sort(function (a, b) {
                var priceA = parseFloat($(a).data('price'));
                var priceB = parseFloat($(b).data('price'));
                var nameA = ($(a).data('name') || '').toString();
                var nameB = ($(b).data('name') || '').toString();

                switch (sortBy) {
                    case 'price-asc': return priceA - priceB;
                    case 'price-desc': return priceB - priceA;
                    case 'name-asc': return nameA.localeCompare(nameB);
                    default: return 0;
                }
            });

            $.each($cols, function (_, el) {
                $grid.append(el);
            });
        });
    }

    // ---------------- Add to cart ----------------

    function initAddToCart() {
        $(document).on('click', '.add-to-cart-btn', function () {
            var $btn = $(this);
            var productId = $btn.data('product-id');
            var productName = $btn.data('product-name');
            var price = $btn.data('product-price');
            var originalHtml = $btn.html();

            $btn.prop('disabled', true).html('<span class="spinner-border spinner-border-sm" aria-hidden="true"></span>');

            postForm(window.location.pathname + '?handler=AddToCart', {
                productId: productId,
                productName: productName,
                price: price
            }).done(function (data) {
                showToast(productName + ' added to cart.');
                var $badge = $('#cart-badge');
                $badge.text(data.count).removeClass('d-none');

                $btn.addClass('is-added').html(ICONS.check + ' Added');
                setTimeout(function () {
                    $btn.removeClass('is-added').html(originalHtml).prop('disabled', false);
                }, 1200);
            }).fail(function (xhr) {
                if (xhr.status === 401) {
                    redirectToLogin();
                } else {
                    showToast('Could not add item to cart.', 'danger');
                }
                $btn.html(originalHtml).prop('disabled', false);
            });
        });
    }

    // ---------------- Wishlist toggle (product detail page) ----------------

    function initWishlistToggle() {
        $(document).on('click', '.wishlist-toggle-btn', function () {
            var $btn = $(this);
            var productId = $btn.data('product-id');
            var productName = $btn.data('product-name');
            var price = $btn.data('product-price');

            $btn.prop('disabled', true);

            postForm(window.location.pathname + '?handler=ToggleWishlist', {
                productId: productId,
                productName: productName,
                price: price
            }).done(function (data) {
                $btn.toggleClass('active', data.inWishlist);
                $btn.find('.wishlist-icon').html(data.inWishlist ? ICONS.heartFill : ICONS.heart);
                $btn.attr('title', data.inWishlist ? 'Remove from wishlist' : 'Add to wishlist');
                showToast(data.inWishlist ? 'Added to wishlist.' : 'Removed from wishlist.');
            }).fail(function (xhr) {
                if (xhr.status === 401) {
                    redirectToLogin();
                } else {
                    showToast('Could not update wishlist.', 'danger');
                }
            }).always(function () {
                $btn.prop('disabled', false);
            });
        });
    }

    // ---------------- Cart page ----------------

    function recalculateCartUi() {
        var total = 0;
        var count = 0;

        $('#cart-table tbody tr').each(function () {
            var $row = $(this);
            var price = parseFloat($row.data('price'));
            var qty = parseInt($row.find('.cart-qty-input').val(), 10) || 0;
            var subtotal = price * qty;
            $row.find('.cart-item-subtotal').text(formatCurrency(subtotal));
            total += subtotal;
            count += qty;
        });

        $('#cart-total').text(formatCurrency(total));

        var $badge = $('#cart-badge');
        if (count > 0) {
            $badge.text(count).removeClass('d-none');
        } else {
            $badge.addClass('d-none');
        }

        if (count === 0) {
            $('#cart-content').fadeOut(150, function () {
                $('#cart-empty').removeClass('d-none').addClass('fade-in');
            });
        }
    }

    function initCartPage() {
        var $table = $('#cart-table');
        if ($table.length === 0) {
            return;
        }

        $(document).on('click', '.cart-qty-btn', function () {
            var $row = $(this).closest('tr');
            var $input = $row.find('.cart-qty-input');
            var delta = parseInt($(this).data('delta'), 10);
            var newQty = Math.max(0, (parseInt($input.val(), 10) || 0) + delta);
            $input.val(newQty).trigger('change');
        });

        $(document).on('change', '.cart-qty-input', function () {
            var $row = $(this).closest('tr');
            var productId = $row.data('product-id');
            var quantity = Math.max(0, parseInt($(this).val(), 10) || 0);

            if (quantity === 0) {
                removeRow($row, productId);
                return;
            }

            recalculateCartUi();

            postForm('/Cart/Index?handler=UpdateQuantity', {
                productId: productId,
                quantity: quantity
            }).fail(function () {
                showToast('Could not update quantity.', 'danger');
            });
        });

        $(document).on('click', '.cart-remove-btn', function () {
            var $row = $(this).closest('tr');
            var productId = $row.data('product-id');
            removeRow($row, productId);
        });

        function removeRow($row, productId) {
            $row.addClass('removing');

            postForm('/Cart/Index?handler=Remove', { productId: productId })
                .done(function () {
                    setTimeout(function () {
                        $row.remove();
                        recalculateCartUi();
                    }, 200);
                })
                .fail(function () {
                    $row.removeClass('removing');
                    showToast('Could not remove item.', 'danger');
                });
        }
    }

    $(function () {
        initThemeToggle();
        updateCartBadge();
        initAddToCart();
        initProductFilters();
        initWishlistToggle();
        initCartPage();
    });
})();
