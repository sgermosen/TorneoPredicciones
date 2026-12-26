import { html, classes, useEffect, useRef, useState } from '../core/dom.js';
import { isClosed } from '../core/events.js';
import { useOdds } from '../core/format.js';
import { useStore } from '../core/store.js';
import { isPicked, slip$, toggle } from '../core/slip.js';
import { Icon } from './icon.js';

function useMovement(odds) {
    const previous = useRef(odds);
    const [movement, setMovement] = useState(0);

    useEffect(() => {
        const change = Math.sign(odds - previous.current);
        previous.current = odds;
        if (change === 0) {
            return undefined;
        }

        setMovement(change);
        const timer = setTimeout(() => setMovement(0), 6000);
        return () => clearTimeout(timer);
    }, [odds]);

    return movement;
}

export function OddsButton({ event, market, selection, label, layout = 'stack', onPick, picked }) {
    const format = useOdds();
    const inSlip = useStore(slip$, state => isPicked(state, selection.id));
    const movement = useMovement(selection.odds);
    const selected = picked ?? inSlip;
    const settled = selection.result && selection.result !== 'Open';
    const open = !settled && !event.suspended && !isClosed(event) && market.status === 'Open' && selection.active && selection.odds > 1;
    const text = label ?? selection.name;

    return html`
        <button type="button"
                class=${classes('odds', `odds-${layout}`, selected && 'is-selected', open && movement > 0 && 'is-up', open && movement < 0 && 'is-down', settled && `is-${selection.result.toLowerCase()}`)}
                aria-pressed=${selected ? 'true' : 'false'}
                disabled=${!open && !selected}
                onClick=${() => (onPick ? onPick(selection, market) : toggle(event, market, selection))}>
            <span class="sr-only">${describe(market, selection, text)}</span>
            ${text && html`<span class="odds-name">${text}</span>`}
            <span class="odds-price">
                ${open
                    ? html`${movement !== 0 && html`<${Icon} name=${movement > 0 ? 'arrow-up' : 'arrow-down'} size=${13} />`}${format(selection.odds)}${movement !== 0 && html`<span class="sr-only"> ${movement > 0 ? 'subió' : 'bajó'}</span>`}`
                    : settled
                        ? html`<${Icon} name=${selection.result === 'Won' ? 'check' : 'minus'} size=${16} /><span class="sr-only">${results[selection.result]}</span>`
                        : html`<${Icon} name="lock" size=${15} /><span class="sr-only">suspendida</span>`}
            </span>
        </button>`;
}

function describe(market, selection, text) {
    const complete = text === selection.name || selection.code === 'OVER' || selection.code === 'UNDER';
    return complete ? `${market.name}: ` : `${market.name}: ${selection.name.replace(text, '').trim()} `;
}

const results = {
    Won: 'acertó',
    Lost: 'no acertó',
    Void: 'anulada',
    HalfWon: 'acertó a medias',
    HalfLost: 'falló a medias',
    DeadHeat: 'empate'
};
