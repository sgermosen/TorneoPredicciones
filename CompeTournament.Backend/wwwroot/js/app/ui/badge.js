import { html, classes } from '../core/dom.js';
import { clothColors, initials, inkOn } from '../core/sports.js';

export function TeamBadge({ team, size = 28 }) {
    const color = /^#[0-9a-f]{6}$/i.test(team?.color ?? '') ? team.color : '#3B4A61';
    const text = team ? initials(team) : '?';
    return html`
        <span class=${classes('team-badge', text.length > 3 && 'is-long')} aria-hidden="true"
              style=${{ '--team': color, '--team-ink': inkOn(color), '--size': `${size}px` }}>${text}</span>`;
}

export function Cloth({ number, label, plain }) {
    if (plain) {
        return html`<span class="cloth is-plain">${label ?? number}</span>`;
    }

    const [color, ink] = clothColors(number);
    return html`<span class="cloth" style=${{ '--team': color, '--team-ink': ink }}>${label ?? number}</span>`;
}

export function Avatar({ name, size = 36, level, progress }) {
    const letters = (name ?? '?').split(/\s+/).filter(Boolean).slice(0, 2).map(word => word[0]).join('').toUpperCase();
    const hue = [...(name ?? '')].reduce((sum, letter) => (sum * 31 + letter.charCodeAt(0)) % 360, 7);
    return html`
        <span class="avatar" style=${{ '--hue': hue, '--size': `${size}px` }} aria-hidden="true">
            ${progress !== undefined && html`<${Ring} value=${progress} size=${size + 8} width=${2.5} />`}
            <span class="avatar-face">${letters}</span>
            ${level !== undefined && html`<span class="avatar-level">${level}</span>`}
        </span>`;
}

export function Ring({ value, size = 44, width = 4, tone = 'accent', children }) {
    const radius = (size - width) / 2;
    const length = 2 * Math.PI * radius;
    const share = Math.min(1, Math.max(0, value || 0));
    return html`
        <span class=${classes('ring', `is-${tone}`)} style=${{ '--size': `${size}px` }}>
            <svg width=${size} height=${size} viewBox=${`0 0 ${size} ${size}`} aria-hidden="true">
                <circle class="ring-track" cx=${size / 2} cy=${size / 2} r=${radius} stroke-width=${width} />
                <circle class="ring-value" cx=${size / 2} cy=${size / 2} r=${radius} stroke-width=${width}
                        stroke-dasharray=${`${length * share} ${length}`} />
            </svg>
            ${children && html`<span class="ring-content">${children}</span>`}
        </span>`;
}
