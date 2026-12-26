import { useCallback, useEffect, useRef, useState } from './dom.js';

const csrfToken = document.querySelector('meta[name="csrf-token"]')?.content;

export class ApiError extends Error {
    constructor(status, message, body) {
        super(message);
        this.status = status;
        this.body = body;
    }
}

export const api = {
    get: (path, options) => send('GET', path, undefined, options),
    post: (path, body = {}) => send('POST', path, body),
    put: (path, body = {}) => send('PUT', path, body),
    del: path => send('DELETE', path)
};

export function query(path, values) {
    const search = new URLSearchParams();
    Object.entries(values).forEach(([name, value]) => {
        if (value !== undefined && value !== null && value !== '' && value !== false) {
            search.set(name, value);
        }
    });

    const text = search.toString();
    return text ? `${path}?${text}` : path;
}

async function send(method, path, body, { signal } = {}) {
    const headers = { Accept: 'application/json' };
    if (method !== 'GET') {
        headers.RequestVerificationToken = csrfToken;
    }

    if (body !== undefined) {
        headers['Content-Type'] = 'application/json';
    }

    let response;
    try {
        response = await fetch(`/api/${path}`, {
            method,
            headers,
            signal,
            credentials: 'same-origin',
            body: body === undefined ? undefined : JSON.stringify(body)
        });
    } catch (error) {
        if (error.name === 'AbortError') {
            throw error;
        }

        throw new ApiError(0, 'No hay conexión con el servidor. Revisa tu internet e intenta otra vez.');
    }

    if (response.status === 401) {
        location.assign(`/Accounts/Login?ReturnUrl=${encodeURIComponent(location.pathname + location.search)}`);
        return new Promise(() => { });
    }

    const content = await read(response);
    if (!response.ok) {
        throw new ApiError(response.status, describe(response.status, content), content);
    }

    return content;
}

async function read(response) {
    const type = response.headers.get('Content-Type') ?? '';
    if (response.status === 204 || !type.includes('json')) {
        return null;
    }

    return response.json();
}

function describe(status, content) {
    if (content?.message) {
        return content.message;
    }

    if (content?.errors) {
        const errors = Array.isArray(content.errors) ? content.errors : Object.values(content.errors).flat();
        return errors.join(' ');
    }

    switch (status) {
        case 403: return 'No tienes permiso para esto.';
        case 404: return 'No encontramos lo que buscas.';
        case 429: return 'Vas muy rápido. Espera un momento.';
        default: return 'Algo falló de nuestro lado. Intenta otra vez.';
    }
}

const cache = new Map();

export function forget(prefix) {
    [...cache.keys()].filter(key => key.startsWith(prefix)).forEach(key => cache.delete(key));
}

export function usePages(path, pageSize = 20) {
    const [wanted, setWanted] = useState({ path, pages: 1 });
    const pages = wanted.path === path ? wanted.pages : 1;
    const key = `${path}#${pages}`;
    const [state, setState] = useState(() => ({ path, data: cache.get(key), error: null, loading: true }));
    const current = useRef(null);

    const load = useCallback(async () => {
        current.current?.abort();
        const controller = new AbortController();
        current.current = controller;
        setState(previous => ({ path, data: cache.get(key) ?? (previous.path === path ? previous.data : undefined), error: null, loading: true }));

        try {
            const separator = path.includes('?') ? '&' : '?';
            const results = await Promise.all(Array.from({ length: pages }, (_, index) =>
                api.get(`${path}${separator}pageSize=${pageSize}&page=${index + 1}`, { signal: controller.signal })));
            const data = { ...results[pages - 1], items: results.flatMap(result => result.items) };
            cache.set(key, data);
            setState({ path, data, error: null, loading: false });
        } catch (error) {
            if (error.name !== 'AbortError') {
                setState(previous => ({ ...previous, error, loading: false }));
            }
        }
    }, [key, pageSize]);

    useEffect(() => {
        load();
        return () => current.current?.abort();
    }, [load]);

    return {
        data: state.path === path ? state.data : undefined,
        error: state.error,
        loading: state.loading,
        reload: load,
        more: () => setWanted({ path, pages: pages + 1 })
    };
}

export function useApi(path) {
    const [state, setState] = useState(() => ({ data: cache.get(path), error: null, loading: Boolean(path) }));
    const current = useRef(null);

    const load = useCallback(async quiet => {
        if (!path) {
            return;
        }

        current.current?.abort();
        const controller = new AbortController();
        current.current = controller;
        if (!quiet) {
            setState({ data: cache.get(path), error: null, loading: true });
        }

        try {
            const data = await api.get(path, { signal: controller.signal });
            cache.set(path, data);
            setState({ data, error: null, loading: false });
        } catch (error) {
            if (error.name !== 'AbortError') {
                setState(previous => ({ data: previous.data, error, loading: false }));
            }
        }
    }, [path]);

    useEffect(() => {
        load(false);
        return () => current.current?.abort();
    }, [load]);

    return {
        ...state,
        reload: () => load(true),
        change: update => setState(previous => {
            const data = update(previous.data);
            cache.set(path, data);
            return { ...previous, data };
        })
    };
}
