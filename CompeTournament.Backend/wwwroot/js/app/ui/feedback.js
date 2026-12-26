import { html, classes, useEffect } from '../core/dom.js';
import { createStore, useStore } from '../core/store.js';
import { Icon } from './icon.js';

export function Empty({ icon = 'target', title, children, action }) {
    return html`
        <div class="empty">
            <${Icon} name=${icon} size=${32} />
            <p class="empty-title">${title}</p>
            ${children && html`<p class="empty-text">${children}</p>`}
            ${action}
        </div>`;
}

export function Notice({ tone = 'info', icon, children, action }) {
    const icons = { info: 'info-circle', warn: 'alert-triangle', loss: 'alert-triangle', win: 'circle-check' };
    return html`
        <div class=${classes('notice', `is-${tone}`)} role=${tone === 'loss' ? 'alert' : 'status'}>
            <${Icon} name=${icon ?? icons[tone]} />
            <div class="notice-text">${children}</div>
            ${action}
        </div>`;
}

export function Failure({ error, onRetry }) {
    return html`
        <${Notice} tone="loss" action=${onRetry && html`<button type="button" class="button is-small" onClick=${onRetry}>Intentar otra vez</button>`}>
            ${error.message}
        </${Notice}>`;
}

export function Skeleton({ lines = 3, height = 72 }) {
    return html`
        <div class="skeleton" aria-hidden="true">
            ${Array.from({ length: lines }, (_, index) => html`<span key=${index} style=${{ height: `${height}px` }}></span>`)}
        </div>
        <p class="sr-only" role="status">Cargando</p>`;
}

export function Loader({ request, lines, height, children }) {
    if (request.data === undefined || request.data === null) {
        return request.error
            ? html`<${Failure} error=${request.error} onRetry=${request.reload} />`
            : html`<${Skeleton} lines=${lines} height=${height} />`;
    }

    return html`${request.error && html`<${Failure} error=${request.error} onRetry=${request.reload} />`}${children(request.data)}`;
}

const toast$ = createStore({ current: null });
let toastId = 0;

export function toast(text, { tone = 'info', action } = {}) {
    toast$.set({ current: { id: ++toastId, text, tone, action } });
}

export function Toaster() {
    const toastNow = useStore(toast$, state => state.current);

    useEffect(() => {
        if (!toastNow) {
            return undefined;
        }

        const timer = setTimeout(() => toast$.set({ current: null }), toastNow.action ? 9000 : 5000);
        return () => clearTimeout(timer);
    }, [toastNow]);

    return html`
        <div class="toaster" role="status" aria-live="polite">
            ${toastNow && html`
                <div class=${classes('toast', `is-${toastNow.tone}`)} key=${toastNow.id}>
                    <span>${toastNow.text}</span>
                    ${toastNow.action && html`<button type="button" class="link" onClick=${() => { toast$.set({ current: null }); toastNow.action.run(); }}>${toastNow.action.label}</button>`}
                    <button type="button" class="icon-button is-small" aria-label="Cerrar aviso" onClick=${() => toast$.set({ current: null })}><${Icon} name="x" size=${16} /></button>
                </div>`}
        </div>`;
}
