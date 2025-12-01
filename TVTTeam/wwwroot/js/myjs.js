window.initAdCarousel = function () {
    // Cho phép nhiều carousel sau này: dùng data-ad-carousel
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

        function setActive(newIndex) {
            // vòng lặp vô hạn
            index = (newIndex + items.length) % items.length;

            // mỗi slide chiếm 100% width → translateX theo % slide
            const offset = -index * 100;
            track.style.transform = `translateX(${offset}%)`;

            // cập nhật dot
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
            if (items.length <= 1) return; // 1 ảnh thì khỏi auto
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

        // Nút prev / next
        if (prevBtn) {
            prevBtn.addEventListener('click', () => {
                setActive(index - 1);
                startAuto(); // reset timer
            });
        }

        if (nextBtn) {
            nextBtn.addEventListener('click', () => {
                setActive(index + 1);
                startAuto(); // reset timer
            });
        }

        // Click dot
        dots.forEach((dot, i) => {
            dot.addEventListener('click', () => {
                setActive(i);
                startAuto();
            });
        });

        // Hover thì dừng, rời chuột thì chạy lại (desktop)
        root.addEventListener('mouseenter', stopAuto);
        root.addEventListener('mouseleave', startAuto);

        // Khởi tạo
        setActive(0);
        startAuto();
    });
};