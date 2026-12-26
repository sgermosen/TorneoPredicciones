import { html, useMemo, useState } from '../core/dom.js';
import { api, useApi } from '../core/api.js';
import { moment, number } from '../core/format.js';
import { useTitle } from '../core/router.js';
import { session$ } from '../core/session.js';
import { useStore } from '../core/store.js';
import { BetCard, reuseBet } from '../ui/bets.js';
import { AmountInput, Switch } from '../ui/controls.js';
import { Loader, toast } from '../ui/feedback.js';
import { Icon } from '../ui/icon.js';
import { qrPath } from '../ui/qr.js';
import { Receipt } from '../ui/receipt.js';

export default function Bet({ code }) {
    useTitle(`Jugada ${code}`);
    const request = useApi(`bets/${code}`);
    const userId = useStore(session$, state => state.user.id);

    return html`
        <h1 class="page-title">Jugada ${code}</h1>
        <${Loader} request=${request} lines=${2} height=${200}>
            ${bet => html`
                ${bet.userId !== userId && html`<p class="muted">Jugada de ${bet.userName}</p>`}
                <${BetCard} bet=${bet} onChange=${request.reload} />
                <div class="button-row">
                    <button type="button" class="button is-ghost" onClick=${() => reuseBet(bet.code)}><${Icon} name="copy" size=${18} />${bet.userId === userId ? 'Repetir jugada' : 'Copiar jugada'}</button>
                    <button type="button" class="button is-ghost" onClick=${() => window.print()}><${Icon} name="printer" size=${18} />Imprimir boleto</button>
                </div>
                ${bet.userId === userId && bet.status === 'Open' && html`<${AutoCashOut} bet=${bet} onChange=${request.reload} />`}
                ${bet.userId === userId && html`<${ShareBox} bet=${bet} onChange=${request.reload} />`}
                <dl class="card facts">
                    <div><dt>Registrada</dt><dd>${moment(bet.placedAt)}</dd></div>
                    ${bet.settledAt && html`<div><dt>Liquidada</dt><dd>${moment(bet.settledAt)}</dd></div>`}
                    ${bet.cashedOut > 0 && html`<div><dt>Cobrado antes</dt><dd>${number(bet.cashedOut)}</dd></div>`}
                    ${bet.copiedFrom && html`<div><dt>Copiada de</dt><dd>${bet.copiedFrom}</dd></div>`}
                </dl>
                <${Receipt} bet=${bet} />`}
        </${Loader}>`;
}

function AutoCashOut({ bet, onChange }) {
    const [value, setValue] = useState(bet.autoCashOutAt ?? 0);

    async function save(target) {
        try {
            await api.put(`bets/${bet.code}/auto-cashout`, { value: target });
            toast(target ? `Se cobrará sola al llegar a ${number(target)}.` : 'Cobro automático quitado.', { tone: 'win' });
            onChange();
        } catch (error) {
            toast(error.message, { tone: 'loss' });
        }
    }

    return html`
        <section class="card">
            <h2 class="card-title">Cobro automático</h2>
            <p class="muted">Se cobra sola en cuanto el valor llegue a la cantidad que pongas.</p>
            <div class="inline-form">
                <${AmountInput} aria-label="Cobrar al llegar a" value=${value} onChange=${setValue} />
                <button type="button" class="button is-primary" disabled=${!value} onClick=${() => save(value)}>Guardar</button>
                ${bet.autoCashOutAt && html`<button type="button" class="button is-ghost" onClick=${() => { setValue(0); save(null); }}>Quitar</button>`}
            </div>
        </section>`;
}

function ShareBox({ bet, onChange }) {
    const link = `${location.origin}/app/jugadas/${bet.code}`;
    const code = useMemo(() => qrPath(link), [link]);

    async function change(shared) {
        try {
            await api.put(`bets/${bet.code}/share?shared=${shared}`);
            onChange();
        } catch (error) {
            toast(error.message, { tone: 'loss' });
        }
    }

    async function send() {
        if (navigator.share) {
            await navigator.share({ title: `Jugada ${bet.code}`, url: link }).catch(() => { });
        } else {
            await navigator.clipboard.writeText(link);
            toast('Enlace copiado.', { tone: 'win' });
        }
    }

    return html`
        <section class="card">
            <${Switch} label="Compartir esta jugada" hint="Quien tenga el código puede verla y copiarla." checked=${bet.isShared} onChange=${change} />
            ${bet.isShared && html`
                <div class="share-box">
                    <svg class="qr" viewBox=${`0 0 ${code.size} ${code.size}`} role="img" aria-label=${`Código QR de la jugada ${bet.code}`}><path d=${code.path} /></svg>
                    <div>
                        <p class="share-code condensed">${bet.code}</p>
                        <button type="button" class="button is-ghost" onClick=${send}><${Icon} name="share-2" size=${18} />Enviar enlace</button>
                    </div>
                </div>`}
        </section>`;
}
