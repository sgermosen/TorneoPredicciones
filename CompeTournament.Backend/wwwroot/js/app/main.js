import { html, render } from './core/dom.js';
import { startWorker } from './core/install.js';
import { App } from './app.js';

const root = document.getElementById('app');
root.replaceChildren();
render(html`<${App} />`, root);
startWorker();
