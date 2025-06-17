// Runs before the page is drawn, so a closed menu does not open for a moment on every page.
document.documentElement.classList.toggle('is-menu-collapsed', localStorage.getItem('side-menu') === 'collapsed');
