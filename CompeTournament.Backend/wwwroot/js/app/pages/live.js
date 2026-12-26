import { html, useEffect, useMemo, useState } from '../core/dom.js';
import { useApi } from '../core/api.js';
import { onEvent } from '../core/events.js';
import { Link, useTitle } from '../core/router.js';
import { sportIcon } from '../core/sports.js';
import { Tabs } from '../ui/controls.js';
import { EventCard } from '../ui/events.js';
import { Empty, Loader } from '../ui/feedback.js';
import { Icon } from '../ui/icon.js';

export default function Live() {
    useTitle('En vivo');
    const events = useApi('sportsbook/events?live=true&pageSize=50');
    const sports = useApi('sportsbook/sports');
    const [sport, setSport] = useState('all');

    useEffect(() => onEvent('*', event => {
        const known = events.data?.items.some(item => item.id === event.id);
        if ((event.status === 'Live') !== Boolean(known)) {
            events.reload();
        }
    }), [events.data]);

    const options = useMemo(() => {
        const items = events.data?.items ?? [];
        const names = new Map((sports.data ?? []).map(item => [item.code, item.name]));
        const codes = [...new Set(items.map(item => item.sportCode))];
        return [
            { value: 'all', label: 'Todos', count: items.length },
            ...codes.map(code => ({ value: code, label: names.get(code) ?? code, icon: sportIcon(code), count: items.filter(item => item.sportCode === code).length }))
        ];
    }, [events.data, sports.data]);

    return html`
        <header class="page-header">
            <h1 class="page-title">En vivo</h1>
            <${Link} to="/app/resultados" class="link">Resultados<${Icon} name="chevron-right" size=${16} /></${Link}>
        </header>
        <${Loader} request=${events} lines=${3} height=${160}>
            ${data => data.items.length === 0
                ? html`<${Empty} icon="broadcast" title="Nada en vivo ahora mismo">Vuelve cuando empiece un partido o revisa lo que viene en Inicio.</${Empty}>`
                : html`
                    ${options.length > 2 && html`<${Tabs} label="Deporte" options=${options} value=${sport} onChange=${setSport} />`}
                    <div class="event-list">
                        ${data.items.filter(item => sport === 'all' || item.sportCode === sport).map(event => html`<${EventCard} key=${event.id} event=${event} />`)}
                    </div>`}
        </${Loader}>`;
}
