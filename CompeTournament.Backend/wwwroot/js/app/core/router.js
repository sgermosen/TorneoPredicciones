import { html, useEffect, useState } from './dom.js';
import { createStore, useStore } from './store.js';

const root = '/app';
const location$ = createStore(read());
const positions = new Map();

window.addEventListener('popstate', () => {
    location$.set(read());
    requestAnimationFrame(() => window.scrollTo(0, positions.get(location.pathname) ?? 0));
});

function read() {
    return { path: location.pathname, search: location.search };
}

export function navigate(to, { replace = false } = {}) {
    if (to === location.pathname + location.search) {
        return;
    }

    positions.set(location.pathname, window.scrollY);
    const samePage = to.split('?')[0] === location.pathname;
    history[replace ? 'replaceState' : 'pushState'](null, '', to);
    location$.set(read());
    if (!samePage) {
        window.scrollTo(0, 0);
    }
}

export function useLocation() {
    return useStore(location$);
}

export function useSearch() {
    const { search } = useLocation();
    return new URLSearchParams(search);
}

export function setSearch(values) {
    const search = new URLSearchParams(location.search);
    Object.entries(values).forEach(([name, value]) => {
        if (value === undefined || value === null || value === '') {
            search.delete(name);
        } else {
            search.set(name, value);
        }
    });

    const text = search.toString();
    navigate(text ? `${location.pathname}?${text}` : location.pathname, { replace: true });
}

export function Link({ to, children, exact, class: className, ...rest }) {
    const { path } = useLocation();
    const target = to.split('?')[0];
    const active = path === target || (!exact && target !== root && path.startsWith(`${target}/`));

    function follow(event) {
        if (event.button !== 0 || event.metaKey || event.ctrlKey || event.shiftKey) {
            return;
        }

        event.preventDefault();
        navigate(to);
    }

    return html`<a href=${to} class=${className} aria-current=${active ? 'page' : undefined} onClick=${follow} ...${rest}>${children}</a>`;
}

function match(pattern, path) {
    const expected = pattern.split('/').filter(Boolean);
    const actual = path.split('/').filter(Boolean);
    const params = {};

    for (let i = 0; i < Math.max(expected.length, actual.length); i++) {
        const part = expected[i];
        const value = actual[i];
        if (part?.startsWith(':')) {
            if (value === undefined && !part.endsWith('?')) {
                return null;
            }

            params[part.replace(/[:?]/g, '')] = value === undefined ? undefined : decodeURIComponent(value);
        } else if (part !== value) {
            return null;
        }
    }

    return params;
}

export function findRoute(routes, path) {
    const relative = path.startsWith(root) ? path.slice(root.length) : path;
    for (const route of routes) {
        const params = match(route.path, relative);
        if (params) {
            return { route, params };
        }
    }

    return null;
}

export function useTitle(title) {
    useEffect(() => {
        if (title) {
            document.title = `${title} · Copa Amistosa`;
        }
    }, [title]);
}

export function usePage(load) {
    const [state, setState] = useState({ load: null, Page: null, failed: false });

    useEffect(() => {
        let active = true;
        load()
            .then(module => active && setState({ load, Page: module.default, failed: false }))
            .catch(() => active && setState({ load, Page: null, failed: true }));
        return () => { active = false; };
    }, [load]);

    return state.load === load ? state : { Page: null, failed: false };
}

const sections = {
    bets: 'jugadas',
    groups: 'grupos',
    events: 'eventos',
    pools: 'fondos',
    challenges: 'retos',
    contests: 'torneos',
    championships: 'campeonatos',
    rewards: 'premios',
    players: 'personas',
    responsible: 'control',
    account: 'cuenta',
    wallet: 'billetera',
    complaints: 'ayuda'
};

const products = {
    bet: 'jugadas',
    pool: 'fondos',
    challenge: 'retos',
    contest: 'torneos',
    championship: 'campeonatos',
    group: 'grupos'
};

export function pathForReference(reference) {
    const [product, id] = (reference ?? '').split(':');
    return products[product] && id ? `${root}/${products[product]}/${id}` : null;
}

export function pathForLink(link) {
    if (!link) {
        return null;
    }

    const [section, ...rest] = link.split('/');
    return sections[section] ? [root, sections[section], ...rest].join('/') : null;
}
