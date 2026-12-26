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

const light = '#FFFFFF';
const dark = '#111111';
const yellow = '#FFD100';
const cloths = [
    ['#C8102E', light], ['#FFFFFF', dark], ['#0B3D91', light], [yellow, dark], ['#00693E', light],
    [dark, yellow], ['#F57C00', dark], ['#F7A1C4', dark], ['#7EC8E3', dark], ['#5B2A86', light],
    ['#8D9299', dark], ['#B5E61D', dark], ['#6B3F1D', light], ['#6D0F2B', light], ['#EFE2B8', dark],
    ['#19B5A5', dark], ['#1B2440', light], ['#1F3D2B', yellow], ['#C9A7E8', dark], ['#A3126B', light]
];

export const clothColors = number => cloths[(Math.max(1, number) - 1) % cloths.length];

export function inkOn(color) {
    const [r, g, b] = [1, 3, 5].map(start => parseInt(color.slice(start, start + 2), 16) / 255);
    return 0.2126 * r ** 2.2 + 0.7152 * g ** 2.2 + 0.0722 * b ** 2.2 > 0.179 ? '#000000' : '#FFFFFF';
}
