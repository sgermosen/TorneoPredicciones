import { html, classes, render, useEffect, useId, useRef } from '../core/dom.js';
import { Icon } from './icon.js';

export function Dialog({ title, onClose, children, footer, size = 'medium' }) {
    const element = useRef(null);
    const titleId = useId();

    useEffect(() => {
        const dialog = element.current;
        const opener = document.activeElement;
        dialog.showModal();
        return () => {
            dialog.close();
            opener?.focus?.();
        };
    }, []);

    function close(event) {
        event.preventDefault();
        onClose();
    }

    return html`
        <dialog ref=${element} class=${classes('dialog', `is-${size}`)} aria-labelledby=${titleId}
                onCancel=${close} onClick=${event => event.target === element.current && onClose()}>
            <div class="dialog-body">
                <header class="dialog-header">
                    <h2 id=${titleId}>${title}</h2>
                    <button type="button" class="icon-button" aria-label="Cerrar" onClick=${onClose}><${Icon} name="x" /></button>
                </header>
                <div class="dialog-content">${children}</div>
                ${footer && html`<footer class="dialog-footer">${footer}</footer>`}
            </div>
        </dialog>`;
}

export function confirm({ title, text, accept = 'Confirmar', cancel = 'Cancelar', danger = false }) {
    return new Promise(resolve => {
        const host = document.createElement('div');
        document.body.append(host);

        function finish(answer) {
            render(null, host);
            host.remove();
            resolve(answer);
        }

        render(html`
            <${Dialog} title=${title} size="small" onClose=${() => finish(false)} footer=${html`
                <button type="button" class="button is-ghost" onClick=${() => finish(false)}>${cancel}</button>
                <button type="button" class=${classes('button', danger ? 'is-danger' : 'is-primary')} onClick=${() => finish(true)}>${accept}</button>`}>
                <p>${text}</p>
            </${Dialog}>`, host);
    });
}
