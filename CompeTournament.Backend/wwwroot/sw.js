const cacheName = 'copa-1';
const offlinePage = '/sin-conexion.html';
const files = [
    offlinePage,
    '/css/tokens.css',
    '/css/app.css',
    '/css/public.css',
    '/js/app/theme.js',
    '/img/logo.svg',
    '/fonts/barlow-regular.woff2',
    '/fonts/barlow-semibold.woff2',
    '/fonts/barlow-condensed-semibold.woff2',
    '/fonts/barlow-condensed-bold.woff2'
];

self.addEventListener('install', event => {
    event.waitUntil(caches.open(cacheName).then(cache => cache.addAll(files)).then(() => self.skipWaiting()));
});

self.addEventListener('activate', event => {
    event.waitUntil(caches.keys()
        .then(names => Promise.all(names.filter(name => name !== cacheName).map(name => caches.delete(name))))
        .then(() => self.clients.claim()));
});

self.addEventListener('fetch', event => {
    if (event.request.mode === 'navigate') {
        event.respondWith(fetch(event.request).catch(() => caches.match(offlinePage)));
    } else if (files.includes(new URL(event.request.url).pathname)) {
        event.respondWith(fetch(event.request).catch(() => caches.match(event.request, { ignoreSearch: true })));
    }
});
