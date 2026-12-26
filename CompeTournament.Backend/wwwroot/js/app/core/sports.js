const icons = {
    baseball: 'ball-baseball',
    softball: 'ball-baseball',
    basketball: 'ball-basketball',
    soccer: 'ball-football',
    american_football: 'ball-american-football',
    boxing: 'boxing',
    mma: 'karate',
    tennis: 'ball-tennis',
    padel: 'ball-tennis',
    volleyball: 'ball-volleyball',
    domino: 'domino',
    esports: 'device-gamepad-2',
    hockey: 'hockey',
    chess: 'chess',
    horse_racing: 'horse',
    formula1: 'helmet',
    motorsport: 'steering-wheel',
    cycling: 'bike',
    athletics: 'run',
    swimming: 'swimming',
    golf: 'golf',
    contest: 'microphone-2',
    other: 'target'
};

export const sportIcon = code => icons[code] ?? 'target';

export function sides(event) {
    const home = { side: 'HOME', team: event.home, score: event.homeScore };
    const away = { side: 'AWAY', team: event.away, score: event.awayScore };
    return event.homeFirst ? [home, away] : [away, home];
}

export function boardCode(event, side) {
    return event.id * 2 + 100 + (side === sides(event)[0].side ? 1 : 2);
}

export const runnerNumber = selection => Number(selection.code.slice(1));

export function initials(competitor) {
    if (competitor.shortName) {
        return competitor.shortName.slice(0, 4).toUpperCase();
    }

    const words = competitor.name.split(/\s+/).filter(word => word.length > 2);
    return (words.length > 1 ? words.slice(0, 3).map(word => word[0]).join('') : competitor.name.slice(0, 3)).toUpperCase();
}

const cloths = {
    1: '#D7263D', 2: '#F5F5F5', 3: '#1F5FBF', 4: '#F6C945', 5: '#2C8C4A', 6: '#1B1B1B', 7: '#F0792B', 8: '#F29CB7',
    9: '#4EC3C7', 10: '#6A3D9A', 11: '#9AA3AE', 12: '#9ACD32', 13: '#7B4B2A', 14: '#7A1F2B', 15: '#C9B48A', 16: '#5FA8D3'
};

export const clothColor = number => cloths[number] ?? '#51617A';

export function inkOn(color) {
    const [r, g, b] = [1, 3, 5].map(start => parseInt(color.slice(start, start + 2), 16) / 255);
    return 0.2126 * r ** 2.2 + 0.7152 * g ** 2.2 + 0.0722 * b ** 2.2 > 0.36 ? '#0F1621' : '#FFFFFF';
}
