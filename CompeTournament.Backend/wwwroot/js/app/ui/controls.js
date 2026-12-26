import { html, classes, useEffect, useId, useRef, useState } from '../core/dom.js';
import { until } from '../core/format.js';
import { Icon } from './icon.js';

export function Tabs({ label, options, value, onChange }) {
    const list = useRef(null);

    function move(event) {
        const step = { ArrowRight: 1, ArrowLeft: -1 }[event.key];
        if (!step) {
            return;
        }

        event.preventDefault();
        const index = options.findIndex(option => option.value === value);
        const next = options[(index + step + options.length) % options.length];
        onChange(next.value);
        requestAnimationFrame(() => list.current?.querySelector('[aria-selected="true"]')?.focus());
    }

    useEffect(() => {
        list.current?.querySelector('[aria-selected="true"]')?.scrollIntoView({ block: 'nearest', inline: 'center' });
    }, [value]);

    return html`
        <div class="tabs" role="tablist" aria-label=${label} ref=${list} onKeyDown=${move}>
            ${options.map(option => html`
                <button type="button" role="tab" key=${option.value} class="tab"
                        aria-selected=${option.value === value ? 'true' : 'false'}
                        tabindex=${option.value === value ? 0 : -1}
                        onClick=${() => onChange(option.value)}>
                    ${option.icon && html`<${Icon} name=${option.icon} size=${18} />`}
                    ${option.label}
                    ${option.count > 0 && html`<span class="count">${option.count}</span>`}
                </button>`)}
        </div>`;
}

export function Segmented({ label, options, value, onChange }) {
    const name = useId();
    return html`
        <fieldset class="segmented">
            <legend class="sr-only">${label}</legend>
            ${options.map(option => html`
                <label key=${option.value} class=${classes('segment', option.value === value && 'is-selected')}>
                    <input type="radio" name=${name} checked=${option.value === value} disabled=${option.disabled} onChange=${() => onChange(option.value)} />
                    ${option.icon && html`<${Icon} name=${option.icon} size=${16} />`}
                    <span>${option.label}</span>
                </label>`)}
        </fieldset>`;
}

export function Switch({ label, hint, checked, disabled, onChange }) {
    return html`
        <label class="switch">
            <span class="switch-text">${label}${hint && html`<small>${hint}</small>`}</span>
            <input type="checkbox" role="switch" checked=${checked} disabled=${disabled} onChange=${event => onChange(event.target.checked)} />
            <span class="switch-track" aria-hidden="true"></span>
        </label>`;
}

export function Field({ label, hint, error, children }) {
    const id = useId();
    return html`
        <div class=${classes('field', error && 'has-error')}>
            <label for=${id}>${label}</label>
            ${children({ id, 'aria-invalid': error ? 'true' : undefined, 'aria-describedby': hint || error ? `${id}-hint` : undefined })}
            ${(error || hint) && html`<p id=${`${id}-hint`} class="field-hint">${error || hint}</p>`}
        </div>`;
}

export function AmountInput({ value, onChange, ...rest }) {
    const [text, setText] = useState(value ? String(value) : '');

    useEffect(() => {
        if (Number(text || 0) !== (value || 0)) {
            setText(value ? String(value) : '');
        }
    }, [value]);

    function change(event) {
        const digits = event.target.value.replace(/\D/g, '').slice(0, 9);
        setText(digits);
        onChange(Number(digits || 0));
    }

    return html`<input class="input amount" type="text" inputmode="numeric" autocomplete="off" value=${text} onInput=${change} onFocus=${event => event.target.select()} ...${rest} />`;
}

export function Countdown({ to, prefix, onEnd }) {
    const [now, setNow] = useState(Date.now());

    useEffect(() => {
        const timer = setInterval(() => setNow(Date.now()), 1000);
        return () => clearInterval(timer);
    }, []);

    const left = new Date(to).getTime() - now;
    useEffect(() => {
        if (left <= 0) {
            onEnd?.();
        }
    }, [left <= 0]);

    return html`<time class=${classes('countdown', left < 300000 && 'is-near')} datetime=${to}>${left <= 0 ? 'Cerrado' : html`${prefix}${until(to, now)}`}</time>`;
}

export function More({ request }) {
    return request.data.hasMore && html`<button type="button" class="button is-wide" disabled=${request.loading} onClick=${request.more}>${request.loading ? 'Cargando…' : 'Ver más'}</button>`;
}
