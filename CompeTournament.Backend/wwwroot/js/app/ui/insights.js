import { html, classes } from '../core/dom.js';
import { useApi } from '../core/api.js';
import { count, day, share } from '../core/format.js';
import { Link } from '../core/router.js';
import { sides } from '../core/sports.js';
import { TeamBadge } from './badge.js';
import { BarList } from './chart.js';
import { Empty, Loader } from './feedback.js';

const results = {
    Won: { letter: 'G', name: 'Ganó', tone: 'win' },
    Drawn: { letter: 'E', name: 'Empató', tone: 'draw' },
    Lost: { letter: 'P', name: 'Perdió', tone: 'loss' }
};

export function useInsights(id) {
    return useApi(`sportsbook/events/${id}/insights`);
}

export function MatchInsights({ event }) {
    const request = useInsights(event.id);
    const rows = sides(event);

    return html`
        <${Loader} request=${request} lines=${2} height=${160}>
            ${data => {
                const forms = rows.map(row => ({ ...row, past: row.side === 'HOME' ? data.homeForm : data.awayForm }));
                const empty = forms.every(form => form.past.length === 0) && data.trends.length === 0;
                return empty
                    ? html`<${Empty} icon="chart-bar" title="Todavía no hay historia">Cuando estos equipos jueguen aquí verás su racha y sus duelos anteriores.</${Empty}>`
                    : html`
                        <div class="insight-grid">
                            ${forms.map(form => html`<${TeamForm} key=${form.side} form=${form} />`)}
                        </div>
                        ${data.headToHead.length > 0 && html`<${HeadToHead} event=${event} items=${data.headToHead} />`}
                        <${Trends} items=${data.trends} />`;
            }}
        </${Loader}>`;
}

function TeamForm({ form }) {
    return html`
        <section class="card insight">
            <header class="insight-head">
                <${TeamBadge} team=${form.team} size=${28} />
                <h3>${form.team?.name}</h3>
                <span class="form-marks">
                    ${form.past.map(item => html`<abbr key=${item.eventId} class=${classes('form-mark', `is-${results[item.result].tone}`)} title=${results[item.result].name}>${results[item.result].letter}</abbr>`)}
                </span>
            </header>
            ${form.past.length === 0
                ? html`<p class="muted">Sin partidos anteriores.</p>`
                : html`
                    <ul class="past">
                        ${form.past.map(item => html`
                            <li key=${item.eventId}>
                                <time datetime=${item.startsAt}>${day(item.startsAt)}</time>
                                <${Link} to=${`/app/eventos/${item.eventId}`}>${item.atHome ? 'contra' : 'en casa de'} ${item.opponent}</${Link}>
                                <strong>${item.score}-${item.opponentScore}</strong>
                            </li>`)}
                    </ul>`}
        </section>`;
}

function HeadToHead({ event, items }) {
    const won = items.filter(item => item.result === 'Won').length;
    const lost = items.filter(item => item.result === 'Lost').length;
    return html`
        <section class="card insight">
            <h3>Entre ellos</h3>
            <p class="muted">En ${count(items.length, 'partido', 'partidos')}: ${event.home?.name} ganó ${won}, ${event.away?.name} ganó ${lost}${items.length - won - lost > 0 ? ` y empataron ${items.length - won - lost}` : ''}.</p>
            <ul class="past">
                ${items.map(item => html`
                    <li key=${item.eventId}>
                        <time datetime=${item.startsAt}>${day(item.startsAt)}</time>
                        <${Link} to=${`/app/eventos/${item.eventId}`}>${event.home?.name}</${Link}>
                        <strong>${item.score}-${item.opponentScore}</strong>
                    </li>`)}
            </ul>
        </section>`;
}

export function Trends({ items }) {
    return items.length > 0 && html`
        <section class="card insight">
            <h3>Cómo juega la gente</h3>
            ${items.map(market => html`
                <div class="trend" key=${market.marketId}>
                    <p><strong>${market.name}</strong> <span class="muted">${count(market.players, 'persona', 'personas')}</span></p>
                    <${BarList} label=${`Reparto de jugadas: ${market.name}`} formatValue=${share}
                        rows=${market.selections.map(selection => ({ name: selection.name, value: selection.share }))} />
                </div>`)}
        </section>`;
}

export function LastRuns({ form }) {
    if (!form) {
        return null;
    }

    return html`<small>${form.starts === 0
        ? 'Primera vez aquí'
        : `Últimas: ${form.lastPositions.map(position => (position ? `${position}.º` : 'no llegó')).join(', ')} · ganó ${form.wins} de ${form.starts}`}</small>`;
}
