/* ================================================
   Training Center MVC - site.js
   Handles: Sidebar toggle, theme switching, time,
            DataTables init, SweetAlert delete confirm
   ================================================ */

$(document).ready(function () {

    // ==============================
    // Sidebar Toggle (Desktop)
    // ==============================
    $('#sidebarToggleDesktop').on('click', function () {
        $('.tc-wrapper').toggleClass('sidebar-collapsed');
        localStorage.setItem('sidebarCollapsed', $('.tc-wrapper').hasClass('sidebar-collapsed'));
    });

    // Restore sidebar state
    if (localStorage.getItem('sidebarCollapsed') === 'true') {
        $('.tc-wrapper').addClass('sidebar-collapsed');
    }

    // ==============================
    // Sidebar Toggle (Mobile)
    // ==============================
    $('#sidebarToggleMobile, #sidebarToggle').on('click', function () {
        $('.tc-sidebar').toggleClass('mobile-open');
        $('#sidebarOverlay').toggleClass('active');
    });

    $('#sidebarOverlay').on('click', function () {
        $('.tc-sidebar').removeClass('mobile-open');
        $('#sidebarOverlay').removeClass('active');
    });

    // ==============================
    // Dark / Light Theme Toggle
    // ==============================
    const html = document.documentElement;
    const themeIcon = document.getElementById('themeIcon');

    // Restore saved theme
    const savedTheme = localStorage.getItem('theme') || 'light';
    html.setAttribute('data-bs-theme', savedTheme);
    updateThemeIcon(savedTheme);

    $('#themeToggle').on('click', function () {
        const current = html.getAttribute('data-bs-theme');
        const next = current === 'dark' ? 'light' : 'dark';
        html.setAttribute('data-bs-theme', next);
        localStorage.setItem('theme', next);
        updateThemeIcon(next);
    });

    function updateThemeIcon(theme) {
        if (themeIcon) {
            themeIcon.className = theme === 'dark' ? 'bi bi-sun-fill' : 'bi bi-moon-stars-fill';
        }
    }

    // ==============================
    // Live Clock
    // ==============================
    function updateTime() {
        const now = new Date();
        const opts = { hour: '2-digit', minute: '2-digit', second: '2-digit' };
        const el = document.getElementById('currentTime');
        if (el) el.textContent = now.toLocaleTimeString([], opts);
    }
    updateTime();
    setInterval(updateTime, 1000);

    // ==============================
    // DataTables Initialization
    // ==============================
    if ($.fn.DataTable) {
        $('table.tc-datatable').DataTable({
            pageLength: 10,
            lengthMenu: [5, 10, 25, 50],
            responsive: true,
            language: {
                search: '',
                searchPlaceholder: 'Search records...',
                lengthMenu: 'Show _MENU_ entries',
                info: 'Showing _START_ to _END_ of _TOTAL_ records',
                emptyTable: 'No records found',
                paginate: {
                    first: '<i class="bi bi-chevron-double-left"></i>',
                    last: '<i class="bi bi-chevron-double-right"></i>',
                    next: '<i class="bi bi-chevron-right"></i>',
                    previous: '<i class="bi bi-chevron-left"></i>'
                }
            },
            columnDefs: [
                { orderable: false, targets: -1 }   // disable sorting on last column (Actions)
            ]
        });
    }

    // ==============================
    // Toastr Configuration
    // ==============================
    if (typeof toastr !== 'undefined') {
        toastr.options = {
            closeButton: true,
            progressBar: true,
            positionClass: 'toast-top-right',
            timeOut: 4000,
            extendedTimeOut: 1000,
            showEasing: 'swing',
            hideEasing: 'linear',
            showMethod: 'fadeIn',
            hideMethod: 'fadeOut'
        };
    }

    // ==============================
    // SweetAlert Delete Confirmation
    // ==============================
    $(document).on('click', '.btn-delete-confirm', function (e) {
        e.preventDefault();
        const form = $(this).closest('form');
        const itemName = $(this).data('name') || 'this record';

        Swal.fire({
            title: 'Delete Confirmation',
            html: `Are you sure you want to delete <strong>${itemName}</strong>?<br><small class="text-muted">This action cannot be undone.</small>`,
            icon: 'warning',
            showCancelButton: true,
            confirmButtonText: '<i class="bi bi-trash3"></i> Yes, Delete',
            cancelButtonText: '<i class="bi bi-x-lg"></i> Cancel',
            confirmButtonColor: '#ef4444',
            cancelButtonColor: '#64748b',
            customClass: {
                popup: 'swal-popup-custom',
                confirmButton: 'btn btn-danger btn-sm',
                cancelButton: 'btn btn-secondary btn-sm ms-2'
            },
            buttonsStyling: false
        }).then((result) => {
            if (result.isConfirmed) {
                form.submit();
            }
        });
    });

    // ==============================
    // Image Preview on File Select
    // ==============================
    $('#imageFileInput').on('change', function () {
        const file = this.files[0];
        if (file) {
            const reader = new FileReader();
            reader.onload = function (e) {
                let preview = document.getElementById('imagePreview');
                if (!preview) {
                    preview = document.createElement('img');
                    preview.id = 'imagePreview';
                    preview.className = 'img-thumbnail mt-2';
                    preview.style.maxHeight = '150px';
                    document.querySelector('.img-preview-box')?.appendChild(preview);
                }
                preview.src = e.target.result;
                preview.style.display = 'block';
            };
            reader.readAsDataURL(file);
        }
    });

    // ==============================
    // Animate Stat Numbers (countup)
    // ==============================
    $('.stat-number[data-value]').each(function () {
        const $el = $(this);
        const target = parseInt($el.data('value'), 10);
        let current = 0;
        const duration = 800;
        const step = Math.ceil(target / (duration / 16));

        function animate() {
            current = Math.min(current + step, target);
            $el.text(current.toLocaleString());
            if (current < target) requestAnimationFrame(animate);
        }
        animate();
    });

});
