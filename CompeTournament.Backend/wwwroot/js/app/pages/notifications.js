import { html, classes, useState } from '../core/dom.js';
import { api, query, useApi } from '../core/api.js';
import { ago } from '../core/format.js';
import { navigate, pathForLink, useTitle } from '../core/router.js';
import { session$ } from '../core/session.js';
import { Switch, Tabs } from '../ui/controls.js';
import { Dialog } from '../ui/dialog.js';
import { Empty, Loader, toast } from '../ui/feedback.js';
import { Icon } from '../ui/icon.js';

const categories = {
    System: { label: 'Cuenta', icon: 'shield-check' },
    Results: { label: 'Resultados', icon: 'flag' },
    Bets: { label: 'Jugadas', icon: 'ticket' },
    Favorites: { label: 'Favoritos', icon: 'star' },
    Group: { label: 'Grupos', icon: 'users-group' },
    Challenges: { label: 'Retos', icon: 'swords' },
    Contests: { label: 'Torneos', icon: 'trophy' },
    Rewards: { label: 'Premios', icon: 'gift' },
    Promotions: { label: 'Novedades', icon: 'discount' }
};

export default function Notifications() {
    useTitle('Avisos');
    const [category, setCategory] = useState('all');
    const [editing, setEditing] = useState(false);
    const notices = useApi(query('notifications', { category: category === 'all' ? null : category }));

    async function readAll() {
        await api.post('notifications/read-all');
        session$.set({ unread: 0 });
        notices.reload();
    }

    async function open(notice) {
        if (!notice.isRead) {
            api.post(`notifications/${notice.id}/read`).then(() => session$.set(state => ({ unread: Math.max(0, state.unread - 1) }))).catch(() => { });
            notices.change(items => items.map(item => item.id === notice.id ? { ...item, isRead: true } : item));
        }

        const path = pathForLink(notice.link);
        if (path) {
            navigate(path);
        }
    }

    return html`
        <header class="page-header">
            <h1 class="page-title">Avisos</h1>
            <div class="button-row">
                <button type="button" class="link" onClick=${readAll}>Marcar todo como leído</button>
                <button type="button" class="icon-button" aria-label="Elegir qué avisos recibir" onClick=${() => setEditing(true)}><${Icon} name="settings" /></button>
            </div>
        </header>
        <${Tabs} label="Categoría" value=${category} onChange=${setCategory}
            options=${[{ value: 'all', label: 'Todos' }, ...Object.entries(categories).map(([value, item]) => ({ value, label: item.label, icon: item.icon }))]} />
        <${Loader} request=${notices} lines=${5} height=${64}>
            ${data => data.length === 0
                ? html`<${Empty} icon="bell" title="No hay avisos">Te avisaremos de tus jugadas, tus equipos favoritos y tus grupos.</${Empty}>`
                : html`
                    <ul class="notices">
                        ${data.map(notice => html`
                            <li key=${notice.id}>
                                <button type="button" class=${classes('notice-row', !notice.isRead && 'is-unread')} onClick=${() => open(notice)}>
                                    <${Icon} name=${categories[notice.category]?.icon ?? 'bell'} />
                                    <span><span>${notice.body}</span><small>${ago(notice.createdAt)}</small></span>
                                    ${!notice.isRead && html`<span class="sr-only">Sin leer</span>`}
                                </button>
                            </li>`)}
                    </ul>`}
        </${Loader}>
        ${editing && html`<${Settings} onClose=${() => setEditing(false)} />`}`;
}

function Settings({ onClose }) {
    const settings = useApi('notifications/settings');

    async function change(item, push) {
        settings.change(items => items.map(other => other.category === item.category ? { ...other, push } : other));
        try {
            await api.put('notifications/settings', { category: item.category, push });
        } catch (error) {
            toast(error.message, { tone: 'loss' });
            settings.reload();
        }
    }

    return html`
        <${Dialog} title="Avisos en el teléfono" size="small" onClose=${onClose}>
            <p class="muted">Lo que apagues aquí se queda en esta bandeja, sin sonar en tu teléfono.</p>
            <${Loader} request=${settings} lines=${6} height=${44}>
                ${data => data.map(item => html`<${Switch} key=${item.category} label=${item.name} checked=${item.push} onChange=${push => change(item, push)} />`)}
            </${Loader}>
        </${Dialog}>`;
}
