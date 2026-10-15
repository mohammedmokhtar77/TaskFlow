// TaskFlow shared UI behaviour: mobile sidebar drawer + placeholder form guard.
(function () {
    'use strict';

    var DESKTOP_QUERY = window.matchMedia('(min-width: 992px)');
    var body = document.body;
    var sidebar = document.getElementById('tf-sidebar');
    var toggles = document.querySelectorAll('[data-tf-sidebar-toggle]');
    var lastFocused = null;

    function isOpen() {
        return body.classList.contains('is-sidebar-open');
    }

    function focusableInSidebar() {
        return sidebar
            ? Array.prototype.slice.call(
                  sidebar.querySelectorAll('a[href], button:not([disabled])')
              )
            : [];
    }

    function setExpanded(value) {
        toggles.forEach(function (btn) {
            btn.setAttribute('aria-expanded', String(value));
        });
    }

    function openSidebar() {
        if (!sidebar || isOpen()) return;
        lastFocused = document.activeElement;
        body.classList.add('is-sidebar-open');
        setExpanded(true);

        var items = focusableInSidebar();
        if (items.length) {
            // Wait a frame so the drawer is visible and can receive focus.
            window.requestAnimationFrame(function () { items[0].focus(); });
        }
    }

    function closeSidebar(restoreFocus) {
        if (!isOpen()) return;
        body.classList.remove('is-sidebar-open');
        setExpanded(false);

        if (restoreFocus !== false && lastFocused && typeof lastFocused.focus === 'function') {
            lastFocused.focus();
        }
        lastFocused = null;
    }

    if (sidebar) {
        document.addEventListener('click', function (event) {
            var target = event.target;
            if (!(target instanceof Element)) return;

            if (target.closest('[data-tf-sidebar-toggle]')) {
                isOpen() ? closeSidebar() : openSidebar();
            } else if (target.closest('[data-tf-sidebar-close]')) {
                closeSidebar();
            } else if (isOpen() && target.closest('#tf-sidebar a[href]')) {
                // Navigating: close without stealing focus from the new page.
                closeSidebar(false);
            }
        });

        document.addEventListener('keydown', function (event) {
            if (!isOpen()) return;

            if (event.key === 'Escape') {
                closeSidebar();
                return;
            }

            // Keep Tab focus inside the open drawer.
            if (event.key === 'Tab') {
                var items = focusableInSidebar();
                if (!items.length) return;

                var first = items[0];
                var last = items[items.length - 1];

                if (event.shiftKey && document.activeElement === first) {
                    event.preventDefault();
                    last.focus();
                } else if (!event.shiftKey && document.activeElement === last) {
                    event.preventDefault();
                    first.focus();
                }
            }
        });

        var onBreakpointChange = function (e) {
            if (e.matches) closeSidebar(false);
        };
        if (DESKTOP_QUERY.addEventListener) {
            DESKTOP_QUERY.addEventListener('change', onBreakpointChange);
        } else if (DESKTOP_QUERY.addListener) {
            DESKTOP_QUERY.addListener(onBreakpointChange); // older Safari
        }
    }

    // Placeholder forms (e.g. global search) must not submit or reload the page yet.
    document.querySelectorAll('form[data-tf-placeholder-form]').forEach(function (form) {
        form.addEventListener('submit', function (event) {
            event.preventDefault();
        });
    });
})();
