/**
 * layout.js — EduNex LMS
 * Handles: Sidebar toggle, dropdown menus, toast notifications,
 *          dark mode, active menu detection, keyboard shortcuts.
 *
 * Namespace : EduNex
 * Version   : 1.0.0
 * Author    : Group 4
 * Requires  : Bootstrap 5, Bootstrap Icons, modern browser (ES6+)
 */

const EduNex = (() => {
    'use strict';

    /* ============================================================
       PRIVATE STATE
       ============================================================ */
    let _sidebarOpen = false;   // used only on mobile
    let _sidebarCollapsed = false;  // used on desktop
    let _darkMode = false;

    /* ============================================================
       DOM REFERENCES  (cached after DOMContentLoaded)
       ============================================================ */
    let dom = {};

    function cacheDOM() {
        dom.html = document.documentElement;
        dom.sidebar = document.getElementById('appSidebar');
        dom.mainWrapper = document.getElementById('mainWrapper');
        dom.backdrop = document.getElementById('sidebarBackdrop');
        dom.toggleBtn = document.getElementById('sidebarToggleBtn');
        dom.closeBtn = document.getElementById('sidebarCloseBtn');
        dom.darkModeToggle = document.getElementById('darkModeToggle');
        dom.darkModeIcon = document.getElementById('darkModeIcon');
        dom.toastStack = document.getElementById('toastStack');
        dom.notificationBtn = document.getElementById('notificationBtn');
        dom.notificationPanel = document.getElementById('notificationPanel');
        dom.profileMenuBtn = document.getElementById('profileMenuBtn');
        dom.profilePanel = document.getElementById('profilePanel');
        dom.searchInput = document.getElementById('globalSearch');
        dom.markAllRead = document.querySelector('.mark-all-read');
    }

    /* ============================================================
       1. SIDEBAR
       ============================================================ */
    const sidebar = {
        /**
         * Determine if the viewport is mobile (<768 px).
         * On mobile the sidebar behaves as a slide-in drawer.
         * On desktop it collapses to an icon-only rail.
         */
        isMobile() {
            return window.innerWidth < 768;
        },

        /** Toggle sidebar — adapts to mobile / desktop behaviour */
        toggle() {
            if (this.isMobile()) {
                _sidebarOpen ? this.closeMobile() : this.openMobile();
            } else {
                _sidebarCollapsed ? this.expand() : this.collapse();
            }
        },

        /** Desktop: collapse to icon rail */
        collapse() {
            _sidebarCollapsed = true;
            dom.html.classList.add('sidebar-collapsed');
            dom.toggleBtn.setAttribute('aria-expanded', 'false');
            localStorage.setItem('sidebarCollapsed', '1');
        },

        /** Desktop: expand to full width */
        expand() {
            _sidebarCollapsed = false;
            dom.html.classList.remove('sidebar-collapsed');
            dom.toggleBtn.setAttribute('aria-expanded', 'true');
            localStorage.setItem('sidebarCollapsed', '0');
        },

        /** Mobile: slide sidebar in */
        openMobile() {
            _sidebarOpen = true;
            dom.html.classList.add('sidebar-open');
            dom.toggleBtn.setAttribute('aria-expanded', 'true');
            dom.backdrop.addEventListener('click', () => sidebar.closeMobile(), { once: true });
        },

        /** Mobile: slide sidebar out */
        closeMobile() {
            _sidebarOpen = false;
            dom.html.classList.remove('sidebar-open');
            dom.toggleBtn.setAttribute('aria-expanded', 'false');
        },

        /** Restore saved state from localStorage (desktop only) */
        restoreState() {
            if (!this.isMobile() && localStorage.getItem('sidebarCollapsed') === '1') {
                this.collapse();
            }
        },

        /** Bind toggle / close button events */
        init() {
            if (dom.toggleBtn) {
                dom.toggleBtn.addEventListener('click', () => sidebar.toggle());
            }
            if (dom.closeBtn) {
                dom.closeBtn.addEventListener('click', () => sidebar.closeMobile());
            }
            // Close drawer when pressing Escape
            document.addEventListener('keydown', (e) => {
                if (e.key === 'Escape' && _sidebarOpen) sidebar.closeMobile();
            });
            // Re-evaluate on resize (e.g. rotate phone → landscape)
            window.addEventListener('resize', debounce(() => {
                if (!sidebar.isMobile()) {
                    dom.html.classList.remove('sidebar-open');
                    _sidebarOpen = false;
                }
            }, 200));

            this.restoreState();
        }
    };

    /* ============================================================
       2. DROPDOWN MENUS (notification & profile)
       ============================================================ */
    const dropdowns = {
        /**
         * Toggle an individual panel.
         * @param {HTMLElement} btn   - the trigger button
         * @param {HTMLElement} panel - the dropdown panel
         * @param {HTMLElement} group - optional wrapper (.header-action-group)
         */
        toggle(btn, panel, group) {
            const isOpen = panel.classList.contains('open');
            // Close all open dropdowns first
            this.closeAll();
            if (!isOpen) {
                panel.classList.add('open');
                btn.setAttribute('aria-expanded', 'true');
                if (group) group.classList.add('open');
            }
        },

        /** Close every open dropdown */
        closeAll() {
            document.querySelectorAll('.header-dropdown.open').forEach(p => {
                p.classList.remove('open');
            });
            document.querySelectorAll('.header-icon-btn, .user-avatar-btn').forEach(b => {
                b.setAttribute('aria-expanded', 'false');
            });
            document.querySelectorAll('.header-action-group.open').forEach(g => {
                g.classList.remove('open');
            });
        },

        init() {
            // Notification dropdown
            if (dom.notificationBtn && dom.notificationPanel) {
                dom.notificationBtn.addEventListener('click', (e) => {
                    e.stopPropagation();
                    this.toggle(
                        dom.notificationBtn,
                        dom.notificationPanel,
                        dom.notificationBtn.closest('.header-action-group')
                    );
                });
            }

            // Profile dropdown
            if (dom.profileMenuBtn && dom.profilePanel) {
                dom.profileMenuBtn.addEventListener('click', (e) => {
                    e.stopPropagation();
                    this.toggle(
                        dom.profileMenuBtn,
                        dom.profilePanel,
                        dom.profileMenuBtn.closest('.header-action-group')
                    );
                });
            }

            // Click outside → close
            document.addEventListener('click', () => this.closeAll());

            // Keep panels open when clicking inside them
            document.querySelectorAll('.header-dropdown').forEach(panel => {
                panel.addEventListener('click', e => e.stopPropagation());
            });

            // Mark-all-read shortcut
            if (dom.markAllRead) {
                dom.markAllRead.addEventListener('click', () => {
                    document.querySelectorAll('.notification-item.unread')
                        .forEach(item => item.classList.remove('unread'));
                    const dot = dom.notificationBtn.querySelector('.badge-dot');
                    if (dot) dot.remove();
                    toast.show('Đã đánh dấu tất cả thông báo là đã đọc.', 'success', 3000);
                });
            }
        }
    };

    /* ============================================================
       3. ACTIVE MENU HIGHLIGHT
       ============================================================ */
    const activeMenu = {
        /**
         * Walk sidebar links, compare href against current URL,
         * and set the `active` class on the matching item.
         * Falls back to checking pathname segments for sub-routes.
         */
        init() {
            const currentPath = window.location.pathname.toLowerCase();
            document.querySelectorAll('.sidebar-item').forEach(link => {
                const href = (link.getAttribute('href') || '').toLowerCase();
                if (!href || href === '#') return;

                // Exact match, or current path starts with the link's path (for sub-routes)
                const isActive = href === '/'
                    ? currentPath === '/'
                    : currentPath.startsWith(href);

                if (isActive) {
                    link.classList.add('active');
                    link.setAttribute('aria-current', 'page');
                }
            });
        }
    };

    /* ============================================================
       4. TOAST NOTIFICATIONS
       ============================================================ */
    const toast = {
        /**
         * Configuration map for each toast type.
         */
        CONFIG: {
            success: { icon: 'bi-check-circle-fill', title: 'Thành công' },
            warning: { icon: 'bi-exclamation-triangle-fill', title: 'Cảnh báo' },
            error: { icon: 'bi-x-circle-fill', title: 'Lỗi' },
            info: { icon: 'bi-info-circle-fill', title: 'Thông tin' },
        },

        /**
         * Show a toast notification.
         * @param {string} message  - Main message text.
         * @param {string} type     - 'success' | 'warning' | 'error' | 'info'
         * @param {number} duration - Auto-dismiss in ms (default 4500, 0 = sticky)
         */
        show(message, type = 'info', duration = 4500) {
            if (!dom.toastStack) return;

            const cfg = this.CONFIG[type] || this.CONFIG.info;
            const item = document.createElement('div');
            item.className = `toast-item toast-${type}`;
            item.setAttribute('role', 'alert');
            item.setAttribute('aria-live', 'assertive');
            item.innerHTML = `
                <span class="toast-icon" aria-hidden="true">
                    <i class="bi ${cfg.icon}"></i>
                </span>
                <div class="toast-body">
                    <p class="toast-title">${cfg.title}</p>
                    <p class="toast-message">${this._escape(message)}</p>
                </div>
                <button class="toast-close" aria-label="Đóng thông báo" type="button">
                    <i class="bi bi-x" aria-hidden="true"></i>
                </button>
                ${duration > 0 ? `<div class="toast-progress" style="animation-duration:${duration}ms"></div>` : ''}
            `;

            // Close on button click
            item.querySelector('.toast-close').addEventListener('click', () => this.dismiss(item));

            dom.toastStack.prepend(item);

            // Auto-dismiss
            if (duration > 0) {
                setTimeout(() => this.dismiss(item), duration);
            }

            // Limit stack to 5 visible toasts
            const items = dom.toastStack.querySelectorAll('.toast-item:not(.toast-hide)');
            if (items.length > 5) {
                this.dismiss(items[items.length - 1]);
            }
        },

        /** Animate out and remove a toast item. */
        dismiss(item) {
            if (!item || item.classList.contains('toast-hide')) return;
            item.classList.add('toast-hide');
            item.addEventListener('animationend', () => item.remove(), { once: true });
            // Fallback remove
            setTimeout(() => { if (item.parentNode) item.remove(); }, 500);
        },

        /** Simple HTML entity escaping to prevent XSS */
        _escape(str) {
            return String(str)
                .replace(/&/g, '&amp;')
                .replace(/</g, '&lt;')
                .replace(/>/g, '&gt;')
                .replace(/"/g, '&quot;');
        }
    };

    /* ============================================================
       5. DARK MODE
       ============================================================ */
    const darkMode = {
        init() {
            // Restore preference from localStorage
            const saved = localStorage.getItem('darkMode');
            if (saved === 'true' || (!saved && window.matchMedia('(prefers-color-scheme: dark)').matches)) {
                this.enable(false); // silent — no toast on load
            }

            if (dom.darkModeToggle) {
                dom.darkModeToggle.addEventListener('click', () => {
                    _darkMode ? this.disable() : this.enable();
                });
            }
        },

        enable(notify = true) {
            _darkMode = true;
            dom.html.setAttribute('data-theme', 'dark');
            if (dom.darkModeIcon) {
                dom.darkModeIcon.className = 'bi bi-sun-fill';
            }
            if (dom.darkModeToggle) {
                dom.darkModeToggle.setAttribute('aria-label', 'Chuyển chế độ sáng');
                dom.darkModeToggle.setAttribute('title', 'Chế độ sáng');
            }
            localStorage.setItem('darkMode', 'true');
            if (notify) toast.show('Chế độ tối đã bật.', 'info', 2500);
        },

        disable() {
            _darkMode = false;
            dom.html.setAttribute('data-theme', 'light');
            if (dom.darkModeIcon) {
                dom.darkModeIcon.className = 'bi bi-moon-stars';
            }
            if (dom.darkModeToggle) {
                dom.darkModeToggle.setAttribute('aria-label', 'Chuyển chế độ tối');
                dom.darkModeToggle.setAttribute('title', 'Chế độ tối');
            }
            localStorage.setItem('darkMode', 'false');
            toast.show('Chế độ sáng đã bật.', 'info', 2500);
        }
    };

    /* ============================================================
       6. KEYBOARD SHORTCUTS
       ============================================================ */
    const keyboard = {
        init() {
            document.addEventListener('keydown', (e) => {
                // Ctrl+K / Cmd+K → focus search
                if ((e.ctrlKey || e.metaKey) && e.key === 'k') {
                    e.preventDefault();
                    if (dom.searchInput) dom.searchInput.focus();
                }
                // Ctrl+B → toggle sidebar
                if ((e.ctrlKey || e.metaKey) && e.key === 'b') {
                    e.preventDefault();
                    sidebar.toggle();
                }
            });
        }
    };

    /* ============================================================
       7. UTILITY: DEBOUNCE
       ============================================================ */
    function debounce(fn, delay) {
        let timer;
        return (...args) => {
            clearTimeout(timer);
            timer = setTimeout(() => fn.apply(this, args), delay);
        };
    }

    /* ============================================================
       8. INIT  — called on DOMContentLoaded
       ============================================================ */
    function init() {
        cacheDOM();
        sidebar.init();
        dropdowns.init();
        activeMenu.init();
        darkMode.init();
        keyboard.init();

        // Demo toasts on first load (remove in production)
        if (sessionStorage.getItem('layoutDemoShown') !== '1') {
            setTimeout(() => {
                toast.show('Chào mừng đến với EduNex LMS! 🎉', 'success', 5000);
                sessionStorage.setItem('layoutDemoShown', '1');
            }, 800);
        }
    }

    document.addEventListener('DOMContentLoaded', init);

    /* ============================================================
       PUBLIC API
       ============================================================ */
    return {
        toast,
        sidebar,
        darkMode,
    };
})();
