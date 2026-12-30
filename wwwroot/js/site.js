// Discover Skardu - Interactive UI Enhancements

document.addEventListener('DOMContentLoaded', () => {
    // 1. Navbar scroll shadow
    const navbar = document.querySelector('.sk-navbar');
    if (navbar) {
        window.addEventListener('scroll', () => {
            navbar.classList.toggle('scrolled', window.scrollY > 30);
        });
    }

    // 2. Intersection Observer for smooth reveal animations
    const reveals = document.querySelectorAll('.sk-reveal');
    if (reveals.length > 0 && 'IntersectionObserver' in window) {
        const observer = new IntersectionObserver((entries) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    entry.target.classList.add('visible');
                    observer.unobserve(entry.target);
                }
            });
        }, { threshold: 0.1 });

        reveals.forEach(el => observer.observe(el));
    } else {
        reveals.forEach(el => el.classList.add('visible'));
    }

    // 3. Graceful image fallback for any broken/missing image URL
    document.querySelectorAll('img').forEach(img => {
        img.addEventListener('error', function () {
            if (!this.dataset.fallbackApplied) {
                this.dataset.fallbackApplied = 'true';
                this.src = '/images/fallback-skardu.svg';
            }
        });
    });

    // 4. Auto-dismiss alerts after 5 seconds
    setTimeout(() => {
        document.querySelectorAll('.alert-dismissible.auto-close').forEach(alertEl => {
            const bsAlert = bootstrap.Alert.getOrCreateInstance(alertEl);
            bsAlert.close();
        });
    }, 5000);
});
