// Toggle del menú sidebar con animación
document.addEventListener('DOMContentLoaded', function () {
    const menuToggle = document.getElementById('menuToggle');
    const menuIcon = document.getElementById('menuIcon');
    const sidebar = document.getElementById('sidebar');
    const mainContent = document.getElementById('mainContent');
    const overlay = document.getElementById('overlay');
    const header = document.querySelector('header');

    // Estado del menú
    let isMenuOpen = false;

    // Función para abrir/cerrar menú
    function toggleMenu() {
        isMenuOpen = !isMenuOpen;

        // Toggle classes
        menuIcon.classList.toggle('menu-toggle', isMenuOpen);
        sidebar.classList.toggle('menu-toggle', isMenuOpen);
        mainContent.classList.toggle('menu-toggle', isMenuOpen);

        // En móvil, mostrar/ocultar overlay
        if (window.innerWidth <= 768) {
            if (overlay) {
                overlay.classList.toggle('active', isMenuOpen);
            }
            if (header) {
                header.classList.toggle('menu-toggle', isMenuOpen);
            }

            // Bloquear scroll cuando el menú está abierto
            document.body.style.overflow = isMenuOpen ? 'hidden' : '';
        }
    }

    // Evento para el botón del menú
    if (menuToggle) {
        menuToggle.addEventListener('click', toggleMenu);
    }

    // Evento para cerrar menú con overlay en móvil
    if (overlay) {
        overlay.addEventListener('click', function () {
            if (isMenuOpen && window.innerWidth <= 768) {
                toggleMenu();
            }
        });
    }

    // Cerrar menú al hacer clic en enlace (solo en móvil)
    const sidebarLinks = document.querySelectorAll('.sidebar a');
    sidebarLinks.forEach(link => {
        link.addEventListener('click', function () {
            if (window.innerWidth <= 768 && isMenuOpen) {
                toggleMenu();
            }
        });
    });

    // Cerrar menú al redimensionar ventana a desktop
    function handleResize() {
        if (window.innerWidth > 768 && isMenuOpen) {
            toggleMenu();
        }
    }

    window.addEventListener('resize', handleResize);

    // Marcar item activo en sidebar
    const currentPath = window.location.pathname;
    sidebarLinks.forEach(link => {
        link.classList.remove('selected');

        // Verificar si la ruta coincide
        const linkPath = link.getAttribute('href');
        if (linkPath === currentPath) {
            link.classList.add('selected');
        }

        // Verificar para rutas raíz
        if (currentPath === '/' && linkPath === '/') {
            link.classList.add('selected');
        }
    });

    // Cerrar sesión con confirmación
    const logoutBtn = document.querySelector('a[href="/CerrarSesion"]');
    if (logoutBtn) {
        logoutBtn.addEventListener('click', function (e) {
            e.preventDefault();

            // Crear modal de confirmación personalizado
            const modal = document.createElement('div');
            modal.className = 'modal fade show d-block';
            modal.style.backgroundColor = 'rgba(0,0,0,0.5)';
            modal.innerHTML = `
                <div class="modal-dialog modal-dialog-centered">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title">Confirmar cierre de sesión</h5>
                        </div>
                        <div class="modal-body">
                            <p>¿Está seguro que desea cerrar sesión?</p>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" id="cancelLogout">Cancelar</button>
                            <button type="button" class="btn btn-danger" id="confirmLogout">Cerrar Sesión</button>
                        </div>
                    </div>
                </div>
            `;

            document.body.appendChild(modal);
            document.body.style.overflow = 'hidden';

            // Eventos para los botones
            document.getElementById('cancelLogout').addEventListener('click', function () {
                document.body.removeChild(modal);
                document.body.style.overflow = '';
            });

            document.getElementById('confirmLogout').addEventListener('click', function () {
                window.location.href = '/CerrarSesion';
            });
        });
    }

    // Animación de entrada para elementos del dashboard
    setTimeout(() => {
        const animatedElements = document.querySelectorAll('.card-stat, .chart-container, .quick-action-btn');
        animatedElements.forEach((element, index) => {
            element.classList.add('fade-in');
            element.style.animationDelay = `${index * 0.1}s`;
        });
    }, 100);
});