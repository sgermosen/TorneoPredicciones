import { html } from '../core/dom.js';
import { Link, useTitle } from '../core/router.js';
import { Empty } from '../ui/feedback.js';

export default function Missing() {
    useTitle('No encontrada');
    return html`<${Empty} icon="route" title="Esta página no existe" action=${html`<${Link} to="/app" class="button is-primary">Volver al inicio</${Link}>`}>Puede que el enlace esté vencido.</${Empty}>`;
}
