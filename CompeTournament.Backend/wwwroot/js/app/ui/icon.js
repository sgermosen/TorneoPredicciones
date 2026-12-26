import { html, classes } from '../core/dom.js';

export function Icon({ name, size = 20, class: className }) {
    return html`<svg class=${classes('icon', className)} width=${size} height=${size} aria-hidden="true"><use href=${`/img/icons.svg#${name}`} /></svg>`;
}
