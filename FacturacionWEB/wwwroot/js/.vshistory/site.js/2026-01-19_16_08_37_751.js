document.addEventListener('DOMContentLoaded', function () {
    const menuToggle = document.getElementById('menuToggle');
    const sidebar = document.getElementById('sidebar');
    const mainContent = document.getElementById('mainContent');
    const overlay = document.createElement('div');
    overlay.className = 'overlay';
    document.body.appendChild(overlay);

    let isSidebarOpen = false;

    // Función para abrir/cerrar sidebar
    function toggleSidebar() {
        isSidebarOpen = !isSidebarOpen;

        if (isSidebarOpen) {
            // Abrir sidebar
            sidebar.classList.add('sidebar-open');
            mainContent.classList.add('main-sidebar-open');
            overlay.classList.add('overlay-open');
        } else {
            // Cerrar sidebar
            sidebar.classList.remove('sidebar-open');
            mainContent.classList.remove('main-sidebar-open');
            overlay.classList.remove('overlay-open');
        }
    }

    // Evento para el botón del menú
    if (menuToggle) {
        menuToggle.addEventListener('click', toggleSidebar);
    }

    // Cerrar sidebar al hacer clic en overlay (solo móvil)
    overlay.addEventListener('click', function () {
        if (isSidebarOpen && window.innerWidth <= 768) {
            toggleSidebar();
        }
    });

    // Cerrar sidebar al hacer clic en enlace (solo móvil)
    const sidebarLinks = document.querySelectorAll('.sidebar a');
    sidebarLinks.forEach(link => {
        link.addEventListener('click', function () {
            if (isSidebarOpen && window.innerWidth <= 768) {
                toggleSidebar();
            }
        });
    });

    // Marcar item activo en sidebar
    const currentPath = window.location.pathname;
    sidebarLinks.forEach(link => {
        link.classList.remove('selected');

        const linkPath = link.getAttribute('href');
        if ((linkPath === currentPath) ||
            (currentPath === '/' && linkPath === '/')) {
            link.classList.add('selected');
        }
    });

    // Cerrar sidebar al redimensionar a desktop si estaba abierta en móvil
    window.addEventListener('resize', function () {
        if (window.innerWidth > 768 && isSidebarOpen) {
            toggleSidebar();
        }
    });
});