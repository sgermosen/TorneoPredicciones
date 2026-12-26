import { useEffect } from '../core/dom.js';
import { api } from '../core/api.js';
import { navigate } from '../core/router.js';

export default function Competition({ id }) {
    useEffect(() => {
        api.get('sportsbook/competitions').then(items => {
            const competition = items.find(item => item.id === Number(id));
            navigate(competition ? `/app/deportes/${competition.sportCode}?liga=${id}` : '/app/deportes', { replace: true });
        });
    }, [id]);
    return null;
}
