namespace CompeTournament.Backend.Betting.Catalog
{
    using CompeTournament.Backend.Betting.Bets;
    using CompeTournament.Backend.Betting.Events;
    using CompeTournament.Backend.Betting.Settlement;
    using CompeTournament.Shared.Betting;
    using CompeTournament.Shared.Sportsbook;
    using Microsoft.Extensions.Options;
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;

    public class HouseRules
    {
        private static readonly CultureInfo Spanish = new CultureInfo("es-DO");

        private readonly BettingOptions _options;

        public HouseRules(IOptions<BettingOptions> options)
        {
            _options = options.Value;
        }

        public HouseRulesDto General()
        {
            var reasons = string.Join(", ", VoidReasons.All.Values.Select(r => r.ToLower(Spanish)));
            var rules = new List<HouseRuleDto>
            {
                Rule("Cuando se devuelve una jugada", "Recuperas las fichas que pusiste. En una combinada se quita esa jugada y la cuota se calcula otra vez con las demás."),
                Rule("Cuando se anula un evento", $"Se devuelven todas sus jugadas y se dice el motivo: {reasons}."),
                Rule("La cuota que vale", "Vale la que aparece en tu boleto confirmado. Si cambia antes de confirmar, te avisamos y tú decides."),
                Rule("Mínimos y máximos", $"Con tus fichas personales pones entre {Chips(_options.MinStake)} y {Chips(_options.MaxStake)} fichas en cada jugada, y un boleto paga hasta {Chips(_options.MaxPayout)}. En un sistema, eso se cuenta por combinación. Una combinada lleva hasta {_options.MaxLegs} jugadas y un sistema hasta {_options.MaxLines} combinaciones. Cada grupo pone sus propios límites."),
                Rule("Cancelar una jugada", $"Tienes {Count(_options.CancelMinutes, "minuto")} para cancelarla, siempre que ningún evento haya empezado y la cuota no haya subido. Las jugadas en vivo no se cancelan."),
                Rule("Jugadas en vivo", $"Esperan {Count(_options.LiveDelaySeconds, "segundo")} antes de entrar. Si la cuota cambia en ese tiempo, te preguntamos otra vez."),
                Rule("Cobrar antes de que termine", $"El valor sale de la probabilidad que tiene tu jugada en ese momento, menos un {_options.CashOutMargin:0.#} %. Puedes cobrar todo o una parte. Las condicionales, las reversas y las jugadas con bono no se cobran antes, y cada grupo decide si lo permite."),
                Rule("Jugadas que entran tarde", "Si una jugada entra después de la hora real de inicio, se devuelve."),
                Rule("Resultados corregidos", "Si publicamos mal un resultado, lo corregimos y ajustamos las fichas de todas las jugadas afectadas.")
            };

            return new HouseRulesDto { Name = "Reglas de las jugadas", Rules = rules };
        }

        public HouseRulesDto ForSport(string code)
        {
            var profile = SportProfiles.All.FirstOrDefault(p => p.Code == code);
            if (profile == null)
            {
                return null;
            }

            var isRace = profile.Family == SportFamily.Race;
            var rules = new List<HouseRuleDto> { Rule("Qué resultado vale", profile.ResultRule) };
            rules.AddRange(isRace ? RaceRulesOf(profile) : MatchRulesOf(profile));

            return new HouseRulesDto
            {
                Sport = profile.Code,
                Name = profile.Name,
                Rules = rules,
                Deductions = isRace ? Scratches.Table.Select(t => new DeductionDto { MaxOdds = t.MaxOdds, Percent = t.Percent }).ToList() : new List<DeductionDto>(),
                Teasers = TeaserTable.PointsFor(profile.Code).Select(Teaser).ToList()
            };
        }

        private static IEnumerable<HouseRuleDto> MatchRulesOf(SportProfile profile)
        {
            if (profile.Periods > 0 || profile.Family == SportFamily.Sets)
            {
                yield return Rule("Si no se termina", Unfinished(profile));
            }

            if (profile.AllowsDraw)
            {
                yield return Rule("Empates", "El empate cuenta como un resultado. Si eliges un ganador y empatan, la jugada se pierde. En «Empate no apuesta» se devuelve.");
            }
            else if (profile.Family != SportFamily.Sets)
            {
                yield return Rule("Empates", "Si quedan empatados, la jugada a ganar se devuelve.");
            }

            if (profile.Periods > 0)
            {
                yield return Rule("Justo en la línea", OnTheLine(profile));
            }

            if (profile.HalfShare > 0)
            {
                var names = profile.PeriodShare > 0 ? $"«{profile.HalfName}» y «{profile.PeriodName}» solo cuentan" : $"«{profile.HalfName}» solo cuenta";
                yield return Rule("Jugadas por tramos", $"{names} lo que pasa en ese tramo. Vale si el tramo se completa, aunque el resto no se juegue.");
            }

            if (profile.Family == SportFamily.Runs)
            {
                yield return Rule("Lanzadores abridores", "Puedes pedir que una jugada valga solo si lanzan los abridores anunciados. Si cambia alguno, se devuelve. Si no lo pides, vale lance quien lance.");
            }

            if (profile.EarlyPayoutLead > 0)
            {
                yield return Rule("Pago por ventaja", $"Si tu equipo llega a ganar por {profile.EarlyPayoutLead} {profile.Unit}, tu jugada a ganar se da por acertada aunque después pierda. Vale para directas, combinadas y sistemas hechos antes de empezar. Cada grupo decide si lo usa.");
            }

            var points = TeaserTable.PointsFor(profile.Code);
            if (points.Count > 0)
            {
                yield return Rule("Teaser", $"Mueves la línea {string.Join(", ", points.SkipLast(1).Select(LineText.Number))} o {LineText.Number(points[^1])} puntos a tu favor en {TeaserTable.MinLegs} a {TeaserTable.MaxLegs} jugadas de hándicap o total, y tienen que salir todas. Si una cae justo en la línea, se quita y se paga como si llevaras una menos. Si solo queda una, se devuelve.");
            }
        }

        private static IEnumerable<HouseRuleDto> RaceRulesOf(SportProfile profile)
        {
            yield return Rule("Retirados antes de empezar", $"Si a quien jugaste se retira, la jugada se devuelve. Las jugadas a ganar y a puestos que otros ya tenían pagan menos, según la cuota de quien se retiró. Si se retiran varios, los descuentos se suman hasta un {Scratches.MaxDeduction} %.");
            yield return Rule("Quien no termina", "Quien empieza y no termina, o queda descalificado, pierde.");
            yield return Rule("Empates en la llegada", "Si hay empate en el último puesto que paga, se reparte. Con dos empatados en el primer lugar, cobras como si hubieras jugado la mitad.");
            yield return Rule("Cara a cara", "Gana quien llegue mejor. Si solo termina uno, gana ese. Si uno se retira o no termina ninguno, se devuelve.");

            if (profile.Code == SportProfiles.HorseRacing)
            {
                yield return Rule("Ejemplares que corren sin jugadas", "A veces un ejemplar corre fuera de las jugadas. Si llega primero, para las jugadas gana el que llegó detrás.");
            }
        }

        private static string Unfinished(SportProfile profile)
        {
            const string rest = "Si no se llega, se paga lo que ya no podía cambiar y se devuelve lo demás.";
            if (profile.Family == SportFamily.Sets)
            {
                var tied = profile.SetsToWin - 1;
                return $"Hace falta que un lado gane {profile.SetsToWin} {profile.Unit}. {rest} Por ejemplo, si alguien se retira con {tied} a {tied}, un «más de {LineText.Number(profile.BestOf - 0.5m)}» se paga y el ganador se devuelve.";
            }

            var needed = profile.OfficialPeriods == profile.Periods
                ? $"Hacen falta los {profile.Periods} {profile.PeriodUnit} completos."
                : $"«{profile.WinnerName}» vale desde que se completan {profile.OfficialPeriods} {profile.PeriodUnit}, y la última cuenta aunque el local gane sin batear. Las demás jugadas del juego completo necesitan {profile.Periods}.";
            var total = (int)Math.Round(profile.Mean * 2);
            return $"{needed} {rest} Por ejemplo, con {total} {profile.Unit}, un «más de {LineText.Number(total - 0.5m)}» se paga y un «más de {LineText.Number(total + 0.5m)}» se devuelve.";
        }

        private static string OnTheLine(SportProfile profile)
        {
            const string push = "Si el resultado cae justo en la línea, la jugada se devuelve.";
            return profile.AllowsDraw
                ? $"{push} Una línea como {LineText.Signed(-0.75m)} reparte la jugada en dos: la mitad va a {LineText.Signed(-0.5m)} y la otra mitad a {LineText.Signed(-1m)}."
                : push;
        }

        private static TeaserPayoutDto Teaser(decimal points) => new TeaserPayoutDto
        {
            Points = points,
            Odds = Enumerable.Range(TeaserTable.MinLegs, TeaserTable.MaxLegs - TeaserTable.MinLegs + 1).ToDictionary(legs => legs, legs => TeaserTable.Odds(points, legs).Value)
        };

        private static HouseRuleDto Rule(string title, string text) => new HouseRuleDto { Title = title, Text = text };

        private static string Chips(long value) => value.ToString("N0", Spanish);

        private static string Count(int value, string unit) => value == 1 ? $"1 {unit}" : $"{value} {unit}s";
    }
}
