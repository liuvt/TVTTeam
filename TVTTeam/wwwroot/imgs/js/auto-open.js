window.openShopeeLazy = function (refName) {
    const tab = window.open("about:blank", "_blank", "noopener,noreferrer");
    window[refName] = tab;
};

window.finishShopee = function (refName, url) {
    const tab = window[refName];
    if (tab) tab.location.href = url;
};

window.openAd = function () {
    const tab = window.open("about:blank", "_blank");
    if (tab) {
        tab.close(); // đóng liền lập tức → người dùng chưa kịp thấy
    }
};

window.showAd = function (url) {
    window.open(url, "_blank");
};