import { html } from '../core/dom.js';
import { useApi } from '../core/api.js';
import { useOdds } from '../core/format.js';
import { Link, useTitle } from '../core/router.js';
import { sportIcon } from '../core/sports.js';
import { Loader } from '../ui/feedback.js';
import { Icon } from '../ui/icon.js';

export default function Rules({ sport }) {
    const request = useApi(sport ? `rules/${sport}` : 'rules');
    useTitle(sport && request.data ? `Reglas de ${request.data.name.toLowerCase()}` : 'Reglas');

    return html`
        <${Loader} request=${request} lines=${5} height=${96}>
            ${rules => rules.sport ? html`<${SportRules} rules=${rules} />` : html`<${GeneralRules} rules=${rules} />`}
        </${Loader}>`;
}

function GeneralRules({ rules }) {
    const sports = useApi('sportsbook/sports');

    return html`
        <h1 class="page-title">${rules.name}</h1>
        <p class="page-intro">La app paga con estas mismas reglas. Cada deporte tiene además las suyas.</p>
        <h2 class="section-title">Por deporte</h2>
        <${Loader} request=${sports} lines=${4} height=${48}>
            ${items => html`
                <ul class="rule-sports">
                    ${items.map(item => html`<li key=${item.code}><${Link} to=${`/app/reglas/${item.code}`} class="chip"><${Icon} name=${sportIcon(item.code)} size=${18} />${item.name}</${Link}></li>`)}
                </ul>`}
        </${Loader}>
        <h2 class="section-title">Para todos los deportes</h2>
        <${RuleList} rules=${rules.rules} level="h3" />`;
}

function SportRules({ rules }) {
    const name = rules.name.toLowerCase();

    return html`
        <h1 class="page-title"><${Icon} name=${sportIcon(rules.sport)} size=${28} />Reglas de ${name}</h1>
        <p class="page-intro">Además de estas, valen las <${Link} to="/app/reglas">reglas para todos los deportes</${Link}>.</p>
        <${RuleList} rules=${rules.rules} level="h2" />
        ${rules.deductions.length > 0 && html`<${Deductions} items=${rules.deductions} />`}
        ${rules.teasers.length > 0 && html`<${Teasers} items=${rules.teasers} />`}
        <p class="page-end"><${Link} to=${`/app/deportes/${rules.sport}`} class="button is-ghost">Ver los eventos de ${name}</${Link}></p>`;
}

function RuleList({ rules, level }) {
    return html`
        <div class="card rules">
            ${rules.map(rule => html`<section key=${rule.title}><${level}>${rule.title}</${level}><p>${rule.text}</p></section>`)}
        </div>`;
}

function Deductions({ items }) {
    const format = useOdds();

    return html`
        <h2 class="section-title">Descuento por un retirado</h2>
        <div class="card rule-table">
            <table class="data">
                <thead><tr><th scope="col">Cuota de quien se retiró</th><th scope="col">Se descuenta de la ganancia</th></tr></thead>
                <tbody>
                    ${items.map(item => html`<tr key=${item.maxOdds}><th scope="row">Hasta ${format(item.maxOdds)}</th><td>${item.percent} %</td></tr>`)}
                    <tr><th scope="row">Más alta</th><td>Nada</td></tr>
                </tbody>
            </table>
        </div>`;
}

function Teasers({ items }) {
    const format = useOdds();
    const legs = Object.keys(items[0].odds);

    return html`
        <h2 class="section-title">Lo que paga un teaser</h2>
        <div class="card rule-table table-scroll">
            <table class="data">
                <thead><tr><th scope="col">Jugadas</th>${items.map(item => html`<th scope="col" key=${item.points}>${item.points} puntos</th>`)}</tr></thead>
                <tbody>
                    ${legs.map(count => html`<tr key=${count}><th scope="row">${count}</th>${items.map(item => html`<td key=${item.points}>${format(item.odds[count])}</td>`)}</tr>`)}
                </tbody>
            </table>
        </div>`;
}
