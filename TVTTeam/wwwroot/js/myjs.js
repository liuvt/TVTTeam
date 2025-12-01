function initAdCarousel() {
    const carousels = document.querySelectorAll('[data-ad-carousel="true"]');
    if (!carousels.length) return;

    carousels.forEach(root => {
        const track = root.querySelector('.ad-carousel-track');
        const items = root.querySelectorAll('.ad-carousel-item');
        const dots = root.querySelectorAll('.ad-carousel-dot');
        const prevBtn = root.querySelector('[data-control="prev"]');
        const nextBtn = root.querySelector('[data-control="next"]');

        if (!track || items.length === 0) return;

        let index = 0;
        const interval = parseInt(root.getAttribute('data-interval')) || 3000;
        let timer = null;

        function getSlideWidth() {
            // chiều rộng khung hiển thị
            return root.clientWidth || items[0].clientWidth || 0;
        }

        function setActive(newIndex) {
            if (items.length === 1) {
                // chỉ 1 banner thì khỏi chạy
                index = 0;
            } else {
                index = (newIndex + items.length) % items.length;
            }

            const width = getSlideWidth();
            const offset = -index * width;

            console.log('[Carousel]', { index, width, offset });

            track.style.transform = `translateX(${offset}px)`;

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
            timer = setInterval(() => {
                setActive(index + 1);
            }, interval);
        }

        function stopAuto() {
            if (timer) {
                clearInterval(timer);
                timer = null;
            }
        }

        if (prevBtn) {
            prevBtn.addEventListener('click', () => {
                setActive(index - 1);
                startAuto();
            });
        }

        if (nextBtn) {
            nextBtn.addEventListener('click', () => {
                setActive(index + 1);
                startAuto();
            });
        }

        dots.forEach((dot, i) => {
            dot.addEventListener('click', () => {
                setActive(i);
                startAuto();
            });
        });

        root.addEventListener('mouseenter', stopAuto);
        root.addEventListener('mouseleave', startAuto);

        // Khởi tạo
        setActive(0);
        startAuto();
    });
}

// TỰ ĐỘNG CHẠY KHI TRANG LOAD XONG
window.addEventListener('load', () => {
    if (typeof initAdCarousel === 'function') {
        initAdCarousel();
    }
});