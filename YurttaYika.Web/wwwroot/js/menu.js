function getParts(menu) {
    return { button: menu.querySelector(':scope > button'), panel: menu.querySelector(':scope > .menu__panel') };
}


function setOpen(menu, isOpen) {
    const { button, panel } = getParts(menu);
    button.setAttribute('aria-expanded', String(isOpen));
    panel.hidden = !isOpen;
}


/** Opens the panels of <app-menu>. Arrow keys move between the lines, Escape closes and returns to the button. */
export function initMenus() {
    document.addEventListener('click', event => {
        const current = event.target.closest('[data-menu]');
        for (const menu of document.querySelectorAll('[data-menu]')) {
            const { button, panel } = getParts(menu);
            if (menu !== current) {
                setOpen(menu, false);
            } else if (button.contains(event.target)) {
                setOpen(menu, panel.hidden);
            } else if (event.target.closest('.menu__item')) {
                setOpen(menu, false);
            }
        }
    });

    document.addEventListener('keydown', event => {
        const menu = event.target.closest?.('[data-menu]');
        if (!menu) {
            return;
        }

        const { button, panel } = getParts(menu);
        if (event.key === 'Escape' && !panel.hidden) {
            setOpen(menu, false);
            button.focus();
            event.preventDefault();
        } else if (event.key === 'ArrowDown' || event.key === 'ArrowUp') {
            const items = [...panel.querySelectorAll('.menu__item')];
            if (items.length === 0) {
                return;
            }

            setOpen(menu, true);
            const step = event.key === 'ArrowDown' ? 1 : -1;
            const index = items.indexOf(document.activeElement);
            items[index === -1 ? (step === 1 ? 0 : items.length - 1) : (index + step + items.length) % items.length].focus();
            event.preventDefault();
        }
    });

    document.addEventListener('focusout', event => {
        const menu = event.target.closest('[data-menu]');
        if (menu && event.relatedTarget && !menu.contains(event.relatedTarget)) {
            setOpen(menu, false);
        }
    });
}


/** Opens and closes the side menu on small screens; on wide screens it shrinks to its icons and stays so. */
export function initSideMenu() {
    const button = document.querySelector('[data-side-menu-button]');
    const menu = document.getElementById('side-menu');
    if (!button || !menu) {
        return;
    }

    const root = document.documentElement;
    const isWide = () => getComputedStyle(menu).position !== 'fixed';

    const toggle = isOpen => {
        menu.classList.toggle('is-open', isOpen);
        button.setAttribute('aria-expanded', String(isOpen));
    };

    // The names are hidden in the small menu, so they are shown as tooltips.
    const describe = () => {
        const isCollapsed = root.classList.contains('is-menu-collapsed');
        button.setAttribute('aria-expanded', String(isWide() && !isCollapsed));
        for (const link of menu.querySelectorAll('.side-menu__link')) {
            link.title = isCollapsed ? link.querySelector('.side-menu__label').textContent : '';
        }
    };

    describe();

    document.addEventListener('click', event => {
        if (isWide()) {
            if (button.contains(event.target)) {
                const isCollapsed = root.classList.toggle('is-menu-collapsed');
                localStorage.setItem('side-menu', isCollapsed ? 'collapsed' : 'open');
                describe();
            }
        } else if (button.contains(event.target)) {
            const isOpen = !menu.classList.contains('is-open');
            toggle(isOpen);
            if (isOpen) {
                menu.querySelector('.side-menu__nav a')?.focus();
            }
        } else if (!menu.contains(event.target) || event.target.closest('a')) {
            toggle(false);
        }
    });

    document.addEventListener('keydown', event => {
        if (event.key === 'Escape' && menu.classList.contains('is-open')) {
            toggle(false);
            button.focus();
        }
    });
}
