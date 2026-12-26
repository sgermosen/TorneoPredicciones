import { html, useState } from '../core/dom.js';
import { query, useApi, usePages } from '../core/api.js';
import { useTitle } from '../core/router.js';
import { sportIcon } from '../core/sports.js';
import { More, Tabs } from '../ui/controls.js';
import { EventList } from '../ui/events.js';
import { Empty, Loader } from '../ui/feedback.js';

export default function Races() {
    useTitle('Carreras');
    const [sport, setSport] = useState('all');
    const sports = useApi('sportsbook/sports');
    const races = usePages(query('sportsbook/events', { format: 'Field', sport: sport === 'all' ? null : sport }));
    const options = (sports.data ?? [])
        .filter(item => item.format === 'Field' && item.live + item.upcoming > 0)
        .map(item => ({ value: item.code, label: item.name, icon: sportIcon(item.code), count: item.live + item.upcoming }));

    return html`
        <h1 class="page-title">Carreras</h1>
        ${options.length > 1 && html`<${Tabs} label="Tipo de carrera" value=${sport} onChange=${setSport} options=${[{ value: 'all', label: 'Todas' }, ...options]} />`}
        <${Loader} request=${races} lines=${3} height=${180}>
            ${data => data.items.length === 0
                ? html`<${Empty} icon="horse" title="No hay carreras programadas">Aquí salen hipismo, Fórmula 1, ciclismo, atletismo y más.</${Empty}>`
                : html`
                    <${EventList} events=${data.items} />
                    <${More} request=${races} />`}
        </${Loader}>`;
}
