import { html, classes } from '../core/dom.js';
import { useLiveEvent } from '../core/events.js';
import { day, time } from '../core/format.js';
import { Link } from '../core/router.js';
import { sides, sportIcon } from '../core/sports.js';
import { TeamBadge } from './badge.js';
import { Countdown } from './controls.js';
import { EventStatus, StarButton } from './events.js';
import { Icon } from './icon.js';
import { OddsButton } from './odds.js';

export function Scoreboard({ event: initial, featured }) {
    const event = useLiveEvent(initial);
    const rows = sides(event);
    const waiting = event.status === 'Scheduled';
    const near = waiting && new Date(event.startsAt).getTime() - Date.now() < 86400000;
    const market = featured && event.mainMarkets.find(item => item.type === 'Winner' || item.type === 'MatchResult');
    const colors = rows.map(row => (/^#[0-9a-f]{6}$/i.test(row.team?.color ?? '') ? row.team.color : '#3B4A61'));

    return html`
        <article class=${classes('scoreboard', featured && 'is-featured')} style=${{ '--first': colors[0], '--second': colors[1] }}>
            <header class="scoreboard-top">
                <span><${Icon} name=${sportIcon(event.sportCode)} size=${18} />${event.competition}${event.round && ` · ${event.round}`}</span>
                ${event.isVirtual && html`<span class="tag is-info">Simulado</span>`}
            </header>
            <div class="scoreboard-main">
                <${Side} row=${rows[0]} featured=${featured} />
                <div class="scoreboard-center">
                    ${waiting
                        ? html`
                            <span class="scoreboard-time">${time(event.startsAt)}</span>
                            <span class="scoreboard-day">${day(event.startsAt)}</span>
                            ${near && html`<${Countdown} to=${event.startsAt} prefix="En " />`}`
                        : html`
                            <span class="scoreboard-score" aria-label=${`${rows[0].score ?? 0} a ${rows[1].score ?? 0}`}>
                                <span>${rows[0].score ?? 0}</span><i aria-hidden="true"></i><span>${rows[1].score ?? 0}</span>
                            </span>
                            <${EventStatus} event=${event} />`}
                </div>
                <${Side} row=${rows[1]} featured=${featured} />
            </div>
            ${market && html`
                <div class="scoreboard-odds">
                    ${(market.type === 'MatchResult' ? ['HOME', 'DRAW', 'AWAY'] : rows.map(row => row.side)).map(code => {
                        const selection = market.selections.find(item => item.code === code);
                        return selection && html`<${OddsButton} key=${selection.id} event=${event} market=${market} selection=${selection} layout="row" />`;
                    })}
                </div>
                <${Link} to=${`/app/eventos/${event.id}`} class="link">Ver las ${event.marketsCount} opciones<${Icon} name="chevron-right" size=${16} /></${Link}>`}
        </article>`;
}

function Side({ row, featured }) {
    return html`
        <div class="scoreboard-side">
            <${TeamBadge} team=${row.team} size=${featured ? 60 : 56} />
            <strong>${row.team?.name}</strong>
            ${!featured && row.team && html`<${StarButton} kind="Competitor" id=${row.team.id} name=${row.team.name} />`}
        </div>`;
}
