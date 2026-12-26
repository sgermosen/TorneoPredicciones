import { html, classes } from '../core/dom.js';
import { day, formatLine, moment, time } from '../core/format.js';
import { isClosed, useLiveEvent } from '../core/events.js';
import { Link } from '../core/router.js';
import { boardCode, runnerNumber, sides, sportIcon } from '../core/sports.js';
import { useStore } from '../core/store.js';
import { favorites$, toggleFavorite } from '../core/favorites.js';
import { Cloth, TeamBadge } from './badge.js';
import { Countdown } from './controls.js';
import { Icon } from './icon.js';
import { OddsButton } from './odds.js';
import { QuickEntry } from './quick.js';

export function EventStatus({ event, onlyTime }) {
    if (event.status === 'Live') {
        return html`<span class="live-tag"><span class="live-dot" aria-hidden="true"></span>${event.clock || 'En vivo'}</span>`;
    }

    if (event.status === 'Finished') {
        return html`<span class="tag">Final</span>`;
    }

    if (event.status === 'Postponed') {
        return html`<span class="tag is-draw">Pospuesto</span>`;
    }

    if (event.status === 'Cancelled') {
        return html`<span class="tag is-loss">Cancelado</span>`;
    }

    if (isClosed(event)) {
        return html`<span class="tag is-draw">Por empezar</span>`;
    }

    return html`<time datetime=${event.startsAt}>${onlyTime ? time(event.startsAt) : moment(event.startsAt)}</time>`;
}

export function StarButton({ kind, id, name }) {
    const marked = useStore(favorites$, state => state.keys.has(`${kind}:${id}`));
    return html`
        <button type="button" class=${classes('icon-button', 'star', marked && 'is-on')} aria-pressed=${marked ? 'true' : 'false'}
                aria-label=${marked ? `Quitar ${name} de favoritos` : `Agregar ${name} a favoritos`} onClick=${() => toggleFavorite(kind, id, name)}>
            <${Icon} name=${marked ? 'star-filled' : 'star'} size=${18} />
        </button>`;
}

export function EventCard({ event: initial, showCompetition = true, onlyTime }) {
    const event = useLiveEvent(initial);
    return event.format === 'Field'
        ? html`<${FieldCard} event=${event} onlyTime=${onlyTime} />`
        : html`<${MatchCard} event=${event} showCompetition=${showCompetition} onlyTime=${onlyTime} />`;
}

function MatchCard({ event, showCompetition, onlyTime }) {
    const rows = sides(event);
    const showScore = event.status === 'Live' || event.status === 'Finished';
    const board = columns(event);
    const more = event.marketsCount - board.length;
    const path = `/app/eventos/${event.id}`;

    return html`
        <article class=${classes('card', 'match', event.status === 'Live' && 'is-live')}>
            <header class="match-header">
                <${Icon} name=${sportIcon(event.sportCode)} size=${16} />
                <span class="match-competition">${showCompetition ? event.competition : event.round}</span>
                ${event.isVirtual && html`<span class="tag is-info">Simulado</span>`}
                <${EventStatus} event=${event} onlyTime=${onlyTime} />
                <${Link} to=${path} class="match-more">${more > 0 && `+${more}`}<span class="sr-only"> ${more > 0 ? 'opciones más en' : 'Ver'} ${event.name}</span><${Icon} name="chevron-right" size=${16} /></${Link}>
            </header>
            <div class=${classes('match-grid', `has-${board.length}`)}>
                <span class="match-corner"></span>
                ${board.map(column => html`<span key=${column.title} class="match-title">${column.title}</span>`)}
                <${Link} to=${path} class="match-teams" tabindex="-1">
                    ${rows.map(row => html`
                        <span class="match-team" key=${row.side}>
                            <${TeamBadge} team=${row.team} size=${26} />
                            <span class="match-name">${row.team?.name}</span>
                            ${showScore && html`<span class="match-score">${row.score ?? 0}</span>`}
                        </span>`)}
                </${Link}>
                ${board.map(column => html`
                    <div class="match-column" key=${column.title}>
                        ${column.cells.map(cell => cell.selection
                            ? html`<${OddsButton} key=${cell.selection.id} event=${event} market=${column.market} selection=${cell.selection} label=${cell.label} />`
                            : html`<span class="odds is-empty" aria-hidden="true">—</span>`)}
                    </div>`)}
            </div>
            ${event.suspended && html`<p class="match-paused"><${Icon} name="lock" size=${14} />${event.suspendReason || 'Jugadas en pausa'}</p>`}
        </article>`;
}

function columns(event) {
    const find = type => event.mainMarkets.find(market => market.type === type);
    const result = find('MatchResult');
    if (result) {
        return [['HOME', 'Local'], ['DRAW', 'Empate'], ['AWAY', 'Visita']].map(([code, title]) => ({
            title,
            market: result,
            cells: [{ selection: result.selections.find(selection => selection.code === code), label: '' }]
        }));
    }

    const order = sides(event).map(row => row.side);
    const list = [];
    const winner = find('Winner');
    if (winner) {
        list.push({ title: 'A ganar', market: winner, cells: order.map(code => ({ selection: winner.selections.find(selection => selection.code === code), label: '' })) });
    }

    const handicap = find('Handicap');
    if (handicap) {
        list.push({
            title: handicap.name.length > 12 ? 'Hándicap' : handicap.name,
            market: handicap,
            cells: order.map(code => {
                const selection = handicap.selections.find(item => item.code === code);
                return { selection, label: formatLine(selection?.line, true) };
            })
        });
    }

    const total = find('Total');
    if (total) {
        list.push({
            title: 'Total',
            market: total,
            cells: ['OVER', 'UNDER'].map(code => ({
                selection: total.selections.find(selection => selection.code === code),
                label: `${code === 'OVER' ? 'Más' : 'Menos'} ${formatLine(total.line)}`
            }))
        });
    }

    return list;
}

function FieldCard({ event, onlyTime }) {
    const market = event.mainMarkets.find(item => item.type === 'RaceWinner');
    const leaders = [...(market?.selections ?? [])].filter(item => item.odds > 1).sort((a, b) => a.odds - b.odds).slice(0, 3);
    const waiting = event.status === 'Scheduled';
    const soon = waiting && new Date(event.startsAt).getTime() - Date.now() < 3600000 * 3;

    return html`
        <article class=${classes('card', 'race', event.status === 'Live' && 'is-live')}>
            <header class="match-header">
                <${Icon} name=${sportIcon(event.sportCode)} size=${16} />
                <span class="match-competition">${event.competition}</span>
                ${event.isVirtual && html`<span class="tag is-info">Simulado</span>`}
                ${soon ? html`<${Countdown} to=${event.startsAt} />` : html`<${EventStatus} event=${event} onlyTime=${onlyTime} />`}
            </header>
            <${Link} to=${`/app/eventos/${event.id}`} class="race-name">${event.name}</${Link}>
            <ul class="race-leaders">
                ${leaders.map(selection => html`
                    <li key=${selection.id}>
                        <${Cloth} number=${runnerNumber(selection)} plain=${event.sportCode !== 'horse_racing'} />
                        <span class="race-runner">${selection.name}</span>
                        <${OddsButton} event=${event} market=${market} selection=${selection} label="" layout="cell" />
                    </li>`)}
            </ul>
            <${Link} to=${`/app/eventos/${event.id}`} class="link">${event.entrantsCount > leaders.length ? `Ver los ${event.entrantsCount} participantes` : 'Ver la carrera'}<${Icon} name="chevron-right" size=${16} /></${Link}>
        </article>`;
}

export function LiveTile({ event: initial }) {
    const event = useLiveEvent(initial);
    const market = event.mainMarkets.find(item => item.type === 'Winner' || item.type === 'MatchResult');
    const rows = sides(event);

    return html`
        <article class="card live-tile">
            <header class="match-header">
                <${Icon} name=${sportIcon(event.sportCode)} size=${16} />
                <span class="match-competition">${event.competition}</span>
                <${EventStatus} event=${event} />
            </header>
            <${Link} to=${`/app/eventos/${event.id}`} class="live-rows">
                ${rows.map(row => html`
                    <span class="live-row" key=${row.side}>
                        <${TeamBadge} team=${row.team} size=${24} />
                        <span class="match-name">${row.team?.name ?? event.name}</span>
                        <span class="live-score">${row.score ?? 0}</span>
                    </span>`)}
            </${Link}>
            ${market && html`
                <div class="live-odds">
                    ${(market.type === 'MatchResult' ? ['HOME', 'DRAW', 'AWAY'] : rows.map(row => row.side)).map(code => {
                        const selection = market.selections.find(item => item.code === code);
                        const team = code === 'HOME' ? event.home : event.away;
                        return selection && html`<${OddsButton} key=${selection.id} event=${event} market=${market} selection=${selection} label=${code === 'DRAW' ? 'Empate' : team?.shortName ?? selection.name} layout="row" />`;
                    })}
                </div>`}
        </article>`;
}

export function Board({ events }) {
    return html`
        <div class="table-scroll">
            <table class="board">
                <thead>
                    <tr>
                        <th scope="col">Código</th>
                        <th scope="col">Equipo</th>
                        <th scope="col">A ganar</th>
                        <th scope="col">Hándicap</th>
                        <th scope="col">Total</th>
                    </tr>
                </thead>
                ${events.map(event => html`<${BoardRows} key=${event.id} event=${event} />`)}
            </table>
        </div>`;
}

function BoardRows({ event: initial }) {
    const event = useLiveEvent(initial);
    const rows = sides(event);
    const find = (...types) => event.mainMarkets.find(market => types.includes(market.type));
    const winner = find('Winner', 'MatchResult');
    const handicap = find('Handicap');
    const total = find('Total');
    const showScore = event.status !== 'Scheduled';

    function cell(market, code, label = '') {
        const selection = market?.selections.find(item => item.code === code);
        return selection
            ? html`<${OddsButton} event=${event} market=${market} selection=${selection} label=${label && label(selection)} layout="cell" />`
            : html`<span class="muted">—</span>`;
    }

    return html`
        <tbody>
            <tr class="board-event">
                <th colspan="5" scope="rowgroup">
                    <${Link} to=${`/app/eventos/${event.id}`}><${EventStatus} event=${event} /> · ${event.competition}</${Link}>
                </th>
            </tr>
            ${rows.map((row, index) => html`
                <tr key=${row.side}>
                    <td class="board-code">${boardCode(event, row.side)}</td>
                    <th scope="row"><span class="board-team"><${TeamBadge} team=${row.team} size=${22} />${row.team?.name}${showScore && html`<strong>${row.score ?? 0}</strong>`}</span></th>
                    <td>${cell(winner, row.side)}</td>
                    <td>${cell(handicap, row.side, selection => formatLine(selection.line, true))}</td>
                    <td>${cell(total, index === 0 ? 'OVER' : 'UNDER', () => `${index === 0 ? 'Más' : 'Menos'} ${formatLine(total.line)}`)}</td>
                </tr>`)}
            ${winner?.type === 'MatchResult' && html`
                <tr>
                    <td class="board-code">${boardCode(event, rows[0].side)}X</td>
                    <th scope="row"><span class="board-team is-draw">Empate</span></th>
                    <td>${cell(winner, 'DRAW')}</td>
                    <td><span class="muted">—</span></td>
                    <td><span class="muted">—</span></td>
                </tr>`}
        </tbody>`;
}

function listClass(events) {
    return classes('event-list', events.every(event => event.format === 'Field') && 'is-grid');
}

export function EventList({ events, view = 'cards', showCompetition = true, groupByDay = true, heading = 'h2' }) {
    const matches = events.filter(event => event.format !== 'Field');
    if (view === 'board' && matches.length > 0) {
        const others = events.filter(event => event.format === 'Field');
        return html`<${QuickEntry} events=${matches} /><${Board} events=${matches} />${others.length > 0 && html`<${EventList} events=${others} heading=${heading} />`}`;
    }

    if (!groupByDay) {
        return html`<div class=${listClass(events)}>${events.map(event => html`<${EventCard} key=${event.id} event=${event} showCompetition=${showCompetition} />`)}</div>`;
    }

    const groups = [];
    events.forEach(event => {
        const name = event.status === 'Live' ? 'En vivo' : day(event.startsAt);
        const group = groups.find(item => item.name === name);
        if (group) {
            group.events.push(event);
        } else {
            groups.push({ name, events: [event] });
        }
    });

    return groups.map(group => html`
        <section key=${group.name} class="day">
            <${heading} class="day-title">${group.name}</${heading}>
            <div class=${listClass(group.events)}>
                ${group.events.map(event => html`<${EventCard} key=${event.id} event=${event} showCompetition=${showCompetition} onlyTime />`)}
            </div>
        </section>`);
}

export function Entrant({ entrant, plain, children }) {
    return html`
        <span class="entrant">
            <${Cloth} number=${entrant.number} label=${entrant.interest} plain=${plain} />
            <span>
                <strong>${entrant.name}</strong>
                ${entrant.jockey && html`<small>${entrant.jockey}${entrant.trainer ? ` · ${entrant.trainer}` : ''}</small>`}
                ${!entrant.jockey && entrant.detail && html`<small>${entrant.detail}</small>`}
                ${children}
            </span>
        </span>`;
}
