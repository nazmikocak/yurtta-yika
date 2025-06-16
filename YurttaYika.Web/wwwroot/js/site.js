// Loaded by every page; binds the shared components.

import { initMenus, initSideMenu } from './menu.js';
import { initModals } from './modal.js';
import { initNotifications } from './notifications.js';
import { initTabs } from './tabs.js';
import { initToasts } from './toast.js';
import { initSubmitButtons, initValidation } from './validation.js';

initValidation();
initModals();
initMenus();
initSideMenu();
initNotifications();
initTabs();
initToasts();
initSubmitButtons();
