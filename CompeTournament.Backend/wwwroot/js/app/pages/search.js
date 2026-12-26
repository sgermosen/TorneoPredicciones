import { html, useEffect, useState } from '../core/dom.js';
import { query, useApi } from '../core/api.js';
import { count } from '../core/format.js';
import { setSearch, useSearch, useTitle } from '../core/router.js';
import { EventList } from '../ui/events.js';
import { Empty, Loader } from '../ui/feedback.js';
import { Icon } from '../ui/icon.js';

const recentKey = 'copa.searches';

export default function Search() {
    useTitle('Buscar');
    const text = useSearch().get('q') ?? '';
    const [draft, setDraft] = useState(text);
    const recent = JSON.parse(localStorage.getItem(recentKey) ?? '[]');
    const result = useApi(text.length >= 2 ? query('sportsbook/events', { search: text, pageSize: 30 }) : null);

    useEffect(() => setDraft(text), [text]);
    useEffect(() => {
        const timer = setTimeout(() => setSearch({ q: draft.trim() }), 300);
        return () => clearTimeout(timer);
    }, [draft]);
    useEffect(() => {
        if (result.data?.items.length > 0) {
            localStorage.setItem(recentKey, JSON.stringify([text, ...recent.filter(item => item !== text)].slice(0, 6)));
        }
    }, [result.data]);

    return html`
        <h1 class="page-title">Buscar</h1>
        <div class="search is-page">
            <${Icon} name="search" size=${18} />
            <input type="search" value=${draft} autofocus placeholder="Equipo, liga o evento" aria-label="Equipo, liga o evento" onInput=${event => setDraft(event.target.value)} />
        </div>
        ${text.length < 2 && recent.length > 0 && html`
            <div class="quick">${recent.map(item => html`<button type="button" key=${item} class="chip" onClick=${() => setDraft(item)}><${Icon} name="history" size=${14} />${item}</button>`)}</div>`}
        ${text.length >= 2 && html`
            <${Loader} request=${result} lines=${3} height=${120}>
                ${data => data.items.length === 0
                    ? html`<${Empty} icon="search" title=${`No encontramos «${text}»`}>Prueba con el nombre corto del equipo o con la liga.</${Empty}>`
                    : html`<p class="muted" role="status">${count(data.total, 'resultado', 'resultados')}</p><${EventList} events=${data.items} />`}
            </${Loader}>`}`;
}
