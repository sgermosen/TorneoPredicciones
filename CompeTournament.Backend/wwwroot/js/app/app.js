import { html, useEffect, useState } from './core/dom.js';
import { useApi } from './core/api.js';
import { listenToEvents } from './core/events.js';
import { loadFavorites, useFavoritesFirst } from './core/favorites.js';
import { number } from './core/format.js';
import { connection$, sportsbook } from './core/hub.js';
import { install$, installApp } from './core/install.js';
import { findRoute, Link, navigate, useLocation, usePage } from './core/router.js';
import { session$, startSession } from './core/session.js';
import { slip$, startSlip } from './core/slip.js';
import { sportIcon } from './core/sports.js';
import { useStore } from './core/store.js';
import { Avatar } from './ui/badge.js';
import { Failure, Notice, Skeleton, Toaster, toast } from './ui/feedback.js';
import { Icon } from './ui/icon.js';
import { SlipBar, SlipPanel, SlipSheet } from './ui/slip.js';
import { missing, routes } from './routes.js';

const wide = window.matchMedia('(min-width: 1180px)');

export function App() {
    const session = useStore(session$);
    const { path } = useLocation();
    const isWide = useWide();

    useEffect(() => {
        startSession().then(() => {
            if (session$.get().ready) {
                startSlip();
                listenToEvents();
                loadFavorites().catch(() => { });
                sportsbook.on('NotificationReceived', notice => toast(notice.body, { action: { label: 'Ver', run: () => navigate('/app/avisos') } }));
            }
        });
    }, []);

    if (session.error && !session.ready) {
        return html`<div class="boot"><${Failure} error=${session.error} onRetry=${startSession} /></div>`;
    }

    if (!session.ready) {
        return html`<p class="boot">Cargando Copa Amistosa…</p>`;
    }

    return html`
        <a class="skip" href="#contenido">Saltar al contenido</a>
        <${Header} session=${session} />
        <div class="layout">
            <${SideNav} />
            <main id="contenido" class="content" tabindex="-1">
                <${ConnectionNotice} />
                <${Page} path=${path} />
                <${Legal} />
            </main>
            ${isWide && html`
                <aside class="slip-column" aria-label="Boleto">
                    <h2 class="slip-title"><${Icon} name="ticket" />Boleto<${SlipCount} /></h2>
                    <${SlipPanel} />
                </aside>`}
        </div>
        ${!isWide && html`<${SlipBar} /><${SlipSheet} />`}
        <${TabBar} />
        <${Toaster} />`;
}

function useWide() {
    const [value, setValue] = useState(wide.matches);
    useEffect(() => {
        const update = () => setValue(wide.matches);
        wide.addEventListener('change', update);
        return () => wide.removeEventListener('change', update);
    }, []);
    return value;
}

function Page({ path }) {
    const found = findRoute(routes, path);
    const load = found?.route.load ?? missing;
    const { Page: View, failed } = usePage(load);

    if (failed) {
        return html`<${Failure} error=${{ message: 'No se pudo abrir esta página.' }} onRetry=${() => location.reload()} />`;
    }

    return View ? html`<${View} ...${found?.params ?? {}} />` : html`<${Skeleton} lines=${4} height=${96} />`;
}

function SlipCount() {
    const count = useStore(slip$, state => state.legs.length);
    return count > 0 && html`<span class="count is-accent">${count}</span>`;
}

function Header({ session }) {
    const personal = session.wallets.find(wallet => wallet.kind === 'Personal');

    return html`
        <header class="header">
            <${Link} to="/app" exact class="brand"><img src="/img/logo.svg" width="32" height="32" alt="" /><span>Copa Amistosa</span></${Link}>
            <form class="search" role="search" onSubmit=${event => { event.preventDefault(); navigate(`/app/buscar?q=${encodeURIComponent(event.target.elements.q.value)}`); }}>
                <${Icon} name="search" size=${18} />
                <input name="q" type="search" placeholder="Buscar equipo, liga o evento" aria-label="Buscar equipo, liga o evento" autocomplete="off" />
            </form>
            <nav class="header-actions" aria-label="Cuenta">
                <${Link} to="/app/buscar" class="icon-button only-small" aria-label="Buscar"><${Icon} name="search" /></${Link}>
                <${Link} to="/app/billetera" class="balance" aria-label=${`Tienes ${number(personal?.balance)} fichas`}><${Icon} name="coins" size=${18} /><strong>${number(personal?.balance)}</strong></${Link}>
                <${Link} to="/app/avisos" class="icon-button" aria-label=${session.unread > 0 ? `Avisos, ${session.unread} sin leer` : 'Avisos'}>
                    <${Icon} name="bell" />
                    ${session.unread > 0 && html`<span class="dot">${session.unread > 9 ? '9+' : session.unread}</span>`}
                </${Link}>
                <${Link} to="/app/perfil" class="profile-link"><${Avatar} name=${session.user.fullName} size=${34} /><span class="sr-only">Mi perfil</span></${Link}>
            </nav>
        </header>`;
}

function SideNav() {
    const { data: sports } = useApi('sportsbook/sports');
    const live = sports?.reduce((sum, sport) => sum + sport.live, 0) ?? 0;
    const active = useFavoritesFirst(sports?.filter(sport => sport.live + sport.upcoming > 0) ?? []);

    return html`
        <nav class="side" aria-label="Secciones">
            <ul>
                <${SideLink} to="/app" icon="home" exact>Inicio</${SideLink}>
                <${SideLink} to="/app/en-vivo" icon="broadcast" count=${live}>En vivo</${SideLink}>
                <${SideLink} to="/app/carreras" icon="horse">Carreras</${SideLink}>
                <${SideLink} to="/app/resultados" icon="clipboard-list">Resultados</${SideLink}>
                <${SideLink} to="/app/jugadas" icon="ticket">Mis jugadas</${SideLink}>
            </ul>
            <h2>Deportes</h2>
            <ul>
                ${active.map(sport => html`<${SideLink} key=${sport.code} to=${`/app/deportes/${sport.code}`} icon=${sportIcon(sport.code)} count=${sport.live + sport.upcoming}>${sport.name}</${SideLink}>`)}
                <${SideLink} to="/app/deportes" icon="list" exact>Todos los deportes</${SideLink}>
            </ul>
            <h2>Con amigos</h2>
            <ul>
                <${SideLink} to="/app/grupos" icon="users-group">Grupos</${SideLink}>
                <${SideLink} to="/app/torneos" icon="trophy">Torneos</${SideLink}>
                <${SideLink} to="/app/retos" icon="swords">Retos</${SideLink}>
                <${SideLink} to="/app/fondos" icon="coins">Fondos</${SideLink}>
                <${SideLink} to="/app/campeonatos" icon="tournament">Campeonatos</${SideLink}>
            </ul>
            <h2>Mi juego</h2>
            <ul>
                <${SideLink} to="/app/premios" icon="gift">Premios</${SideLink}>
                <${SideLink} to="/app/ranking" icon="medal">Ranking</${SideLink}>
                <${SideLink} to="/app/control" icon="shield-check">Mi control</${SideLink}>
            </ul>
        </nav>`;
}

function SideLink({ to, icon, count, exact, children }) {
    return html`
        <li>
            <${Link} to=${to} exact=${exact} class="side-link">
                <${Icon} name=${icon} />
                <span>${children}</span>
                ${count > 0 && html`<span class="count">${count}</span>`}
            </${Link}>
        </li>`;
}

const tabs = [
    { to: '/app', icon: 'home', label: 'Inicio', exact: true },
    { to: '/app/en-vivo', icon: 'broadcast', label: 'En vivo' },
    { to: '/app/jugadas', icon: 'ticket', label: 'Mis jugadas' },
    { to: '/app/grupos', icon: 'users-group', label: 'Grupos' },
    { to: '/app/perfil', icon: 'user', label: 'Perfil' }
];

function TabBar() {
    return html`
        <nav class="tab-bar" aria-label="Principal">
            ${tabs.map(tab => html`<${Link} key=${tab.to} to=${tab.to} exact=${tab.exact} class="tab-link"><${Icon} name=${tab.icon} size=${22} /><span>${tab.label}</span></${Link}>`)}
        </nav>`;
}

function ConnectionNotice() {
    const connection = useStore(connection$);
    return connection.started && !connection.online && html`<${Notice} tone="warn">Sin conexión en vivo. Estamos reconectando; las cuotas pueden estar atrasadas.</${Notice}>`;
}

function Legal() {
    const canInstall = useStore(install$, state => state.prompt !== null);

    return html`
        <footer class="legal">
            <p>Copa Amistosa es un juego social de pronósticos: no se apuesta dinero real ni se ganan premios en dinero.</p>
            <p>Solo para mayores de 18 años. Jugar puede provocar adicción y afectar la salud. Línea de Salud Mental: <a href="tel:8092001400">809-200-1400</a>.</p>
            <p><${Link} to="/app/control">Juego responsable</${Link}><${Link} to="/app/reglas">Reglas</${Link}><${Link} to="/app/ayuda">Ayuda</${Link}><a href="/Home/Privacy">Privacidad</a>${canInstall && html`<button type="button" class="link" onClick=${installApp}>Instalar la app</button>`}</p>
        </footer>`;
}
