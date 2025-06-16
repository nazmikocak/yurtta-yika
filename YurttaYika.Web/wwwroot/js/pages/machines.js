import { bindFaultForm } from '../machine-fault-form.js';

bindFaultForm({ reload: () => setTimeout(() => location.reload(), 1500) });
