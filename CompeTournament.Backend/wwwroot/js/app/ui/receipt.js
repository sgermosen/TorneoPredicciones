import { html, useMemo } from '../core/dom.js';
import { fullDate, number, time, useOdds } from '../core/format.js';
import { betStatus } from './bets.js';
import { qrPath } from './qr.js';

export function Receipt({ bet }) {
    const format = useOdds();
    const code = useMemo(() => qrPath(`${location.origin}/app/jugadas/${bet.code}`), [bet.code]);
    const open = bet.status === 'Open';

    return html`
        <section class="receipt" aria-hidden="true">
            <p class="receipt-brand">Copa Amistosa</p>
            <p>Juego social sin valor monetario</p>
            <p class="receipt-code">${bet.code}</p>
            <p>${fullDate(bet.placedAt)}, ${time(bet.placedAt)}</p>
            <p class="receipt-kind">${bet.kindName}${!open && `: ${betStatus[bet.status].label.toLowerCase()}`}</p>
            <ol>
                ${bet.legs.map(leg => html`
                    <li key=${leg.selectionId}>
                        <span><strong>${leg.selectionName}</strong><strong>${format(leg.odds)}</strong></span>
                        <span>${leg.marketName}</span>
                        <span>${leg.eventName}</span>
                        <span>${fullDate(leg.startsAt)}, ${time(leg.startsAt)}</span>
                    </li>`)}
            </ol>
            <dl>
                <div><dt>Jugado</dt><dd>${number(bet.stake)} fichas</dd></div>
                <div><dt>Cuota</dt><dd>${format(bet.odds)}</dd></div>
                <div class="receipt-total"><dt>${open ? 'Cobra' : 'Cobrado'}</dt><dd>${number(open ? bet.potentialPayout : bet.payout)} fichas</dd></div>
            </dl>
            <svg viewBox=${`0 0 ${code.size} ${code.size}`}><path d=${code.path} /></svg>
            <p>Escanea el código para ver cómo va.</p>
            <p>Solo para mayores de 18 años. Línea de Salud Mental: 809-200-1400.</p>
        </section>`;
}
