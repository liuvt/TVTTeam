(function () {
    function initCarousel(root) {
        const track = root.querySelector('[data-tvt-carousel-track]');
        const items = root.querySelectorAll('[data-tvt-carousel-item]');
        const dots = root.querySelectorAll('[data-tvt-carousel-dot]');
        const prevBtn = root.querySelector('[data-tvt-carousel-prev]');
        const nextBtn = root.querySelector('[data-tvt-carousel-next]');
        if (!track || items.length === 0) return;

        let index = 0;
        const intervalMs = parseInt(root.getAttribute('data-interval')) || 2000;
        let timerId = null;

        function updateSlide(newIndex) {
            if (items.length === 1) {
                index = 0;
            } else {
                index = (newIndex + items.length) % items.length;
            }

            const offsetPercent = -index * 100;
            track.style.transform = `translateX(${offsetPercent}%)`;

            dots.forEach((dot, i) => {
                if (i === index) {
                    dot.classList.add('scale-125', 'bg-pink-500');
                    dot.classList.remove('bg-slate-300');
                } else {
                    dot.classList.remove('scale-125', 'bg-pink-500');
                    dot.classList.add('bg-slate-300');
                }
            });
        }

        function startAuto() {
            stopAuto();
            if (items.length <= 1) return;
            timerId = setInterval(() => {
                updateSlide(index + 1);
            }, intervalMs);
        }

        function stopAuto() {
            if (timerId) {
                clearInterval(timerId);
                timerId = null;
            }
        }

        if (prevBtn) {
            prevBtn.addEventListener('click', () => {
                updateSlide(index - 1);
                startAuto();
            });
        }

        if (nextBtn) {
            nextBtn.addEventListener('click', () => {
                updateSlide(index + 1);
                startAuto();
            });
        }

        dots.forEach(dot => {
            const i = parseInt(dot.getAttribute('data-index'));
            dot.addEventListener('click', () => {
                updateSlide(i);
                startAuto();
            });
        });

        root.addEventListener('mouseenter', stopAuto);
        root.addEventListener('mouseleave', startAuto);

        updateSlide(0);
        startAuto();
    }

    function initAllCarousels() {
        const carousels = document.querySelectorAll('[data-tvt-carousel]');
        carousels.forEach(initCarousel);
    }

    window.TVTCarousel = {
        initAll: initAllCarousels
    };

    window.addEventListener('load', initAllCarousels);
})();