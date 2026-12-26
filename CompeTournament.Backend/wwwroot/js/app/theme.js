(function () {
    const theme = localStorage.getItem('copa.theme');
    if (theme === 'light' || theme === 'dark') {
        document.documentElement.dataset.theme = theme;
    }
})();
