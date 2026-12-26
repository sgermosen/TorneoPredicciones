import { html, classes, useMemo, useState } from '../core/dom.js';
import { query, useApi, usePages } from '../core/api.js';
import { count, day, dayRange, moveDay, time, today, useOdds } from '../core/format.js';
import { Link, setSearch, useSearch, useTitle } from '../core/router.js';
import { sides, sportIcon } from '../core/sports.js';
import { Cloth, TeamBadge } from '../ui/badge.js';
import { More, Tabs } from '../ui/controls.js';
import { EventStatus } from '../ui/events.js';
import { Empty, Loader } from '../ui/feedback.js';
import { Icon } from '../ui/icon.js';

export default function Results() {
    useTitle('Resultados');
    const date = useSearch().get('fecha') ?? today();
    const [sport, setSport] = useState('all');
    const events = usePages(query('sportsbook/events', { finished: true, ...dayRange(date) }), 50);
    const codes = useMemo(() => [...new Set(events.data?.items.map(item => item.sportCode))], [events.data]);
    const chosen = codes.includes(sport) ? sport : 'all';

    return html`
        <header class="page-header">
            <h1 class="page-title">Resultados</h1>
            <${DayPicker} value=${date} onChange=${value => setSearch({ fecha: value === today() ? null : value })} />
        </header>
        <${Loader} request=${events} lines=${5} height=${84}>
            ${data => data.items.length === 0
                ? html`
                    <${Empty} icon="clipboard-list" title=${date === today() ? 'Todavía no hay resultados hoy' : 'No hubo eventos ese día'}
                        action=${html`<button type="button" class="button is-ghost" onClick=${() => setSearch({ fecha: moveDay(date, -1) })}>Ver el día anterior</button>`} />`
                : html`
                    ${codes.length > 1 && html`<${SportTabs} events=${data.items} codes=${codes} value=${chosen} onChange=${setSport} />`}
                    ${byCompetition(data.items.filter(item => chosen === 'all' || item.sportCode === chosen)).map(group => html`
                        <section key=${group.id} class="result-group">
                            <h2 class="result-competition"><${Icon} name=${sportIcon(group.sportCode)} size=${18} />${group.name}</h2>
                            <ul>${group.events.map(event => html`<${Result} key=${event.id} event=${event} />`)}</ul>
                        </section>`)}
                    <${More} request=${events} />`}
        </${Loader}>
        <p class="page-end"><${Link} to="/app/cuotas" class="link">¿Se cumplen las cuotas?<${Icon} name="chevron-right" size=${16} /></${Link}></p>`;
}

function DayPicker({ value, onChange }) {
    const last = value >= today();
    return html`
        <div class="day-picker">
            <button type="button" class="icon-button" aria-label="Día anterior" onClick=${() => onChange(moveDay(value, -1))}><${Icon} name="chevron-left" /></button>
            <label><span>${day(`${value}T12:00:00`)}</span><input type="date" class="input" aria-label="Elegir el día" value=${value} max=${today()} onChange=${event => event.target.value && onChange(event.target.value)} /></label>
            <button type="button" class="icon-button" aria-label="Día siguiente" disabled=${last} onClick=${() => onChange(moveDay(value, 1))}><${Icon} name="chevron-right" /></button>
        </div>`;
}

function SportTabs({ events, codes, value, onChange }) {
    const sports = useApi('sportsbook/sports');
    const options = codes.map(code => ({
        value: code,
        label: sports.data?.find(item => item.code === code)?.name ?? '',
        icon: sportIcon(code),
        count: events.filter(event => event.sportCode === code).length
    }));

    return html`<${Tabs} label="Deporte" value=${value} onChange=${onChange} options=${[{ value: 'all', label: 'Todos', count: events.length }, ...options]} />`;
}

function byCompetition(events) {
    const groups = new Map();
    events.forEach(event => {
        const group = groups.get(event.competitionId) ?? { id: event.competitionId, name: event.competition, sportCode: event.sportCode, events: [] };
        group.events.push(event);
        groups.set(event.competitionId, group);
    });
    return [...groups.values()];
}

function Result({ event }) {
    const cancelled = event.status === 'Cancelled';
    return html`
        <li>
            <${Link} to=${`/app/eventos/${event.id}`} class="result">
                <span class="result-time">${time(event.startsAt)}${cancelled && html`<${EventStatus} event=${event} />`}${event.isVirtual && html`<span class="tag is-info">Simulado</span>`}</span>
                ${event.format === 'Field' ? html`<${Podium} event=${event} />` : html`<${Score} event=${event} cancelled=${cancelled} />`}
                <${Icon} name="chevron-right" size=${18} />
            </${Link}>
        </li>`;
}

function Score({ event, cancelled }) {
    const best = Math.max(event.homeScore, event.awayScore);
    const margin = Math.abs(event.homeScore - event.awayScore);

    return html`
        <span class="result-sides">
            ${sides(event).map(row => {
                const won = !cancelled && margin > 0 && row.score === best;
                return html`
                    <span key=${row.side} class=${classes('result-side', won && 'is-winner')}>
                        <${TeamBadge} team=${row.team} size=${24} />
                        <span>${row.team?.name}${won && html`<span class="sr-only">, ganó</span>`}</span>
                        <strong>${cancelled ? '—' : row.score}</strong>
                    </span>`;
            })}
        </span>
        <span class="result-notes">
            ${cancelled ? 'Las jugadas se devolvieron' : html`<span>${margin === 0 ? 'Empate' : `Por ${margin}`}</span><span>Total ${event.homeScore + event.awayScore}</span>`}
        </span>`;
}

function Podium({ event }) {
    const format = useOdds();
    const winner = event.mainMarkets.find(market => market.type === 'RaceWinner')?.selections;

    return html`
        <span class="result-sides">
            <strong class="result-race">${event.name}</strong>
            ${event.finishers.map(entrant => {
                const paid = entrant.position === 1 && winner?.find(selection => selection.entrantId === entrant.id);
                return html`
                    <span key=${entrant.id} class=${classes('result-side', entrant.position === 1 && 'is-winner')}>
                        <span class="result-position">${entrant.position}.º</span>
                        <${Cloth} number=${entrant.number} label=${entrant.interest} plain=${event.sportCode !== 'horse_racing'} />
                        <span>${entrant.name}</span>
                        ${paid && html`<strong>${format(paid.odds)}</strong>`}
                    </span>`;
            })}
        </span>
        <span class="result-notes">${count(event.entrantsCount, 'participante', 'participantes')}</span>`;
}
