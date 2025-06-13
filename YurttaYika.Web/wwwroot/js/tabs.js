/** Switches the panels of <app-tabs>; the arrow keys, Home and End move between the tabs. */
export function initTabs() {
    document.addEventListener('click', event => {
        const tab = event.target.closest('[data-tabs] [role="tab"]');
        if (tab) {
            select(tab);
        }
    });

    document.addEventListener('keydown', event => {
        const tab = event.target.closest?.('[data-tabs] [role="tab"]');
        if (!tab) {
            return;
        }

        const tabs = [...tab.parentElement.children];
        const index = tabs.indexOf(tab);
        const next = {
            ArrowRight: tabs[(index + 1) % tabs.length],
            ArrowLeft: tabs[(index - 1 + tabs.length) % tabs.length],
            Home: tabs[0],
            End: tabs.at(-1)
        }[event.key];
        if (next) {
            event.preventDefault();
            select(next);
            next.focus();
        }
    });
}


function select(selected) {
    for (const tab of selected.parentElement.children) {
        const isSelected = tab === selected;
        tab.setAttribute('aria-selected', String(isSelected));
        tab.tabIndex = isSelected ? 0 : -1;
        document.getElementById(tab.getAttribute('aria-controls')).hidden = !isSelected;
    }
}
