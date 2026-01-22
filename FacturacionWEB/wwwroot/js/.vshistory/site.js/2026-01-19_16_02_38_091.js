document.addEventListener('DOMContentLoaded', function () {
    const menuToggle = document.getElementById('menuToggle');
    const menuIcon = document.getElementById('menuIcon');
    const sidebar = document.getElementById('sidebar');
    const mainContent = document.getElementById('mainContent');
    const overlay = document.getElementById('overlay');

    let isMenuOpen = false;

    // Función para abrir/cerrar menú
    function toggleMenu() {
        isMenuOpen = !isMenuOpen;

        // Aplicar clases
        menuIcon.classList.toggle('menu-toggle', isMenuOpen);
        sidebar.classList.toggle('menu-toggle', isMenuOpen);
        mainContent.classList.toggle('menu-toggle', isMenuOpen);

        // En móvil, mostrar overlay
        if (window.innerWidth <= 768) {
            if (overlay) {
                overlay.classList.toggle('active', isMenuOpen);
            }

            // Bloquear scroll cuando el menú está abierto
            document.body.style.overflow = isMenuOpen ? 'hidden' : '';
        }
    }

    // Evento para el botón del menú
    if (menuToggle) {
        menuToggle.addEventListener('click', toggleMenu);
    }

    // Cerrar menú al hacer clic en overlay (solo móvil)
    if (overlay) {
        overlay.addEventListener('click', function () {
            if (isMenuOpen && window.innerWidth <= 768) {
                toggleMenu();
            }
        });
    }

    // Cerrar menú al hacer clic en enlace (solo móvil)
    const sidebarLinks = document.querySelectorAll('.sidebar a');
    sidebarLinks.forEach(link => {
        link.addEventListener('click', function () {
            if (window.innerWidth <= 768 && isMenuOpen) {
                toggleMenu();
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

    // Cerrar menú al redimensionar a desktop
    window.addEventListener('resize', function () {
        if (window.innerWidth > 768 && isMenuOpen) {
            toggleMenu();
        }
    });
});