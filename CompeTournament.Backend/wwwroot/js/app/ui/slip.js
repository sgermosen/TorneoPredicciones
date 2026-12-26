import { html, classes, useEffect, useRef, useState } from '../core/dom.js';
import { count, formatLine, moment, number, share, useOdds } from '../core/format.js';
import { Link } from '../core/router.js';
import { findWallet, session$ } from '../core/session.js';
import { acceptOdds, changeLeg, clearSlip, isSeveralSingles, place, removeLeg, slip$ } from '../core/slip.js';
import { sportIcon } from '../core/sports.js';
import { useStore } from '../core/store.js';
import { AmountInput, Segmented, Switch } from './controls.js';
import { Dialog } from './dialog.js';
import { Empty, Notice } from './feedback.js';
import { Icon } from './icon.js';
import { BetCard } from './bets.js';

const quickAmounts = [100, 500, 1000];

const kinds = [
    { value: 'Single', label: 'Directa', min: 1 },
    { value: 'Combo', label: 'Combinada', min: 2 },
    { value: 'System', label: 'Sistema', min: 3 },
    { value: 'Teaser', label: 'Teaser', min: 2 },
    { value: 'Conditional', label: 'Condicional', min: 2 },
    { value: 'Reverse', label: 'Reversa', min: 2 }
];

const explanations = {
    Combo: 'Tienen que acertar todas. Las cuotas se multiplican.',
    System: 'Se arman varias combinadas con tus jugadas: puedes fallar alguna y cobrar algo.',
    Teaser: 'Mueves la línea a tu favor en cada jugada a cambio de una cuota menor.',
    Conditional: 'Va una detrás de otra: si la primera acierta, su monto pasa a la siguiente.',
    Reverse: 'Dos condicionales en ambos sentidos. Se juega el doble.'
};

export function SlipPanel() {
    const slip = useStore(slip$);
    const session = useStore(session$);
    const format = useOdds();

    if (slip.receipts) {
        return html`<${Receipts} receipts=${slip.receipts} pending=${slip.legs.length} />`;
    }

    if (slip.legs.length === 0) {
        return html`
            <${Empty} icon="ticket" title="Tu boleto está vacío">
                Toca una cuota para agregarla. Puedes jugar una sola o unir varias.
            </${Empty}>`;
    }

    const several = isSeveralSingles(slip);
    const answers = several ? Object.values(slip.quotes) : [slip.quote].filter(Boolean);
    const problems = answers.flatMap(answer => answer.problems);
    const moved = problems.some(problem => problem.code === 'OddsChanged');
    const general = [...new Map(problems.filter(problem => !problem.selectionId && problem.code !== 'OddsChanged').map(problem => [problem.message, problem])).values()];
    const wallet = findWallet(session.wallets, slip.wallet.kind, slip.wallet.scopeId);
    const total = answers.reduce((sum, answer) => sum + answer.totalStake, 0);
    const payout = answers.reduce((sum, answer) => sum + answer.potentialPayout, 0);
    const ready = answers.length === (several ? slip.legs.length : 1) && answers.every(answer => answer.canPlace);
    const live = answers.some(answer => answer.isLive);

    return html`
        <div class="slip">
            <div class="slip-top">
                <${KindPicker} slip=${slip} />
                <button type="button" class="link is-quiet" onClick=${clearSlip}>Vaciar</button>
            </div>
            ${explanations[slip.kind] && html`<p class="slip-help">${explanations[slip.kind]}</p>`}
            <ul class="slip-legs">
                ${slip.legs.map(leg => {
                    const answer = several ? slip.quotes[leg.selectionId] : slip.quote;
                    return html`<${SlipLeg} key=${leg.selectionId} leg=${leg} slip=${slip} several=${several}
                        quoted=${answer?.legs.find(item => item.selectionId === leg.selectionId)}
                        problem=${problems.find(item => item.selectionId === leg.selectionId)} />`;
                })}
            </ul>
            ${slip.kind === 'System' && html`<${SystemPicker} slip=${slip} />`}
            ${slip.kind === 'Teaser' && html`<${TeaserPicker} slip=${slip} />`}
            ${slip.kind === 'Conditional' && html`
                <${Switch} label="Seguir si queda en empate" hint="Si una jugada se devuelve, el monto pasa a la siguiente." checked=${slip.continueOnTie} onChange=${continueOnTie => slip$.set({ continueOnTie })} />`}
            ${!several && html`<${StakeBox} slip=${slip} quote=${slip.quote} />`}
            ${several && html`<${EqualStake} slip=${slip} />`}
            <${WalletPicker} wallets=${session.wallets} wallet=${wallet} />
            <${Options} slip=${slip} />
            ${general.map(problem => html`<${Notice} key=${problem.message} tone="warn">${problem.message}</${Notice}>`)}
            ${slip.error && html`<${Notice} tone="loss">${slip.error}</${Notice}>`}
            <dl class="slip-total">
                ${!several && slip.quote && html`<div><dt>Cuota</dt><dd class="condensed">${format(slip.quote.odds)}</dd></div>`}
                ${!several && slip.quote?.lines > 1 && html`<div><dt>${count(slip.quote.lines, 'combinación', 'combinaciones')}</dt><dd>${number(slip.quote.stake)} cada una</dd></div>`}
                ${!several && slip.quote?.winChance > 0 && html`<div><dt>Probabilidad estimada</dt><dd>${share(slip.quote.winChance)}</dd></div>`}
                <div><dt>Juegas</dt><dd>${number(total)}</dd></div>
            </dl>
            <div class="slip-foot">
                <p class="slip-payout"><span>Cobras si aciertas</span><strong class="condensed">${number(payout)}</strong></p>
                ${moved
                    ? html`<button type="button" class="button is-accept is-wide" onClick=${acceptOdds}>Aceptar cuotas nuevas</button>`
                    : html`
                        <button type="button" class="button is-primary is-wide" disabled=${!ready || slip.quoting || slip.placing} onClick=${place}>
                            ${slip.placing ? (live ? 'Confirmando en vivo…' : 'Registrando…') : `Jugar ${number(total)} fichas`}
                        </button>`}
                <p class="slip-legal">Las fichas no tienen valor en dinero. <${Link} to="/app/control" class="link is-quiet">Mis límites</${Link}></p>
            </div>
        </div>`;
}

function KindPicker({ slip }) {
    const options = kinds.filter(kind => slip.legs.length >= kind.min);
    return html`
        <label class="select-inline">
            <span class="sr-only">Tipo de jugada</span>
            <select value=${slip.kind} onChange=${event => slip$.set({ kind: event.target.value, folds: [], teaserPoints: 0 })}>
                ${options.map(kind => html`<option key=${kind.value} value=${kind.value}>${kind.value === 'Single' && slip.legs.length > 1 ? `Directas (${slip.legs.length})` : kind.label}</option>`)}
            </select>
            <${Icon} name="chevron-down" size=${16} />
        </label>`;
}

function SlipLeg({ leg, slip, quoted, problem, several }) {
    const format = useOdds();
    const odds = quoted?.odds ?? leg.odds;
    const changed = quoted && Math.abs(quoted.odds - leg.odds) > 0.0001;
    const answer = several ? slip.quotes[leg.selectionId] : null;

    return html`
        <li class=${classes('slip-leg', problem && 'has-problem')}>
            <div class="slip-leg-main">
                <${Icon} name=${sportIcon(leg.sportCode)} size=${18} />
                <div class="slip-leg-text">
                    <strong>${leg.selectionName}</strong>
                    <span>${leg.marketName}${slip.kind === 'Teaser' && quoted?.line !== undefined && quoted?.line !== leg.line ? ` · línea ${formatLine(quoted.line, true)}` : ''}</span>
                    <${Link} to=${`/app/eventos/${leg.eventId}`} class="slip-leg-event">${leg.eventName}</${Link}>
                    <small>${moment(leg.startsAt)}</small>
                </div>
                <div class="slip-leg-odds">
                    ${changed && html`<s>${format(leg.odds)}</s>`}
                    <span class=${classes('condensed', changed && (quoted.odds > leg.odds ? 'is-up' : 'is-down'))}>${format(odds)}</span>
                </div>
                <button type="button" class="icon-button is-small" aria-label=${`Quitar ${leg.selectionName}`} onClick=${() => removeLeg(leg.selectionId)}><${Icon} name="x" size=${16} /></button>
            </div>
            ${problem && problem.code !== 'OddsChanged' && html`<p class="slip-leg-problem">${problem.message}</p>`}
            ${quoted?.homeStarter && html`
                <${Switch} label="Solo con los abridores anunciados" hint=${`${quoted.awayStarter ?? '—'} y ${quoted.homeStarter}`} checked=${leg.onlyListedStarters} onChange=${onlyListedStarters => changeLeg(leg.selectionId, { onlyListedStarters })} />`}
            ${slip.kind === 'System' && html`
                <${Switch} label="Fija" hint="Va en todas las combinaciones." checked=${leg.isBanker} onChange=${isBanker => changeLeg(leg.selectionId, { isBanker })} />`}
            ${several && html`
                <div class="slip-leg-stake">
                    <${AmountInput} aria-label=${`Fichas para ${leg.selectionName}`} value=${slip.stakes[leg.selectionId] ?? slip.stake}
                        onChange=${stake => slip$.set(state => ({ stakes: { ...state.stakes, [leg.selectionId]: stake } }))} />
                    <span>Cobras <strong>${number(answer?.potentialPayout)}</strong></span>
                </div>`}
        </li>`;
}

function StakeBox({ slip, quote }) {
    return html`
        <div class="stake">
            <label class="stake-field">
                <span>Fichas${slip.kind === 'System' ? ' por combinación' : ''}</span>
                <${AmountInput} value=${slip.stake} onChange=${stake => slip$.set({ stake })} />
            </label>
            <${QuickAmounts} onAdd=${amount => slip$.set(state => ({ stake: (state.stake || 0) + amount }))} />
            ${quote && html`<p class="field-hint">De ${number(quote.minStake)} a ${number(quote.maxStake)} fichas</p>`}
        </div>`;
}

function EqualStake({ slip }) {
    return html`
        <div class="stake is-inline">
            <span class="muted">Sumar a todas</span>
            <${QuickAmounts} onAdd=${amount => slip$.set(state => ({
                stakes: Object.fromEntries(state.legs.map(leg => [leg.selectionId, (state.stakes[leg.selectionId] ?? state.stake ?? 0) + amount]))
            }))} />
        </div>`;
}

function QuickAmounts({ onAdd }) {
    return html`
        <div class="quick">
            ${quickAmounts.map(amount => html`<button type="button" key=${amount} class="chip" onClick=${() => onAdd(amount)}>+${number(amount)}</button>`)}
        </div>`;
}

function WalletPicker({ wallets, wallet }) {
    const slip = useStore(slip$, state => state.wallet);
    if (wallets.length < 2) {
        return html`<p class="wallet-line"><${Icon} name="coins" size=${18} /><span>Mis fichas</span><strong>${number(wallet?.balance)}</strong></p>`;
    }

    return html`
        <label class="wallet-line">
            <${Icon} name="coins" size=${18} />
            <span class="sr-only">Billetera</span>
            <select value=${`${slip.kind}:${slip.scopeId}`} onChange=${event => {
                const [kind, scopeId] = event.target.value.split(':');
                slip$.set({ wallet: { kind, scopeId: Number(scopeId) } });
            }}>
                ${wallets.map(item => html`<option key=${`${item.kind}:${item.scopeId}`} value=${`${item.kind}:${item.scopeId}`}>${item.name}</option>`)}
            </select>
            <strong>${number(wallet?.balance)}</strong>
        </label>`;
}

function SystemPicker({ slip }) {
    const options = slip.quote?.systems ?? [];
    const chosen = JSON.stringify(slip.folds);
    return html`
        <div class="system">
            <p class="muted">¿Cómo se combinan?</p>
            <div class="quick">
                ${options.map(option => html`
                    <button type="button" key=${option.name} class=${classes('chip', JSON.stringify(option.folds) === chosen && 'is-selected')}
                            aria-pressed=${JSON.stringify(option.folds) === chosen ? 'true' : 'false'} onClick=${() => slip$.set({ folds: option.folds })}>
                        ${option.name} <small>×${option.lines}</small>
                    </button>`)}
            </div>
        </div>`;
}

const teaserPoints = { american_football: [6, 6.5, 7], basketball: [4, 4.5, 5] };

function TeaserPicker({ slip }) {
    const points = teaserPoints[slip.legs[0]?.sportCode] ?? [];
    useEffect(() => {
        if (points.length > 0 && !points.includes(slip.teaserPoints)) {
            slip$.set({ teaserPoints: points[0] });
        }
    }, [slip.legs]);

    return points.length > 0 && html`
        <${Segmented} label="Puntos a mover" value=${slip.teaserPoints} onChange=${value => slip$.set({ teaserPoints: value })}
            options=${points.map(value => ({ value, label: `${formatLine(value)} puntos` }))} />`;
}

function Options({ slip }) {
    const [open, setOpen] = useState(false);
    return html`
        <div class="slip-options">
            <button type="button" class="link is-quiet" aria-expanded=${open ? 'true' : 'false'} onClick=${() => setOpen(!open)}>
                Opciones de la jugada<${Icon} name=${open ? 'chevron-up' : 'chevron-down'} size=${16} />
            </button>
            ${open && html`
                <${Segmented} label="Si cambia la cuota" value=${slip.oddsPolicy} onChange=${oddsPolicy => slip$.set({ oddsPolicy })}
                    options=${[{ value: 'Exact', label: 'Preguntar' }, { value: 'Better', label: 'Aceptar si mejora' }, { value: 'Any', label: 'Aceptar siempre' }]} />
                <${Switch} label="Mostrar esta jugada a mis amistades" checked=${slip.isShared} onChange=${isShared => slip$.set({ isShared })} />`}
        </div>`;
}

function Receipts({ receipts, pending }) {
    const heading = useRef(null);
    useEffect(() => heading.current?.focus(), []);
    return html`
        <div class="slip">
            <div class="receipt-head">
                <${Icon} name="circle-check" size=${28} />
                <h3 tabindex="-1" ref=${heading}>${receipts.length === 1 ? 'Jugada registrada' : `${receipts.length} jugadas registradas`}</h3>
            </div>
            ${pending > 0 && html`<${Notice} tone="warn">${count(pending, 'jugada quedó', 'jugadas quedaron')} sin registrar en tu boleto.</${Notice}>`}
            ${receipts.map(bet => html`<${BetCard} key=${bet.code} bet=${bet} compact />`)}
            <div class="button-row">
                <${Link} to="/app/jugadas" class="button is-ghost" onClick=${() => slip$.set({ open: false })}>Mis jugadas</${Link}>
                <button type="button" class="button is-primary" onClick=${() => slip$.set({ receipts: null, open: pending > 0 })}>Seguir</button>
            </div>
        </div>`;
}

export function SlipBar() {
    const slip = useStore(slip$);
    const format = useOdds();
    if (slip.legs.length === 0 && !slip.receipts) {
        return null;
    }

    const odds = slip.kind !== 'Single' || slip.legs.length === 1 ? slip.quote?.odds : null;
    return html`
        <button type="button" class="slip-bar" onClick=${() => slip$.set({ open: true })}>
            <span class="slip-bar-count">${slip.legs.length || slip.receipts.length}</span>
            <span class="slip-bar-text">${slip.receipts ? 'Jugada registrada' : slip.legs.length === 1 ? slip.legs[0].selectionName : kinds.find(kind => kind.value === slip.kind).label}</span>
            ${odds > 1 && html`<strong class="condensed">${format(odds)}</strong>`}
            <${Icon} name="chevron-up" size=${18} />
        </button>`;
}

export function SlipSheet() {
    const open = useStore(slip$, state => state.open);
    return open && html`
        <${Dialog} title="Boleto" size="sheet" onClose=${() => slip$.set({ open: false })}>
            <${SlipPanel} />
        </${Dialog}>`;
}
