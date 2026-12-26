import { html, useEffect } from '../core/dom.js';
import { useApi } from '../core/api.js';
import { useFavoritesFirst } from '../core/favorites.js';
import { count, share, useOdds } from '../core/format.js';
import { Link, useTitle } from '../core/router.js';
import { session$ } from '../core/session.js';
import { sportIcon } from '../core/sports.js';
import { useStore } from '../core/store.js';
import { Scoreboard } from '../ui/scoreboard.js';
import { EventCard, EventList, LiveTile } from '../ui/events.js';
import { Empty, Loader } from '../ui/feedback.js';
import { Icon } from '../ui/icon.js';

export default function Home() {
    useTitle('Inicio');
    const home = useApi('home');
    const name = useStore(session$, state => state.user.fullName.split(' ')[0]);

    return html`
        <h1 class="sr-only">Inicio</h1>
        <${Loader} request=${home} lines=${4} height=${140}>
            ${data => html`
                <${SportStrip} sports=${data.sports} />
                ${data.featured && html`<${Featured} event=${data.featured} />`}
                ${data.live.length > 0 && html`
                    <section class="section">
                        <header class="section-header"><h2>En vivo ahora</h2><${Link} to="/app/en-vivo" class="link">Ver todo<${Icon} name="chevron-right" size=${16} /></${Link}></header>
                        <div class="scroller">${data.live.map(event => html`<${LiveTile} key=${event.id} event=${event} />`)}</div>
                    </section>`}
                ${data.favorites.length > 0 && html`
                    <section class="section">
                        <header class="section-header"><h2>Tus favoritos</h2></header>
                        <div class="event-list">${data.favorites.map(event => html`<${EventCard} key=${event.id} event=${event} />`)}</div>
                    </section>`}
                ${data.races.length > 0 && html`
                    <section class="section">
                        <header class="section-header"><h2>Próximas carreras</h2><${Link} to="/app/carreras" class="link">Ver todo<${Icon} name="chevron-right" size=${16} /></${Link}></header>
                        <div class="scroller">${data.races.map(event => html`<${EventCard} key=${event.id} event=${event} />`)}</div>
                    </section>`}
                ${data.popular.length > 0 && html`<${Popular} items=${data.popular} />`}
                <section class="section">
                    <header class="section-header"><h2>Lo que viene</h2></header>
                    ${data.upcoming.length > 0
                        ? html`<${EventList} events=${data.upcoming} heading="h3" />`
                        : html`<${Empty} icon="calendar-event" title=${`No hay eventos cargados, ${name}`}>Cuando haya partidos o carreras los verás aquí.</${Empty}>`}
                </section>`}
        </${Loader}>`;
}

function SportStrip({ sports }) {
    const ordered = useFavoritesFirst(sports);
    return ordered.length > 0 && html`
        <nav class="scroller sport-strip" aria-label="Deportes con eventos">
            ${ordered.map(sport => html`
                <${Link} key=${sport.code} to=${`/app/deportes/${sport.code}`} class="sport-chip">
                    <${Icon} name=${sportIcon(sport.code)} size=${22} />
                    <span>${sport.name}</span>
                    ${sport.live > 0 && html`<span class="live-dot" title="En vivo"></span>`}
                </${Link}>`)}
        </nav>`;
}

function Featured({ event }) {
    return html`
        <section class="section">
            <${Scoreboard} event=${event} featured />
        </section>`;
}

function Popular({ items }) {
    const format = useOdds();
    return html`
        <section class="section">
            <header class="section-header"><h2>Lo más jugado</h2></header>
            <ol class="popular">
                ${items.map(item => html`
                    <li key=${item.selectionId}>
                        <${Link} to=${`/app/eventos/${item.eventId}`} class="popular-row">
                            <${Icon} name=${sportIcon(item.sportCode)} />
                            <span class="popular-text"><strong>${item.selectionName}</strong><small>${item.marketName} · ${item.eventName}</small></span>
                            <span class="popular-share">${count(item.players, 'persona', 'personas')}<small>${share(item.share)} de este mercado</small></span>
                            <span class="condensed">${format(item.odds)}</span>
                        </${Link}>
                    </li>`)}
            </ol>
        </section>`;
}
