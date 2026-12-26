import { html, useState } from '../core/dom.js';
import { query, useApi } from '../core/api.js';
import { Link, setSearch, useSearch, useTitle } from '../core/router.js';
import { More, Tabs } from '../ui/controls.js';
import { BetCard } from '../ui/bets.js';
import { Empty, Loader } from '../ui/feedback.js';

export default function Bets() {
    useTitle('Mis jugadas');
    const settled = useSearch().get('ver') === 'liquidadas';
    const [size, setSize] = useState(20);
    const bets = useApi(query('bets', { open: settled ? 'false' : 'true', pageSize: size }));

    return html`
        <h1 class="page-title">Mis jugadas</h1>
        <${Tabs} label="Estado" value=${settled ? 'settled' : 'open'} onChange=${value => { setSize(20); setSearch({ ver: value === 'settled' ? 'liquidadas' : null }); }}
            options=${[{ value: 'open', label: 'Abiertas', count: settled ? 0 : bets.data?.total }, { value: 'settled', label: 'Liquidadas' }]} />
        <${Loader} request=${bets} lines=${3} height=${180}>
            ${data => data.items.length === 0
                ? html`
                    <${Empty} icon="ticket" title=${settled ? 'Todavía no tienes jugadas liquidadas' : 'No tienes jugadas abiertas'}
                        action=${html`<${Link} to="/app" class="button is-primary">Ver eventos</${Link}>`}>
                        ${settled ? 'Cuando termine un evento, su resultado aparecerá aquí.' : 'Elige una cuota y arma tu primer boleto.'}
                    </${Empty}>`
                : html`
                    <div class="bet-list">${data.items.map(bet => html`<${BetCard} key=${bet.code} bet=${bet} onChange=${bets.reload} />`)}</div>
                    <${More} data=${data} loading=${bets.loading} onMore=${() => setSize(size + 20)} />`}
        </${Loader}>`;
}
