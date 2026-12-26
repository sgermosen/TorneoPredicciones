import { html, useState } from '../core/dom.js';
import { query, useApi, usePages } from '../core/api.js';
import { fullDate, time } from '../core/format.js';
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
    const sports = useApi('sportsbook/sports');
    const competitions = useApi(`sportsbook/competitions?sport=${sport}`);
    const events = usePages(query('sportsbook/events', { sport, competitionId: competition === 'all' ? null : competition }));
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
            <div class="page-tools">
                ${view === 'board' && events.data?.items.length > 0 && html`<button type="button" class="icon-button" aria-label="Imprimir la pizarra" onClick=${() => window.print()}><${Icon} name="printer" /></button>`}
                <${Segmented} label="Vista" value=${view} onChange=${changeView}
                    options=${[{ value: 'cards', label: 'Tarjetas', icon: 'layout-grid' }, { value: 'board', label: 'Pizarra', icon: 'table' }]} />
            </div>
        </header>
        <p class="print-only">Copa Amistosa · ${fullDate(new Date())}, ${time(new Date())} · Las cuotas pueden cambiar · Juego social sin valor monetario</p>
        ${competitions.data?.length > 1 && html`
            <${Tabs} label="Competencia" value=${competition} onChange=${value => setSearch({ liga: value === 'all' ? null : value })}
                options=${[{ value: 'all', label: 'Todas' }, ...competitions.data.map(item => ({ value: String(item.id), label: item.name, count: item.events }))]} />`}
        <${Loader} request=${events} lines=${4} height=${140}>
            ${data => data.items.length === 0
                ? html`<${Empty} icon=${sportIcon(sport)} title="No hay eventos por ahora">Márcalo con la estrella para tenerlo primero en el menú cuando haya.</${Empty}>`
                : html`
                    <${EventList} events=${data.items} view=${view} showCompetition=${competition === 'all'} />
                    <${More} request=${events} />`}
        </${Loader}>`;
}
