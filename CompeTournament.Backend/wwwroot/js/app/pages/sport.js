import { html, useState } from '../core/dom.js';
import { query, useApi } from '../core/api.js';
import { setSearch, useSearch, useTitle } from '../core/router.js';
import { sportIcon } from '../core/sports.js';
import { More, Segmented, Tabs } from '../ui/controls.js';
import { EventList, StarButton } from '../ui/events.js';
import { Empty, Loader } from '../ui/feedback.js';
import { Icon } from '../ui/icon.js';

export const viewKey = 'copa.view';

export default function Sport({ sport }) {
    const search = useSearch();
    const competition = search.get('liga') ?? 'all';
    const [view, setView] = useState(localStorage.getItem(viewKey) ?? 'cards');
    const [size, setSize] = useState(20);
    const sports = useApi('sportsbook/sports');
    const competitions = useApi(`sportsbook/competitions?sport=${sport}`);
    const events = useApi(query('sportsbook/events', { sport, competitionId: competition === 'all' ? null : competition, pageSize: size }));
    const league = competitions.data?.find(item => String(item.id) === competition);
    const name = league?.name ?? sports.data?.find(item => item.code === sport)?.name ?? '';
    const star = league ? { kind: 'Competition', id: league.id } : { kind: 'Sport', id: sport };
    useTitle(name);

    function changeView(value) {
        localStorage.setItem(viewKey, value);
        setView(value);
    }

    return html`
        <header class="page-header">
            <h1 class="page-title"><${Icon} name=${sportIcon(sport)} size=${28} />${name}${name && html`<${StarButton} ...${star} name=${name} />`}</h1>
            <${Segmented} label="Vista" value=${view} onChange=${changeView}
                options=${[{ value: 'cards', label: 'Tarjetas', icon: 'layout-grid' }, { value: 'board', label: 'Pizarra', icon: 'table' }]} />
        </header>
        ${competitions.data?.length > 1 && html`
            <${Tabs} label="Competencia" value=${competition} onChange=${value => setSearch({ liga: value === 'all' ? null : value })}
                options=${[{ value: 'all', label: 'Todas' }, ...competitions.data.map(item => ({ value: String(item.id), label: item.name, count: item.events }))]} />`}
        <${Loader} request=${events} lines=${4} height=${140}>
            ${data => data.items.length === 0
                ? html`<${Empty} icon=${sportIcon(sport)} title="No hay eventos por ahora">Márcalo con la estrella para tenerlo primero en el menú cuando haya.</${Empty}>`
                : html`
                    <${EventList} events=${data.items} view=${view} showCompetition=${competition === 'all'} />
                    <${More} data=${data} loading=${events.loading} onMore=${() => setSize(size + 20)} />`}
        </${Loader}>`;
}
