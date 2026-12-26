import { html, classes, useEffect, useState } from '../core/dom.js';
import { api } from '../core/api.js';
import { count, difference, moment, number, useOdds } from '../core/format.js';
import { Link, navigate } from '../core/router.js';
import { refreshWallets } from '../core/session.js';
import { loadSlip } from '../core/slip.js';
import { sportIcon } from '../core/sports.js';
import { Segmented } from './controls.js';
import { confirm, Dialog } from './dialog.js';
import { Notice, toast } from './feedback.js';
import { Icon } from './icon.js';

export const betStatus = {
    Open: { label: 'Abierta', tone: 'info' },
    Won: { label: 'Acertada', tone: 'win' },
    Lost: { label: 'No acertada', tone: 'loss' },
    Void: { label: 'Devuelta', tone: 'draw' },
    Partial: { label: 'Acierto parcial', tone: 'draw' },
    CashedOut: { label: 'Cobrada antes', tone: 'info' },
    Cancelled: { label: 'Cancelada', tone: 'muted' }
};

const legStates = {
    Open: ['clock', 'muted', 'Abierta'],
    Won: ['circle-check', 'win', 'Acertada'],
    HalfWon: ['circle-check', 'win', 'Acertada a medias'],
    Lost: ['circle-x', 'loss', 'No acertada'],
    HalfLost: ['circle-x', 'loss', 'Perdida a medias'],
    Void: ['minus', 'draw', 'Devuelta'],
    DeadHeat: ['circle-check', 'draw', 'Empate']
};

export function ticketLink(bet) {
    return `${location.origin}${bet.wallet === 'Personal' ? '/boleto' : '/app/jugadas'}/${bet.code}`;
}

export function BetCard({ bet, compact, onChange }) {
    const format = useOdds();
    const status = betStatus[bet.status];
    const settled = bet.status !== 'Open';
    const received = bet.payout;

    return html`
        <article class="card bet">
            <header class="bet-header">
                <span class="bet-kind">${bet.kindName}</span>
                <span class=${classes('tag', `is-${status.tone}`)}>${status.label}</span>
                <${Link} to=${`/app/jugadas/${bet.code}`} class="bet-code">${bet.code}</${Link}>
            </header>
            <ul class="bet-legs">
                ${bet.legs.slice(0, compact ? 4 : undefined).map(leg => html`<${BetLeg} key=${leg.selectionId} leg=${leg} />`)}
                ${compact && bet.legs.length > 4 && html`<li class="muted">y ${count(bet.legs.length - 4, 'más', 'más')}</li>`}
            </ul>
            <dl class="bet-figures">
                <div><dt>Jugaste</dt><dd>${number(bet.stake)}</dd></div>
                <div><dt>Cuota</dt><dd class="condensed">${format(bet.odds)}${bet.boostPercent > 0 && html` <small class="win">+${bet.boostPercent} %</small>`}</dd></div>
                ${settled
                    ? html`<div><dt>${received > 0 ? 'Cobraste' : 'Resultado'}</dt><dd class=${classes('condensed', received > bet.stake && 'win')}>${received > 0 ? number(received) : difference(received - bet.stake)}</dd></div>`
                    : html`<div><dt>Cobras</dt><dd class="condensed">${number(bet.potentialPayout)}</dd></div>`}
            </dl>
            ${!settled && !compact && html`<${CashOut} bet=${bet} onChange=${onChange} />`}
        </article>`;
}

export function BetLeg({ leg }) {
    const format = useOdds();
    const [icon, tone, state] = legStates[leg.status] ?? legStates.Open;
    const live = leg.eventStatus === 'Live';
    const played = live || leg.eventStatus === 'Finished';

    return html`
        <li class="bet-leg">
            <${Icon} name=${leg.status === 'Open' ? sportIcon(leg.sportCode) : icon} size=${20} class=${tone} />
            <div class="bet-leg-text">
                <strong>${leg.selectionName}<span class="sr-only">. ${state}</span></strong>
                <span>${leg.marketName}</span>
                <${Link} to=${`/app/eventos/${leg.eventId}`}>${leg.eventName}</${Link}>
                <small>
                    ${live ? html`<span class="live-tag"><span class="live-dot"></span>${leg.clock || 'En vivo'}</span>` : moment(leg.startsAt)}
                    ${played && leg.homeScore !== null && html` · <strong>${leg.homeFirst ? `${leg.homeScore}–${leg.awayScore}` : `${leg.awayScore}–${leg.homeScore}`}</strong>`}
                    ${leg.note && ` · ${leg.note}`}
                </small>
            </div>
            <span class="condensed bet-leg-odds">${format(leg.odds)}</span>
        </li>`;
}

export function CashOut({ bet, onChange }) {
    const [quote, setQuote] = useState(null);
    const [open, setOpen] = useState(false);

    async function refresh() {
        try {
            setQuote(await api.get(`bets/${bet.code}/cashout`));
        } catch {
            setQuote(null);
        }
    }

    useEffect(() => {
        refresh();
        const timer = setInterval(refresh, bet.legs.some(leg => leg.eventStatus === 'Live') ? 8000 : 30000);
        return () => clearInterval(timer);
    }, [bet.code]);

    async function cancel() {
        const accepted = await confirm({ title: 'Cancelar jugada', text: `Se te devuelven ${number(bet.stake)} fichas.`, accept: 'Cancelar jugada', cancel: 'Dejarla' });
        if (!accepted) {
            return;
        }

        try {
            await api.del(`bets/${bet.code}`);
            toast('Jugada cancelada. Tus fichas están de vuelta.', { tone: 'win' });
            refreshWallets();
            onChange?.();
        } catch (error) {
            toast(error.message, { tone: 'loss' });
        }
    }

    const canCancel = bet.canCancelUntil && new Date(bet.canCancelUntil) > new Date();
    return html`
        <div class="bet-actions">
            ${quote?.available
                ? html`<button type="button" class="button is-accept" onClick=${() => setOpen(true)}>Cobrar ahora ${number(quote.value)}</button>`
                : quote?.reason && html`<span class="muted">${quote.reason}</span>`}
            ${canCancel && html`<button type="button" class="button is-ghost" onClick=${cancel}>Cancelar</button>`}
            ${open && html`<${CashOutDialog} bet=${bet} quote=${quote} onClose=${() => { setOpen(false); refresh(); }} onDone=${onChange} />`}
        </div>`;
}

function CashOutDialog({ bet, quote, onClose, onDone }) {
    const [percent, setPercent] = useState(100);
    const [busy, setBusy] = useState(false);
    const [error, setError] = useState(null);
    const value = Math.floor(quote.value * percent / 100);

    async function accept() {
        setBusy(true);
        setError(null);
        try {
            await api.post(`bets/${bet.code}/cashout`, { percent, expectedValue: value });
            toast(`Cobraste ${number(value)} fichas.`, { tone: 'win' });
            refreshWallets();
            onDone?.();
            onClose();
        } catch (failure) {
            setError(failure.message);
            setBusy(false);
        }
    }

    return html`
        <${Dialog} title="Cobrar antes de que termine" size="small" onClose=${onClose} footer=${html`
            <button type="button" class="button is-ghost" onClick=${onClose}>Dejarla correr</button>
            <button type="button" class="button is-accept" disabled=${busy} onClick=${accept}>Cobrar ${number(value)}</button>`}>
            <${Segmented} label="Cuánto cerrar" value=${percent} onChange=${setPercent}
                options=${[25, 50, 75, 100].map(option => ({ value: option, label: option === 100 ? 'Todo' : `${option} %` }))} />
            <dl class="slip-total">
                <div><dt>Recibes ahora</dt><dd class="condensed">${number(value)}</dd></div>
                <div><dt>Sigue en juego</dt><dd>${number(bet.stake - Math.round(bet.stake * percent / 100))}</dd></div>
                <div><dt>Si esperas y aciertas</dt><dd>${number(bet.potentialPayout)}</dd></div>
            </dl>
            ${error && html`<${Notice} tone="loss">${error}</${Notice}>`}
        </${Dialog}>`;
}

export async function reuseBet(code) {
    try {
        const request = await api.get(`bets/${code}/slip`);
        const bet = await api.get(`bets/${code}`);
        const legs = request.legs.map(line => {
            const leg = bet.legs.find(item => item.selectionId === line.selectionId);
            return {
                selectionId: line.selectionId,
                marketId: `copy-${line.selectionId}`,
                eventId: leg.eventId,
                eventName: leg.eventName,
                sportCode: leg.sportCode,
                startsAt: leg.startsAt,
                marketName: leg.marketName,
                selectionName: leg.selectionName,
                line: leg.line,
                odds: line.odds,
                isBanker: line.isBanker,
                onlyListedStarters: line.onlyListedStarters
            };
        });
        loadSlip(request, legs);
    } catch (error) {
        toast(error.message, { tone: 'loss' });
        navigate(`/app/jugadas/${code}`);
    }
}
