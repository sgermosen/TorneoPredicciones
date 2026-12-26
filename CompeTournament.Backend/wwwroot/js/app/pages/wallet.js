import { html, classes, useState } from '../core/dom.js';
import { query, useApi } from '../core/api.js';
import { difference, moment, number } from '../core/format.js';
import { Link, pathForReference, useTitle } from '../core/router.js';
import { session$ } from '../core/session.js';
import { useStore } from '../core/store.js';
import { More } from '../ui/controls.js';
import { Empty, Loader } from '../ui/feedback.js';
import { Icon } from '../ui/icon.js';

const reasons = {
    BetPlaced: 'Jugada',
    BetWon: 'Cobro',
    BetRefund: 'Devolución',
    CashOut: 'Cobro anticipado',
    PoolStake: 'Fondo',
    PoolWon: 'Cobro de fondo',
    PoolRefund: 'Devolución de fondo',
    ChallengeStake: 'Reto',
    ChallengeWon: 'Reto ganado',
    ChallengeRefund: 'Devolución de reto',
    ContestEntry: 'Entrada a torneo',
    ContestPrize: 'Premio de torneo',
    ContestRefund: 'Devolución de torneo'
};

export default function Wallet() {
    useTitle('Billetera');
    const { wallets, points } = useStore(session$);
    const all = [...wallets, ...points];
    const [chosen, setChosen] = useState('Personal:0');
    const [size, setSize] = useState(30);
    const [kind, scopeId] = chosen.split(':');
    const entries = useApi(query('wallet/entries', { kind, scopeId, pageSize: size }));

    return html`
        <h1 class="page-title">Billetera</h1>
        <p class="muted">Las fichas son para jugar. Los puntos se ganan jugando y se cambian por premios de tu grupo o adornos; nunca se apuestan. Ninguno tiene valor en dinero.</p>
        <ul class="wallets">
            ${all.map(wallet => {
                const key = `${wallet.kind}:${wallet.scopeId}`;
                const isPoints = wallet.kind.endsWith('Points');
                return html`
                    <li key=${key}>
                        <button type="button" class=${classes('wallet-card', key === chosen && 'is-selected')} aria-pressed=${key === chosen ? 'true' : 'false'} onClick=${() => { setChosen(key); setSize(30); }}>
                            <${Icon} name=${isPoints ? 'award' : 'coins'} />
                            <span>${wallet.name}</span>
                            <strong class="condensed">${number(wallet.balance)}</strong>
                            <small>${isPoints ? 'puntos' : 'fichas'}</small>
                        </button>
                    </li>`;
            })}
        </ul>
        <h2 class="section-title">Movimientos</h2>
        <${Loader} request=${entries} lines=${5} height=${56}>
            ${data => data.items.length === 0
                ? html`<${Empty} icon="history" title="Sin movimientos">Lo que ganes, juegues o recibas aparecerá aquí.</${Empty}>`
                : html`
                    <ul class="ledger">
                        ${data.items.map(entry => html`<${Entry} key=${entry.id} entry=${entry} />`)}
                    </ul>
                    <${More} data=${data} loading=${entries.loading} onMore=${() => setSize(size + 30)} />`}
        </${Loader}>`;
}

function Entry({ entry }) {
    const path = pathForReference(entry.reference);
    const label = reasons[entry.reason];

    return html`
        <li>
            <span class="ledger-text">
                <strong>${label && entry.description ? `${label}: ${entry.description.charAt(0).toLowerCase()}${entry.description.slice(1)}` : entry.description || label}</strong>
                <small>${moment(entry.createdAt)}${path && html` · <${Link} to=${path}>Ver detalle</${Link}>`}</small>
            </span>
            <span class="ledger-amount"><strong class=${classes('condensed', entry.amount > 0 && 'win')}>${difference(entry.amount)}</strong><small>Quedan ${number(entry.balanceAfter)}</small></span>
        </li>`;
}
