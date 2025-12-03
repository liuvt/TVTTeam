window.initTvtCarousel = function () {
    const carousels = document.querySelectorAll('[data-tvt-carousel]');
    console.log("initTvtCarousel -> found", carousels.length, "carousel(s)");
    if (!carousels.length) return;

    carousels.forEach(root => {
        if (root.dataset.tvtInited === "1") return; // tránh init 2 lần
        root.dataset.tvtInited = "1";

        const track = root.querySelector('[data-tvt-carousel-track]');
        const items = root.querySelectorAll('[data-tvt-carousel-item]');
        const dots = root.querySelectorAll('[data-tvt-carousel-dot]');
        const prevBtn = root.querySelector('[data-tvt-carousel-prev]');
        const nextBtn = root.querySelector('[data-tvt-carousel-next]');
        const interval = parseInt(root.dataset.interval || '5000', 10);

        if (!track || items.length === 0) {
            console.warn("tvtCarousel: missing track or items");
            return;
        }

        let index = 0;
        let timer = null;

        function goTo(i) {
            index = (i + items.length) % items.length;
            const offset = -index * 100;
            track.style.transform = `translateX(${offset}%)`;

            dots.forEach((dot, di) => {
                const active = di === index;
                dot.classList.toggle('scale-125', active);
                dot.classList.toggle('bg-pink-500', active);
                dot.classList.toggle('bg-slate-300', !active);
            });
        }

        function startAuto() {
            if (!interval || interval <= 0) return;
            stopAuto();
            timer = setInterval(() => goTo(index + 1), interval);
        }

        function stopAuto() {
            if (timer) {
                clearInterval(timer);
                timer = null;
            }
        }

        if (nextBtn) {
            nextBtn.addEventListener('click', () => {
                goTo(index + 1);
                startAuto();
            });
        }

        if (prevBtn) {
            prevBtn.addEventListener('click', () => {
                goTo(index - 1);
                startAuto();
            });
        }

        dots.forEach((dot, di) => {
            dot.addEventListener('click', () => {
                goTo(di);
                startAuto();
            });
        });

        root.addEventListener('mouseenter', stopAuto);
        root.addEventListener('mouseleave', startAuto);

        goTo(0);
        startAuto();
    });
};