// ArchitectUI Sidebar Toggle (Desktop collapse + Mobile drawer)
(function () {
    const toggleBtn = document.getElementById('sidebarToggleBtn');
    const backdrop = document.getElementById('sidebarBackdrop');
    const STORAGE_KEY = 'arch_sidebar_collapsed';

    function isDesktop() {
        return window.innerWidth >= 992;
    }

    // Restore desktop preference
    if (isDesktop() && localStorage.getItem(STORAGE_KEY) === 'true') {
        document.body.classList.add('sidebar-collapsed');
    }

    if (toggleBtn) {
        toggleBtn.addEventListener('click', function () {
            if (isDesktop()) {
                const collapsed = document.body.classList.toggle('sidebar-collapsed');
                localStorage.setItem(STORAGE_KEY, collapsed ? 'true' : 'false');
            } else {
                document.body.classList.toggle('sidebar-mobile-open');
            }
        });
    }

    if (backdrop) {
        backdrop.addEventListener('click', function () {
            document.body.classList.remove('sidebar-mobile-open');
        });
    }

    window.addEventListener('resize', function () {
        if (isDesktop()) {
            document.body.classList.remove('sidebar-mobile-open');
        }
    });
})();
