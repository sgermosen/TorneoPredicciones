export const routes = [
    { path: '', load: () => import('./pages/home.js') },
    { path: 'en-vivo', load: () => import('./pages/live.js') },
    { path: 'deportes', load: () => import('./pages/sports.js') },
    { path: 'deportes/:sport', load: () => import('./pages/sport.js') },
    { path: 'competencias/:id', load: () => import('./pages/competition.js') },
    { path: 'eventos/:id', load: () => import('./pages/event.js') },
    { path: 'carreras', load: () => import('./pages/races.js') },
    { path: 'resultados', load: () => import('./pages/results.js') },
    { path: 'cuotas', load: () => import('./pages/calibration.js') },
    { path: 'reglas', load: () => import('./pages/rules.js') },
    { path: 'reglas/:sport', load: () => import('./pages/rules.js') },
    { path: 'buscar', load: () => import('./pages/search.js') },
    { path: 'jugadas', load: () => import('./pages/bets.js') },
    { path: 'jugadas/:code', load: () => import('./pages/bet.js') },
    { path: 'billetera', load: () => import('./pages/wallet.js') },
    { path: 'avisos', load: () => import('./pages/notifications.js') }
];

export const missing = () => import('./pages/missing.js');
