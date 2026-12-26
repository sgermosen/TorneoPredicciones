import { html } from '../core/dom.js';
import { useApi } from '../core/api.js';
import { useFavoritesFirst } from '../core/favorites.js';
import { count } from '../core/format.js';
import { Link, useTitle } from '../core/router.js';
import { sportIcon } from '../core/sports.js';
import { StarButton } from '../ui/events.js';
import { Loader } from '../ui/feedback.js';
import { Icon } from '../ui/icon.js';

export default function Sports() {
    useTitle('Deportes');
    const sports = useApi('sportsbook/sports');

    return html`
        <h1 class="page-title">Deportes</h1>
        <${Loader} request=${sports} lines=${6} height=${64}>
            ${data => html`<${SportTiles} sports=${data} />`}
        </${Loader}>`;
}

function SportTiles({ sports }) {
    return html`
        <ul class="tiles">
            ${useFavoritesFirst(sports).map(sport => html`
                <li key=${sport.code} class="tile">
                    <${Icon} name=${sportIcon(sport.code)} size=${28} />
                    <${Link} to=${`/app/deportes/${sport.code}`} class="tile-link"><strong>${sport.name}</strong><small>${sport.live + sport.upcoming === 0 ? 'Sin eventos por ahora' : count(sport.live + sport.upcoming, 'evento', 'eventos')}</small></${Link}>
                    <${StarButton} kind="Sport" id=${sport.code} name=${sport.name} />
                </li>`)}
        </ul>`;
}
