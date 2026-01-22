// Toggle del sidebar con animación mejorada
document.addEventListener('DOMContentLoaded', function () {
    const menuToggle = document.getElementById('menuToggle');
    const menuIcon = document.getElementById('menuIcon');
    const sidebar = document.getElementById('sidebar');
    const mainContent = document.getElementById('mainContent');

    // Verificar estado inicial del sidebar
    const sidebarState = localStorage.getItem('sidebarState');
    const isOpen = sidebarState === 'open';

    if (isOpen) {
        openSidebar();
    } else {
        closeSidebar();
    }

    // Función para abrir sidebar
    function openSidebar() {
        sidebar.classList.add('open');
        sidebar.classList.remove('closed');
        mainContent.classList.add('sidebar-open');
        menuIcon.classList.add('rotated');
        localStorage.setItem('sidebarState', 'open');
    }

    // Función para cerrar sidebar
    function closeSidebar() {
        sidebar.classList.remove('open');
        sidebar.classList.add('closed');
        mainContent.classList.remove('sidebar-open');
        menuIcon.classList.remove('rotated');
        localStorage.setItem('sidebarState', 'closed');
    }

    // Función para alternar sidebar
    function toggleSidebar() {
        if (sidebar.classList.contains('open')) {
            closeSidebar();
        } else {
            openSidebar();
        }
    }

    // Event listener para el botón de menú
    if (menuToggle) {
        menuToggle.addEventListener('click', toggleSidebar);
    }

    // Cerrar sidebar al hacer clic fuera en móvil
    document.addEventListener('click', function (event) {
        if (window.innerWidth <= 768) {
            const isClickInsideSidebar = sidebar.contains(event.target);
            const isClickOnMenuToggle = menuToggle.contains(event.target);

            if (!isClickInsideSidebar && !isClickOnMenuToggle && sidebar.classList.contains('open')) {
                closeSidebar();
            }
        }
    });

    // Cerrar sidebar al presionar ESC
    document.addEventListener('keydown', function (event) {
        if (event.key === 'Escape' && sidebar.classList.contains('open')) {
            closeSidebar();
        }
    });

    // Marcar item activo en sidebar
    const currentPath = window.location.pathname;
    const sidebarLinks = document.querySelectorAll('.sidebar a');

    sidebarLinks.forEach(link => {
        link.classList.remove('selected');
        const linkPath = link.getAttribute('href');

        // Comparar paths
        if (linkPath === currentPath ||
            (linkPath === '/' && currentPath === '/Index') ||
            (currentPath.startsWith(linkPath) && linkPath !== '/')) {
            link.classList.add('selected');
        }
    });

    // Cerrar sesión
    const logoutBtn = document.querySelector('a[href="/CerrarSesion"]');
    if (logoutBtn) {
        logoutBtn.addEventListener('click', function (e) {
            e.preventDefault();
            if (confirm('¿Está seguro que desea cerrar sesión?')) {
                window.location.href = '/CerrarSesion';
            }
        });
    }

    // Actualizar avatar con iniciales del usuario
    updateUserAvatar();

    function updateUserAvatar() {
        const avatar = document.querySelector('.user-avatar');
        if (avatar) {
            // Obtener nombre del dropdown
            const userNameElement = document.querySelector('.right span');
            if (userNameElement && userNameElement.textContent.trim()) {
                const userName = userNameElement.textContent.trim();
                avatar.textContent = userName.charAt(0).toUpperCase();
            }
        }
    }

    // Efecto de carga suave
    document.body.classList.add('loaded');
});

// Smooth scroll para el sidebar
document.addEventListener('DOMContentLoaded', function () {
    const sidebarLinks = document.querySelectorAll('.sidebar a[href^="#"]');

    sidebarLinks.forEach(link => {
        link.addEventListener('click', function (e) {
            const targetId = this.getAttribute('href');
            if (targetId.startsWith('#')) {
                e.preventDefault();
                const targetElement = document.querySelector(targetId);
                if (targetElement) {
                    window.scrollTo({
                        top: targetElement.offsetTop - 80,
                        behavior: 'smooth'
                    });
                }
            }
        });
    });
});