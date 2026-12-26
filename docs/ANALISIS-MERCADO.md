# Análisis de mercado: apuestas deportivas e hípicas

Todas las fuentes se consultaron el 26 de diciembre de 2026.

## 1. Qué es este documento y qué concluye

Copa Amistosa es una app de apuestas entre amigos, hecha con ASP.NET Core y .NET MAUI. No mueve dinero: usa fichas que nunca se compran, venden, regalan ni canjean. Este documento resume cómo trabaja el sector en República Dominicana y fuera, y explica qué se tomó, qué quedó fuera y por qué.

Lo más importante:

1. **El valor de la ficha decide qué es la app.** La ley dominicana excluye los juegos de puro ocio que no produzcan «transferencias económicamente evaluables» ni beneficio para el promotor ([Ley 86-26, art. 3, párrafo](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf)). Vender fichas, cobrar entrada o dar premios con valor pondría en riesgo esa condición. Por eso el canje de premios dentro de los grupos es el punto más delicado (lectura propia, sección 7).
2. **El mercado local tiene reglas propias.** Hay [siete operadores en línea autorizados](https://www.casinos.gob.do/juegos-autorizados/juegos-de-azar-por-internet/), la [Ley 86-26, art. 94](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf) lleva a -13.00 las jugadas múltiples que caen entre -10.01 y -12.99, y el hipódromo paga por fondo común con sus propias escalas (sección 2).
3. **Las casas se parecen en el menú y se separan en los casos raros.** Ante una pata anulada dentro de una jugada del mismo partido, seis reglamentos oficiales no dan la misma respuesta (sección 3).
4. **Cada pata suma margen para la casa.** Dos patas a -110 dejan 8.9 %. Con la regla legal dominicana, que las lleva a -130, 21.7 % (cálculo propio, sección 8).
5. **Las protecciones sirven también sin dinero.** Bajar un límite vale al momento; subirlo espera 24 horas y pide confirmación, como en la [norma británica](https://www.gamblingcommission.gov.uk/consultation-response/definition-of-deposit-limits-in-the-remote-gambling-and-software-technical/annex-2-rts-12-wording-in-full-from-30-september-2026) (sección 6).
6. **Se premia acertar, no apostar más.** Quedan fuera ruletas, cofres, sorteos y puntos por monto jugado (sección 5).
7. **Programar también trae responsabilidad.** La ley prevé de 2 a 5 años de prisión para quien diseñe aplicaciones con las que se puedan comercializar juegos de azar no autorizados ([Ley 86-26, art. 163](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf)). Por eso «sin dinero» se trata como requisito técnico.

Cómo leerlo:

- Cada hecho lleva su enlace en la misma línea o fila. «(Sin segunda verificación)» marca lo que se leyó en una fuente y no se contrastó otra vez.
- «Cálculo propio» y «lectura propia» marcan cuentas e interpretaciones de este documento. Lo legal es lectura propia, no asesoría.
- «En Copa Amistosa» describe la decisión de producto, no una fecha de entrega.
- Los sitios que el regulador dominicano declara no autorizados no se nombran ni se enlazan. La [lista oficial](https://www.casinos.gob.do/juegos-autorizados/operadores-no-autorizados/) es pública.

## 2. El mercado dominicano

### Operadores en línea

El regulador publica dos listas: la de [autorizados](https://www.casinos.gob.do/juegos-autorizados/juegos-de-azar-por-internet/), con siete operadores, y la de [no autorizados](https://www.casinos.gob.do/juegos-autorizados/operadores-no-autorizados/), con 81 entradas. No son 81 empresas: hay dominios repetidos y sitios que no son casas de apuestas.

| Operador | Licencia en línea | Qué se ve en su producto | Fuente |
|---|---|---|---|
| SuperBets | No indica modalidad | En vivo, carreras de caballos, «Sí / No», retos y club; su app Android se baja de la web, fuera de Google Play | [lista](https://www.casinos.gob.do/juegos-autorizados/juegos-de-azar-por-internet/), [web](https://www.superbets.do/), [app](https://www.superbets.do/app) |
| Betcris | No indica modalidad | En el país desde mayo de 2015; 13 sucursales en julio de 2023 | [lista](https://www.casinos.gob.do/juegos-autorizados/juegos-de-azar-por-internet/), [prensa](https://focusgn.com/latinoamerica/la-casa-de-apuestas-deportivas-betcris-celebra-su-8-aniversario-en-republica-dominicana) |
| Juancito Sport | Deportes | Nació en 1987 y dice tener más de 100 sucursales; en vivo, jugadas de jugador y creador de jugadas | [lista](https://www.casinos.gob.do/juegos-autorizados/juegos-de-azar-por-internet/), [empresa](https://www.juancitosport.com.do/nosotros/), [reglas](https://www.juancitosport.com.do/reglas/) |
| Gogo Banca | Deportes | 7 locales; en vivo, línea asiática, e-Sports, caballos y «Cerrar Apuesta» | [lista](https://www.casinos.gob.do/juegos-autorizados/juegos-de-azar-por-internet/), [locales](https://gogobanca.com/locaciones.html), [reglamento](https://gogobanca.com/reglamento.html), [cierre](https://gogobanca.com/cerrar_apuesta.html) |
| Orobet | Casino y deportes | Anuncia app, en vivo, cash out y transmisión con saldo o apuesta activa | [lista](https://www.casinos.gob.do/juegos-autorizados/juegos-de-azar-por-internet/), [deportes](https://orobet.do/es/sportsbook/sports) |
| VIP987 | Casino y deportes | No se pudo abrir su web el día de la consulta | [lista](https://www.casinos.gob.do/juegos-autorizados/juegos-de-azar-por-internet/) |
| Appuesta | Deportes | Anuncia «más de 50 deportes y competencias», límites, pausa y autoexclusión | [lista](https://www.casinos.gob.do/juegos-autorizados/juegos-de-azar-por-internet/), [prensa](https://focusgn.com/latinoamerica/la-plataforma-appuesta-inicia-operaciones-en-republica-dominicana), [web](https://www.appuesta.do/) |

- Bancas físicas: los gremios contaban 1,822 registradas en [2017](https://listindiario.com/la-republica/2017/05/25/467419/el-pais-esta-inundado-de-bancas-para-las-apuestas.html) y unas 3,500 en [noviembre de 2025](https://elnacional.com.do/deportes/industria-de-apuestas-en-republica-dominicana_540566.html). La ley habla de más de 71,000 bancas «de lotería y deportivas» registradas, sin separarlas ([Ley 86-26, considerando segundo](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf), sin segunda verificación).
- Deporte rey: en 2017 el presidente de la asociación de bancas estimaba que los siete meses de Grandes Ligas reunían el 80 % de las apuestas ([Listín Diario](https://listindiario.com/la-republica/2017/05/25/467419/el-pais-esta-inundado-de-bancas-para-las-apuestas.html)). Es una estimación del gremio, no una estadística.

### Cómo se lee la pizarra

La mayoría lee cuota americana: el signo menos marca al favorito y el más, al no favorito. Con -148 se arriesgan 148 para ganar 100 y con +130 se ganan 130 por cada 100; en decimal, 1.68 y 2.30 ([labanca.do](https://labanca.do/cuotas/lidom/)). Al favorito le dicen macho y al no favorito, hembra ([Listín Diario](https://listindiario.com/el-deporte/2022/10/17/743823/cuando-las-hembras-son-las-ganadoras.html)). Ejemplo propio con equipos inventados:

| Equipo | A juego | Run line | Total | Al solo |
|---|---|---|---|---|
| Visitante (hembra) | +130 | +1.5 a -150 | Más de 8.5 a -110 | Más de 3.5 a -120 |
| De casa (macho) | -148 | -1.5 a +130 | Menos de 8.5 a -110 | Más de 4.5 a -120 |

### Jugadas y nombres locales

| Jugada | Qué se acierta | Dónde se ve | En Copa Amistosa |
|---|---|---|---|
| A juego | El ganador | [Reglamento 530-99](https://fc-abogados.com/reglamento-no-530-99-para-la-administracion-y-cobro-de-las-licencias-a-las-bancas-deportivas/) | Sí: «A ganar» |
| Run line | Hándicap de 1.5 carreras | [labanca.do](https://labanca.do/cuotas/lidom/), [Juancito](https://www.juancitosport.com.do/reglas/) | Sí, con líneas alternas |
| Carreraje | Más o menos del total de carreras | [Juancito](https://www.juancitosport.com.do/reglas/) | Sí |
| Al solo | El total de un equipo | [Juancito](https://www.juancitosport.com.do/reglas/) | Sí: «Solo de», con el nombre del equipo |
| Medio tiempo | Béisbol a 5 entradas | [Juancito](https://www.juancitosport.com.do/reglas/) | Sí: «Primeras 5 entradas» |
| Primer tercio | Béisbol a 3 entradas completas | [Juancito](https://www.juancitosport.com.do/reglas/) | No por ahora |
| PA | Qué equipo anota primero, en cualquier entrada | [Juancito](https://www.juancitosport.com.do/reglas/) | No de serie; el grupo puede crearla como mercado especial |
| HCE | La suma de hits, carreras y errores | [Juancito](https://www.juancitosport.com.do/reglas/) | No de serie; igual que la anterior |
| Bases recorridas | Hit 1, doble 2, triple 3, jonrón 4 | [Juancito](https://www.juancitosport.com.do/reglas/) | No por ahora: exige datos por jugador |
| Serie de MLB | Los 3 primeros juegos; con uno solo se cancela | [Juancito](https://www.juancitosport.com.do/reglas/) | No por ahora |
| Parley | Un boleto con varias jugadas que solo cobra si todas se dan | [labanca.do](https://labanca.do/cuotas/calculadora-parley/) | Sí: «Combinada» |
| Tisa o tiza | Teaser: puntos a favor a cambio de menos pago | [Juancito](https://www.juancitosport.com.do/reglas/) | Sí, en baloncesto y fútbol americano |
| Round robin, condicional y reverse | Sistemas y jugadas en cadena | [boleto de Juancito](https://deportes.juancitosport.com.do/BOSSWagering/Sportsbook/InternetBetTaker/?siteid=jssport&lng=es-ES) | Sí |
| Espacios abiertos | Un parley con hasta 2 huecos para llenar en 90 días | [Gogo](https://gogobanca.com/reglamento.html) | No |

### Límites y cash out

| Casa | Mínimo | Tope de pago | Combinadas | Cash out | Fuente |
|---|---|---|---|---|---|
| Juancito Sport | 100 pesos | 15,000,000 de pesos por parley; 1,500,000 en múltiples del mismo usuario o grupo | Parley 12, round robin 8, teaser 7, condicional 5, reverse 4 | No encontrado | [términos](https://www.juancitosport.com.do/banca/terminos/), [boleto sin sesión](https://deportes.juancitosport.com.do/BOSSWagering/Sportsbook/InternetBetTaker/?siteid=jssport&lng=es-ES) |
| SuperBets | 5 pesos en la web | Sin dato | Sin límite de eventos | Total y parcial, según se deduce de sus reglas | [preguntas](https://www.superbets.do/informacion/preguntas-frecuentes), [reglas](https://www.superbets.do/informacion/reglas-de-deportes) |
| Orobet | 0.10 dólares o 5 pesos | 200,000 dólares o 12,500,000 pesos | Cuota máxima 2000 | Simples y boleto completo | [reglas](https://orobet.do/es/sportsbook-rules) |
| Gogo Banca | Sin dato | «$150 000 o su equivalente en moneda local» por parley | Tabla publicada de 2 a 15 equipos | Directas y parleys: a juego, totales y hándicap | [reglamento](https://gogobanca.com/reglamento.html), [cierre](https://gogobanca.com/cerrar_apuesta.html) |
| Copa Amistosa | 10 fichas; 1 en grupo | 1,000,000 de fichas; 500,000 en grupo | 15 patas y 500 líneas | Total, parcial y automático | valores de fábrica |

### Cuándo vale una jugada

Un partido suspendido puede valer en una casa y anularse en otra. Por eso la regla debe verse en el boleto.

| Jugada | Reglamento 530-99 ([arts. 8 a 10](https://fc-abogados.com/reglamento-no-530-99-para-la-administracion-y-cobro-de-las-licencias-a-las-bancas-deportivas/)) | Casa dominicana | Casa de fuera | En Copa Amistosa |
|---|---|---|---|---|
| Béisbol, ganador | Si el que pierde bateó la 5.ª | [Juancito](https://www.juancitosport.com.do/reglas/), igual; [SuperBets](https://www.superbets.do/informacion/reglas-de-deportes), 5 entradas o 4.5 | [FanDuel](https://massgaming.com/wp-content/uploads/FanDuel-House-Rules-11.5.26.pdf), 5 o 4.5 | 5 de 9 entradas |
| Béisbol, hándicap | Sin dato | [Juancito](https://www.juancitosport.com.do/reglas/), como el ganador; [SuperBets](https://www.superbets.do/informacion/reglas-de-deportes), 9 u 8.5 | [FanDuel](https://massgaming.com/wp-content/uploads/FanDuel-House-Rules-11.5.26.pdf), 9 u 8.5 | 5 de 9 entradas |
| Béisbol, total | Con la 9.ª | [SuperBets](https://www.superbets.do/informacion/reglas-de-deportes), 9 u 8.5 | [FanDuel](https://massgaming.com/wp-content/uploads/FanDuel-House-Rules-11.5.26.pdf), 9 u 8.5 | Juego completo |
| Baloncesto | Medio tiempo, solo a juego; totales, partido finalizado | [Juancito](https://www.juancitosport.com.do/reglas/), todos los tiempos regulares | [BetMGM](https://massgaming.com/wp-content/uploads/BetMGM-House-Rules-11.5.26.pdf), 43 minutos en NBA | Ganador y hándicap, 2 de 4 cuartos; totales, completo |
| Fútbol americano | Igual que baloncesto | [Juancito](https://www.juancitosport.com.do/reglas/), todos los tiempos regulares | [Caesars](https://massgaming.com/wp-content/uploads/Caesars-House-Rules-11.5.26.pdf), 50 minutos; [FanDuel](https://massgaming.com/wp-content/uploads/FanDuel-House-Rules-11.5.26.pdf), 10 minutos del último cuarto | Igual que baloncesto |
| Hockey | 2.º período, solo a juego | [Juancito](https://www.juancitosport.com.do/reglas/), todos los tiempos regulares | [BetMGM](https://massgaming.com/wp-content/uploads/BetMGM-House-Rules-11.5.26.pdf) y [FanDuel](https://massgaming.com/wp-content/uploads/FanDuel-House-Rules-11.5.26.pdf), 55 minutos (sin segunda verificación) | Ganador y hándicap, 2 de 3 períodos; totales, completo |
| Lanzador abridor | Sin dato | [SuperBets](https://www.superbets.do/informacion/reglas-de-deportes) marca (PL) y cancela si cambia; sin marca es «Acción» | [FanDuel](https://massgaming.com/wp-content/uploads/FanDuel-House-Rules-11.5.26.pdf), «Action» salvo que se condicione | Opción de abridores anunciados por pata |
| Fórmula 1, ganador | Sin dato | [Juancito](https://www.juancitosport.com.do/reglas/), si arranca el 60 % de los anunciados; vale el podio del día | [DraftKings](https://massgaming.com/wp-content/uploads/DraftKings-House-Rules-10.7.26.pdf), primer resultado provisional | Resultado confirmado, con corrección registrada |

### La regla legal del parley

- Toda jugada múltiple que caiga entre -10.01 y -12.99 pasa a -13.00 para los dos lados ([Ley 139-11, art. 3, párrafo V](https://dgii.gov.do/legislacion/leyesTributarias/Documents/Codigo%20Tributario%20y%20leyes%20que%20lo%20modifican%20y%20complementan/139-11.pdf); [Ley 86-26, art. 94](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf)). Sustituye a la conversión a 10-12 del [Reglamento 530-99, art. 9](https://fc-abogados.com/reglamento-no-530-99-para-la-administracion-y-cobro-de-las-licencias-a-las-bancas-deportivas/).
- En formato americano, -13.00 equivale a -130. Es lectura propia, coherente con la opción «ApplyParlayRule130» del [boleto de Juancito](https://deportes.juancitosport.com.do/BOSSWagering/Sportsbook/InternetBetTaker/?siteid=jssport&lng=es-ES).
- Dos patas a -110 ganan 2.645 por ficha; a -130, 2.130. Con tres patas baja de 5.958 a 4.538 (cálculo propio).
- En Copa Amistosa es una opción del grupo, apagada de fábrica. La norma está en el capítulo de las bancas deportivas y no alcanza a un juego de fichas (lectura propia).

### Hipismo local

El Hipódromo V Centenario, que opera la [Comisión Hípica Nacional](https://chn.gob.do/phocadownload/RESOLUCIONES/2024/RESOLUCION%2001-2024%20HIPODROMO%20CHARLES%20TOWN.pdf), corre martes y sábado: seis carreras, una cada 30 minutos desde las 3:00 p. m. ([programa del 26-dic-2026](https://hvc.com.do/wp-content/uploads/2026/12/Prog.-HVC.-Sabado-26-Diciembre-2026-1.pdf)). Se juega por fondo común, desde 20 pesos ([cómo jugar](https://hvc.com.do/como-jugar/)). Los porcentajes salen de la [Resolución 11-2017](https://chn.gob.do/index.php/marco-legal/category/18-resoluciones-2017?download=29:resolucion-no-11-2017).

| Jugada | Qué se acierta | Parte para los ganadores | Si nadie acierta |
|---|---|---|---|
| Ganador | El primero | 75.75 % ([Res. 11-2017](https://chn.gob.do/index.php/marco-legal/category/18-resoluciones-2017?download=29:resolucion-no-11-2017)) | Sin caso revisado |
| Place | Que llegue primero o segundo | 75.75 % ([Res. 11-2017](https://chn.gob.do/index.php/marco-legal/category/18-resoluciones-2017?download=29:resolucion-no-11-2017)) | Sin caso revisado |
| Quiniela hípica | Los dos primeros, sin orden | 50.40 % ([Res. 11-2017](https://chn.gob.do/index.php/marco-legal/category/18-resoluciones-2017?download=29:resolucion-no-11-2017)) | Dos mitades, una por ejemplar ([7-abr-2026](https://hvc.com.do/wp-content/uploads/2026/04/DIVIDENDOS-V-CENTENARIO-MARTES-07-ABRIL-2026.pdf)) |
| Exacta | Los dos primeros, en orden | 50.40 % ([Res. 11-2017](https://chn.gob.do/index.php/marco-legal/category/18-resoluciones-2017?download=29:resolucion-no-11-2017)) | Cobran quien puso bien al primero y quien puso bien al segundo ([17-oct-2026](https://hvc.com.do/wp-content/uploads/2026/10/DIVIDENDOS-V-CENTENARIO-SABADO-17-DE-OCTUBRE-2026.pdf)) |
| Trifecta | Los tres primeros, en orden | 50.40 % ([Res. 11-2017](https://chn.gob.do/index.php/marco-legal/category/18-resoluciones-2017?download=29:resolucion-no-11-2017)) | Baja a 2, a 1 y, si no, devuelve ([Reglamento 352-99](https://hvc.com.do/wp-content/uploads/2023/09/Reglamento-Hipico-No.-352-99.pdf)) |
| Cuadrifecta | Los cuatro primeros, en orden | 50.40 % ([Res. 11-2017](https://chn.gob.do/index.php/marco-legal/category/18-resoluciones-2017?download=29:resolucion-no-11-2017)) | Baja a 3, 2, 1 y, si no, devuelve ([Reglamento 352-99](https://hvc.com.do/wp-content/uploads/2023/09/Reglamento-Hipico-No.-352-99.pdf); caso real, [22-dic-2026](https://hvc.com.do/wp-content/uploads/2026/12/DIVIDENDOS-V-CENTENARIO-MARTES-22-DE-DICIEMBRE-2026.pdf)) |
| Pentafecta | Los cinco primeros, en orden | 50.40 % ([Res. 03-2018](https://chn.gob.do/index.php/marco-legal/category/19-resoluciones-2018?download=33:resolucion-03-2018-dispone-la-creacion-de-la-jugada-pentafecta)) | Se acumula |
| Dupleta | Los ganadores de dos carreras seguidas | 49.60 % ([Res. 11-2017](https://chn.gob.do/index.php/marco-legal/category/18-resoluciones-2017?download=29:resolucion-no-11-2017)) | Dos mitades, una por carrera ([27-dic-2025](https://hvc.com.do/wp-content/uploads/2025/12/DIVIDENDOS-V-CENTENARIO-SABADO-27-DE-DICIEMBRE-2025.pdf)) |
| Pool de 3, 4, 5 y 6 | Los ganadores de 3 a 6 carreras seguidas | 49.60 % ([Res. 11-2017](https://chn.gob.do/index.php/marco-legal/category/18-resoluciones-2017?download=29:resolucion-no-11-2017)); en la práctica el de 6 reparte 47.616 % (sección 11) | En el de 6, 60 % a quien más acierta y 40 % al nivel siguiente ([Reglamento 352-99](https://hvc.com.do/wp-content/uploads/2023/09/Reglamento-Hipico-No.-352-99.pdf)) |

- Pool de 6: el cuadro cuesta el producto de los ejemplares marcados por carrera × 16 pesos, más 20 fijos. La papeleta sale en 36 pesos ([cómo jugar](https://hvc.com.do/como-jugar/), [Res. 01-2021](https://chn.gob.do/index.php/marco-legal/category/29-resoluciones-2021?download=207:resolucion-no-01-2021-establece-que-el-cobro-de-veinte-pesos-sea-aplicado-al-cien-por-ciento-al-poolpote-dominicano)).
- Poolpote: 20,932,276.94 pesos el día de la consulta ([hipódromo](https://hvc.com.do/)). Solo lo cobra un boleto único con los 6 aciertos, que recibe el 75 % del acumulado ([Decreto 480-19](https://chn.gob.do/index.php/marco-legal/category/15-decretos?download=188:decreto-480-19-que-modifica-el-reglamento-hipico)).
- Redondeo: el dividendo por peso baja a .00, .25, .50 o .75, con un mínimo de 21 pesos por cada 20 ([Reglamento 352-99](https://hvc.com.do/wp-content/uploads/2023/09/Reglamento-Hipico-No.-352-99.pdf), [dividendos oficiales](https://hvc.com.do/dividendos-hipodromo-v-centenario/)).
- Retirado: en los pools lo sustituye el favorito. Llave: dos ejemplares que cuentan como uno. Field: del 12 en adelante, como uno solo ([Reglamento 352-99](https://hvc.com.do/wp-content/uploads/2023/09/Reglamento-Hipico-No.-352-99.pdf)).
- Descartado: corre por el premio, pero no cuenta para las jugadas. El 22-dic-2026 ganó el 5 la cuarta carrera y para el pool contó el 2 ([informe del jurado](https://hvc.com.do/wp-content/uploads/2026/12/INFORME-DEL-JURADO-22-12-2026.pdf)).
- Las agencias hípicas no pueden vender apuestas deportivas (art. 101) y las jugadas hípicas virtuales piden licencia (art. 103) ([Ley 86-26](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf)).
- En Copa Amistosa: fondos con tres juegos de reglas (Amistosa sin descuento, Internacional y Dominicana), box, fijo y rueda, colores de mandil y «la línea» marcada en el programa.

## 3. Casas internacionales

Estas casas tienen licencia en Estados Unidos y sus reglamentos los publica el regulador de Massachusetts. Ninguna figura entre los [siete autorizados](https://www.casinos.gob.do/juegos-autorizados/juegos-de-azar-por-internet/) en República Dominicana. Se citan por cómo resuelven cada caso, no como recomendación. «No comprobado» quiere decir que no se leyó en una fuente oficial.

| Casa | Pata anulada en una jugada del mismo partido | Cash out | Teaser | Round robin y sistemas | Jugar con otros | Reglamento |
|---|---|---|---|---|---|---|
| DraftKings | Se quita y se recalcula; en MMA prepartido se anula entera | Sí; si la oferta cambia durante la espera, se rechaza | 2 a 6 equipos; anulada o empatada baja un nivel, y con 2 equipos se devuelve | Round robin | Quinielas públicas o privadas creadas por clientes | [7-oct-2026](https://massgaming.com/wp-content/uploads/DraftKings-House-Rules-10.7.26.pdf) |
| FanDuel | Se quita y se recalcula | Total y parcial; si falla, puede llegar otra oferta | Se quita la pata; con 2 equipos se devuelve | Round robin | Pass the Leg: 2 personas o más, de 3 a 25 patas, cada quien con su dinero ([prensa](https://casinobeats.com/2025/11/26/thanksgiving-football-parlays-fanduel-holiday-group-betting/)) | [5-nov-2026](https://massgaming.com/wp-content/uploads/FanDuel-House-Rules-11.5.26.pdf) |
| Caesars | Se recalcula; en [2023](https://massgaming.com/wp-content/uploads/Caesars-House-Rules-3.8.23.pdf) se anulaba entera | Sí, mientras todas las selecciones pendientes sigan abiertas | 2 a 8 equipos; si queda una pata, se paga como simple a precio de teaser | Round robin | No comprobado | [5-nov-2026](https://massgaming.com/wp-content/uploads/Caesars-House-Rules-11.5.26.pdf) |
| BetMGM | Se recalcula en MLB, NBA, NFL, NHL y NCAA; en el resto se anula entera | Sí, sin detalle en el reglamento | Baja un nivel; con 2 equipos se cancela | De 3 a 8 selecciones, con fijas | No comprobado | [5-nov-2026](https://massgaming.com/wp-content/uploads/BetMGM-House-Rules-11.5.26.pdf) |
| Penn (theScore Bet) | Prepartido, se recalcula; en vivo, se anula entera | Sí, con espera; no en apuestas de bono | Se quita la pata y se recalcula | No comprobado | No comprobado | [23-may-2025](https://massgaming.com/wp-content/uploads/Penn-Sports-Interactive-House-Rules-5.23.25.pdf) |
| Bally | Anulada, se devuelve todo; empatada, se quita | Simples y combinadas, antes y en vivo; no con bonos | «Teaser+»: se quita la pata y se recalcula | Sistemas de hasta 12 selecciones, con fijas | No comprobado | [24-sep-2026](https://massgaming.com/wp-content/uploads/Bally-Bet-House-Rules-9.24.26.pdf) |

Estos datos de la tabla se leyeron en el documento de su fila, sin segunda verificación: el round robin y los sistemas, salvo BetMGM; el número de equipos del teaser de Caesars y todo el de Penn y Bally; el cash out de FanDuel, BetMGM, Penn y Bally; la pata empatada de Bally, y que en Pass the Leg cada quien pone su dinero.

| Función | Cómo funciona fuera | En Copa Amistosa |
|---|---|---|
| Creador de jugada del mismo partido | La casa da un precio propio para el conjunto, no el producto de las cuotas ([Penn](https://massgaming.com/wp-content/uploads/Penn-Sports-Interactive-House-Rules-5.23.25.pdf), sin segunda verificación) | «Crear jugada». Si una parte se anula y ninguna pierde, se devuelve toda la jugada: una sola regla para todos los deportes |
| Pago anticipado | [SuperBets](https://www.superbets.do/informacion/reglas-de-deportes) paga al ganador prepartido si saca 5 carreras, 2 goles en fútbol, 3 en hockey, 18 puntos en baloncesto o 17 en fútbol americano (sin segunda verificación). [Sportradar](https://docs.sportradar.com/resources/unified-odds-feed/static/assets/Pre-Match%20Betting%20Rules%20Document%20July%2026.pdf) lo ofrece como mercado aparte: 1up, 2up y 3up | Mismos umbrales. Activo en las jugadas personales; en los grupos, opción apagada de fábrica |
| Combinada con margen de fallo | Progressive Parlay de [DraftKings](https://massgaming.com/wp-content/uploads/DraftKings-House-Rules-10.7.26.pdf): mínimo 3 patas, cobra aunque falle alguna. Flex Parlay de [Caesars](https://massgaming.com/wp-content/uploads/Caesars-House-Rules-11.5.26.pdf): la persona elige el mínimo de aciertos | No entra. Un sistema cubre la misma idea con cuentas a la vista |
| Protección por lesión | Bet Protect+ de [FanDuel](https://massgaming.com/wp-content/uploads/FanDuel-House-Rules-11.5.26.pdf) cuesta el 3 % de lo apostado. Bet Defense de [BetMGM](https://massgaming.com/wp-content/uploads/BetMGM-House-Rules-11.5.26.pdf) devuelve la jugada de jugador si este se lesiona en el primer cuarto y no vuelve, en NBA y NFL (sin segunda verificación) | No entra: no hay jugadas de jugador |
| Cambio de cuota al confirmar | [Caesars](https://massgaming.com/wp-content/uploads/Caesars-House-Rules-11.5.26.pdf) da tres modos y nunca coloca a peor precio si se movió la línea. [Reino Unido](https://www.gamblingcommission.gov.uk/standards/remote-gambling-and-software-technical-standards/rts-2-displaying-transactions) no deja que aceptar todo venga activado | Exacta, igual o mejor (de fábrica) o cualquiera |
| Espera en vivo | 8, 7 o 6 segundos según la cobertura, con tope de 15 ([Sportradar](https://docs.sportradar.com/resources/mts/docs/features/live-time-delay)) | 4 segundos y nueva revisión de cuota y estado |
| Datos caídos | Señal de vida cada 10 segundos; a los 20 sin señal se da por caído el proveedor ([Sportradar](https://docs.sportradar.com/uof/data-and-features/messages/system/alive)) | Se suspenden los mercados a los 60 segundos sin datos |
| Jugadas relacionadas | No se combinan fuera del creador. Si entra una por error, [DraftKings](https://massgaming.com/wp-content/uploads/DraftKings-House-Rules-10.7.26.pdf) anula el parley, [FanDuel](https://massgaming.com/wp-content/uploads/FanDuel-House-Rules-11.5.26.pdf) puede pagarla como simples y [Caesars](https://massgaming.com/wp-content/uploads/Caesars-House-Rules-11.5.26.pdf) pone todo en la de mayor cuota | Se rechazan antes de confirmar |
| Empate por un puesto | Se paga lo apostado × puestos ÷ empatados × cuota ([BetMGM](https://massgaming.com/wp-content/uploads/BetMGM-House-Rules-11.5.26.pdf), [DraftKings](https://massgaming.com/wp-content/uploads/DraftKings-House-Rules-10.7.26.pdf)) | Igual |
| Topes | [DraftKings](https://massgaming.com/wp-content/uploads/DraftKings-House-Rules-10.7.26.pdf): mínimo de 0.10 dólares y pago neto de hasta 1,650,000. [FanDuel](https://massgaming.com/wp-content/uploads/FanDuel-House-Rules-11.5.26.pdf): mínimo de 0.09 y ganancia de hasta 1,000,000 por apuesta | Tope de pago por jugada: uno en lo personal y otro en cada grupo |
| Transmisión de partidos | Solo se vio anunciada en [Orobet](https://orobet.do/es/sportsbook/sports); no comprobada en las casas de esta tabla | No entra: los derechos son de otros |
| Apuestas a cada lanzamiento | Grandes Ligas y sus operadores las limitaron a 200 dólares y las sacaron de los parlays en noviembre de 2025 ([MLB](https://www.mlb.com/press-release/press-release-mlb-in-collaboration-with-major-sportsbook-partners-announce-new-limits-on-pitch-level-markets)) | No entra |

## 4. Apps sociales y juegos gratis

| Formato | Dónde se vio | Qué enseña | En Copa Amistosa |
|---|---|---|---|
| Banco virtual igual para todos | [Concurso de fichas](https://intercom.help/entertainment-only-help-center/en/articles/16532219-what-is-a-shares-contest): mismas unidades, sin compra ni canje, gana quien termina con más (sin segunda verificación) | Nadie entra con ventaja | «Fichas de torneo», sin recargas |
| Pronósticos con confianza | [Pick'em privado](https://intercom.help/entertainment-only-help-center/en/articles/15925865-nfl-pick-em-private-contests-commissioner-setup-confidence-spreads-totals): de 16 a 1 puntos y línea congelada (sin segunda verificación) | Obliga a decidir en qué se cree más | Pronósticos, marcador exacto, contra la línea y confianza |
| Survivor | [Guía para organizadores](https://intercom.help/splashsports-helpcenter/en/articles/11585080-nfl-survivor-settings-for-commissioners): hasta 4 vidas (sin segunda verificación). En [Derby Wars](https://blog.derbywars.com/official-rules-1/), si todos los que eligieron fallan, nadie sale | Hay que publicar antes qué pasa si caen todos | De 1 a 3 vidas; también con caballos |
| Llave de eliminación | [Yahoo](https://help.yahoo.com/kb/SLN6654.html): 1, 2, 4, 8, 16 y 32 puntos por ronda, 192 en total (sin segunda verificación) | El final pesa más que el principio | De 4 a 64, con bono por sorpresa |
| Siete carreras | [ITV7](https://itv7.itv.com/terms): gratis, un caballo en cada una de 7 carreras; al que no corre lo cambia el favorito | Una cita fija y fácil de explicar | Plantilla «Siete carreras» |
| Racha | [ESPN](https://espnpressroom.com/press-release/espn-launches-new-streak-inside-espn-fantasy-app/): una elección a la vez y gana la racha más larga (nota de 2017, sin segunda verificación) | Engancha sin pedir volumen | Torneo «Racha» |
| Pregunta en directo | [Twitch](https://dev.twitch.tv/docs/api/predictions): de 2 a 10 opciones; si nadie resuelve en 24 horas, devuelve (sin segunda verificación) | Siempre hace falta una salida si no hay resultado | De 2 a 20 opciones; devuelve a los 7 días |
| Apuesta con juez | [FinalCall](https://apps.apple.com/us/app/id6761139857): nombra un juez y lleva la cuenta por amigo sin manejar dinero (sin segunda verificación) | Lo difícil es ponerse de acuerdo en quién ganó | Retos por acuerdo, juez o voto |
| Organizador vigilado | [Sleeper](https://support.sleeper.com/en/articles/4251896-which-commish-actions-trigger-a-league-message): diez acciones del organizador avisan solas al grupo (sin segunda verificación) | El poder a la vista evita peleas | Bitácora del grupo y avisos |

- Cobrar por entrar cambia el juego. [Yahoo](https://legal.yahoo.com/us/en/yahoo/terms/product-atos/fantasy-football/pickem/) prohíbe usar su pick'em para apostar y [Pigskin Pick'em](https://pigskinpickem.com/home/tos) avisa que una liga con cuota o premios puede ser juego ilegal en algunos lugares. La [UEFA](https://www.uefa.com/uefachampionsleague/news/0260-1012db888a31-81ce728f6ff6-1000--champions-league-predict-six-terms-and-conditions-202627/) prohíbe cobrar entrada en las ligas de usuarios de su Predict Six (sin segunda verificación).
- El desempate se publica antes. [Santa Anita](https://www.santaanita.com/assets/rkhnw24d6im5/3GEC9hlxvFQiHXesK9bKwS/9f9fb4e33d459826aeb125262d14fbb9/2020_Handicapping_Contest_Rules-2025.pdf) usa una cascada larga y al final un dado. En los torneos de pronósticos de Copa Amistosa la cascada termina en premio compartido, nunca en sorteo.
- Las selecciones ajenas se ocultan hasta el cierre. Fuera suele ser una opción del organizador ([ajustes de un concurso privado](https://intercom.help/entertainment-only-help-center/en/articles/16532158-nfl-shares-commissioner-picks-settings-visibility-manager-picks), sin segunda verificación). En la app, los torneos lo hacen siempre y las jugadas del grupo lo traen activado.
- Decir que no se mueve dinero no evita la etiqueta: [WagerLab](https://apps.apple.com/us/app/wagerlab-place-track-bets/id1460332027) lo avisa en su ficha y aun así sale en la App Store con 18+ y como juego simulado.
- La doble moneda con premio pierde terreno. En 2026 entraron en vigor leyes que la vetan en California ([DLA Piper](https://www.dlapiper.com/insights/publications/intellectual-property-news/2026/states-prohibit-dual-currency-game-models-key-implications)) y en Indiana, Luisiana y Oklahoma ([InfoLawGroup](https://www.infolawgroup.com/insights/2026/7/27/sweepstakes-casino-laws-in-2026-new-bans-proposed-legislation-and-regulatory-trends)) (sin segunda verificación).

## 5. Gamificación con cabeza

Qué se usa:

| Recurso | En qué se apoya | En Copa Amistosa |
|---|---|---|
| Racha fácil de mantener | Al separar la racha de la meta diaria, la retención a 14 días subió 3.3 % ([Duolingo](https://blog.duolingo.com/improving-the-streak), sin segunda verificación) | La racha pide una jugada al día y el bono diario tiene protector. Sin avisos de presión |
| Liga semanal opcional | Se puede salir de la liga ([Duolingo](https://blog.duolingo.com/duolingo-leagues-leaderboards/), sin segunda verificación) | Grupos de 25; suben 7, bajan 5 y se puede ocultar |
| Experiencia por dificultad | No incitar a subir la apuesta ([RTS 14A](https://www.gamblingcommission.gov.uk/standards/remote-gambling-and-software-technical-standards/rts-14-responsible-product-design)) | De 10 a 60 según la cuota acertada y 2 por participar, solo en las cinco primeras jugadas del día. Tope diario; el monto no cuenta |
| Calificación por percentil | Compara con el resto y no con el saldo ([Yahoo](https://help.yahoo.com/kb/sln28432.html), sin segunda verificación) | Con mínimo de jugadas; nunca se ordena por saldo |
| Resumen mensual | España obliga a ofrecerlo ([RD 176/2023, art. 18](https://www.boe.es/buscar/pdf/2023/BOE-A-2023-6735-consolidado.pdf)). En un ensayo simulado con más de 5,400 personas redujo lo apostado ([BIT](https://www.bi.team/wp-content/uploads/2026/05/Gambling-Policy-and-Research-Unit-Synthesis-Report-compressed.pdf), sin segunda verificación) | Estado de cuenta con el mismo tono al ganar y al perder |
| Límites a un toque | En 10 operadores británicos, apostar pedía 4.5 pasos y poner un límite 7.5 ([BIT 2022](https://www.bi.team/wp-content/uploads/2022/07/Behavioural-Risk-Audit-of-Gambling-Operator-Platforms-findings-report-July-2022.pdf), sin segunda verificación) | Una sola pantalla: «Mi control» |

Qué no se usa:

- Ruletas, cofres y sorteos. En la ley dominicana la rifa existe aunque el número sea gratis ([Ley 86-26, art. 4.51](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf)).
- Textos de presión. El Reino Unido prohíbe incitar a recuperar pérdidas o a subir la apuesta ([RTS 14A](https://www.gamblingcommission.gov.uk/standards/remote-gambling-and-software-technical-standards/rts-14-responsible-product-design)) y España prohíbe mensajes como «Casi acertaste» ([RD 176/2023, art. 17](https://www.boe.es/buscar/pdf/2023/BOE-A-2023-6735-consolidado.pdf)). La app veta «casi», «recupera» y «última oportunidad».
- Celebrar una pérdida. En casino británico no se puede festejar un retorno igual o menor que lo apostado ([RTS 14F](https://www.gamblingcommission.gov.uk/standards/remote-gambling-and-software-technical-standards/rts-14-responsible-product-design)).
- Bonos con apuesta exigida. El Reino Unido los limita a 10 veces el bono ([LCCP 5.1.1](https://www.gamblingcommission.gov.uk/licensees-and-businesses/lccp/condition/5-1-1-sr-code/)); RD topa el gratuito en 25 dólares y el de depósito en 25 %, hasta 250 dólares ([Res. 184-2026, art. 4](https://www.casinos.gob.do/wp-content/uploads/2026/05/Resolucion-Num.-184-2026.pdf)).
- Misiones de «apuesta tantas fichas», puntos por monto jugado y jugadas gratis compradas con puntos. Los puntos nunca se convierten en fichas.

## 6. Juego responsable

La app no tiene licencia y, sin dinero, no parece necesitarla (lectura propia, sección 7). Aun así toma como vara lo que se exige a una casa regulada.

| Tema | Qué piden | En Copa Amistosa |
|---|---|---|
| Límites | RD: tiempo, gasto y depósito, con aviso al acercarse ([Res. 184-2026, art. 5](https://www.casinos.gob.do/wp-content/uploads/2026/05/Resolucion-Num.-184-2026.pdf)). Reino Unido: bajar vale al momento; subir, a petición, tras 24 horas y con confirmación ([RTS 12](https://www.gamblingcommission.gov.uk/consultation-response/definition-of-deposit-limits-in-the-remote-gambling-and-software-technical/annex-2-rts-12-wording-in-full-from-30-september-2026)) | Fichas jugadas, pérdida neta y minutos, por día, semana y mes. Aviso al 80 % y bloqueo al 100 % |
| Pausa | RD: «tiempo fuera» y salida rápida, por ejemplo de doce horas ([Res. 184-2026, art. 5](https://www.casinos.gob.do/wp-content/uploads/2026/05/Resolucion-Num.-184-2026.pdf)). Reino Unido: de 24 horas a 6 semanas ([LCCP 3.3.4](https://www.gamblingcommission.gov.uk/licensees-and-businesses/lccp/condition/3-3-4-remote-time-out-facility)) | De 12 horas a 6 semanas; no se puede acortar |
| Autoexclusión | RD: registro nacional de 6 meses como mínimo, hasta que la persona firme el levantamiento ([Ley 86-26, art. 38](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf); [Res. 184-2026, art. 6](https://www.casinos.gob.do/wp-content/uploads/2026/05/Resolucion-Num.-184-2026.pdf)). En la cuenta de un operador, de 2 años a indefinida ([Res. 136-2024, art. 21](https://www.casinos.gob.do/wp-content/uploads/2024/03/Resolucion-num.-136-2024-2.pdf)) | De 6 meses a indefinida. No se levanta sola: hay que pedirlo y esperar 24 horas |
| Jugadas de un excluido | RD: no cobra premio y recupera lo apostado en 5 días hábiles ([Res. 184-2026, art. 7](https://www.casinos.gob.do/wp-content/uploads/2026/05/Resolucion-Num.-184-2026.pdf)) | Se devuelve lo que está en juego y se cierran las sesiones |
| Reloj y aviso | RD: tiempo de sesión siempre visible ([Res. 136-2024, art. 27](https://www.casinos.gob.do/wp-content/uploads/2024/03/Resolucion-num.-136-2024-2.pdf)) y aviso de tiempo y monto cada 60 minutos o menos ([Res. 184-2026, art. 5](https://www.casinos.gob.do/wp-content/uploads/2026/05/Resolucion-Num.-184-2026.pdf)) | Recordatorio cada 30, 60 o 120 minutos; 60 de fábrica |
| Autoevaluación | PGSI: 9 preguntas, de 0 a 27 puntos; 8 o más es juego problemático ([regulador británico](https://www.gamblingcommission.gov.uk/statistics-and-research/publication/problem-gambling-screens)) | El mismo test; la respuesta no se guarda |
| Historial | RD: consulta y descarga de 30 días hábiles o más ([Res. 136-2024, art. 20](https://www.casinos.gob.do/wp-content/uploads/2024/03/Resolucion-num.-136-2024-2.pdf)). Reino Unido: 3 meses a mano ([RTS 1](https://www.gamblingcommission.gov.uk/standards/remote-gambling-and-software-technical-standards/rts-1-customer-account-information)) | Estado de cuenta y descarga en JSON y CSV |
| Edad | 18 años ([Ley 86-26, art. 27.1](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf)). El [NCPG](https://www.ncpgambling.org/wp-content/uploads/2024/01/Internet-Responsible-Gambling-Standards-Rev.-12-2023-FINAL.pdf) recomienda 21, también en juegos gratis | 18 años, con fecha de nacimiento |
| Quién no puede jugar | Deportistas, entrenadores, directivos y árbitros en su evento ([Ley 86-26, art. 27](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf)) | En torneos propios, quien compite solo juega a su favor. Si quien carga un resultado jugó en ese evento, lo revisa otra persona; sin objeción en 12 horas, se aplica |
| Mensajes comerciales | Solo con consentimiento expreso ([Res. 184-2026, art. 9](https://www.casinos.gob.do/wp-content/uploads/2026/05/Resolucion-Num.-184-2026.pdf)) | Nada promocional a quien está en pausa o excluido |
| Registro | RD: dato, valor anterior, valor nuevo, fecha, hora y usuario ([Res. 136-2024, art. 6.7](https://www.casinos.gob.do/wp-content/uploads/2024/03/Resolucion-num.-136-2024-2.pdf)). [GLI-33 v2.0](https://gaminglabs.com/wp-content/uploads/2026/11/GLI-33-v2.0-Standards-for-Event-Wagering-Systems.pdf): saldo antes y después, y ninguna apuesta se modifica, solo se anula con motivo | Libro contable sin borrados y bitácora que delata cambios |
| Señales de daño | La norma europea EN 18144 fija nueve marcadores, sin umbrales ([EGBA](https://www.egba.eu/news-post/european-standard-on-markers-of-harm-now-published-egba-members-commit-to-alignment/)). [Nueva Jersey](https://www.nj.gov/oag/ge/docs/ProposedRules/oct2026/OnlineResponsibleGamingAdoption10192026.pdf) sí los fija y actúa en tres fases | Las ve la administración; no bloquean a nadie |

- Ayuda: Línea de Salud Mental 809-200-1400, gratuita ([regulador](https://www.casinos.gob.do/nav-juego/preguntas-frecuentes/)), de 8:00 a. m. a medianoche ([directorio de ayuda](https://www.therapyroute.com/article/suicide-hotlines-and-crisis-lines-in-dominican-republic-by-therapyroute)). El 811 se anunció como reemplazo ([Presidencia](https://presidencia.gob.do/noticias/presidente-abinader-encabeza-presentacion-de-avances-en-salud-mental-nivel-nacional-y-se)); no se pudo confirmar desde cuándo funciona.
- Qué faltaría para operar con licencia: verificar identidad y edad con la Junta Central Electoral (art. 82), consultar el registro nacional (art. 38) y mostrar la leyenda oficial (arts. 35 y 37) ([Ley 86-26](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf)).
- También: cierre a los 15 minutos sin uso (art. 21), acceso de inspección (art. 23), informe semestral (art. 24) e informe de eventos significativos al mes siguiente (art. 25) ([Res. 136-2024](https://www.casinos.gob.do/wp-content/uploads/2024/03/Resolucion-num.-136-2024-2.pdf)).

## 7. Regulación dominicana para una app sin dinero

Esto es lectura propia, no asesoría legal. Antes de publicar la app conviene que la revise un abogado dominicano.

- La [Ley 86-26](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf) se promulgó el 22 de septiembre de 2026 y salió en la Gaceta Oficial 11263 del 2 de octubre. Crea la Dirección General de Juegos de Azar (DGJA) y da 90 días para dictar el reglamento (art. 193). A la fecha de consulta no apareció publicado.
- Apuesta es arriesgar «una cantidad de dinero o su equivalente económico» por «un premio en dinero, bienes o servicios» (art. 4.5). En internet cuenta como juego aunque pese más la destreza, pero también exige arriesgar dinero (art. 4.32) ([Ley 86-26](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf)).
- Quedan fuera los juegos de puro ocio que sean usos sociales, no produzcan transferencias económicamente evaluables y no den beneficio económico directo o indirecto al promotor, o no busquen lucro (art. 3, párrafo) ([Ley 86-26](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf)).

| Punto | Qué la mantiene fuera | Qué la acercaría al juego de azar | Norma |
|---|---|---|---|
| Ficha | Se entrega gratis; no se compra, vende, regala ni canjea | Venderla o darle cualquier equivalente en dinero | [Ley 86-26, arts. 3 y 4](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf) |
| Premio | Puntos, medallas y adornos de perfil; en los grupos, premios simbólicos que se piden con puntos | Un premio con valor: dinero, bienes o servicios | [Ley 86-26, art. 4.5](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf) |
| Promotor | Sin cuota, sin comisión y sin publicidad de casas | Cobrar por participar, o un ingreso indirecto como anuncios o suscripciones. España admite cobrar los medios si no deja beneficio ([Ley 13/2011, art. 2.2.a](https://www.boe.es/buscar/act.php?id=BOE-A-2011-9280)); el texto dominicano no lo dice | [Ley 86-26, art. 3](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf) |
| Sorteos | Ninguno reparte fichas ni premios; solo puede ordenar una llave o deshacer un empate de tabla, con semilla visible | Cualquier rifa, aunque el número sea gratis (arts. 4.51 y 112) | [Ley 86-26](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf), [Res. DGJA 01-2026, art. 9](https://dgja.gob.do/wp-content/uploads/2026/10/RESOLUCION-DGJA-NO.-01-1.pdf) |
| Eventos simulados | Rotulados «Simulado», con equipos inventados y fuera de los rankings | Ofrecerlos con dinero: el juego virtual pide licencia propia (arts. 4.6, 95 y 96) | [Ley 86-26](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf) |
| Nombres | «Combinada», «quiniela hípica» | «Quiniela», «Palé», «Tripleta» y «Súper Palé» son nombres genéricos de juegos de azar | [Res. DGJA 05-2026, art. 3](https://dgja.gob.do/wp-content/uploads/2026/12/RESOLUCION-05-DGJA-SCAN-1.pdf) |
| Enlaces | Ninguno a casas de apuestas | Usar medios o redes para promover la venta de juego no autorizado: muy grave, de 200 a 400 salarios mínimos (art. 148.17) | [Ley 86-26](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf) |

- El punto más delicado es el canje de premios del grupo. Se piden con puntos, nunca con fichas. Los puntos se ganan acertando, pero quien organiza también puede darlos a mano, con registro en la bitácora. Además, un grupo puede cobrar fichas por predecir o por entrar a un torneo, así que la ficha queda cerca del premio. La app pide que los premios sean simbólicos y no puede comprobarlo. Uno con valor económico podría sacarla de la exclusión ([Ley 86-26, art. 3](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf)), y uno físico choca con la norma de Google que se cita abajo.
- Zona gris: la ley llama apuesta deportiva al «concurso de pronósticos» sobre eventos deportivos sin mencionar dinero (art. 4.7) ([Ley 86-26](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf)), y la Comisión Hípica defiende su competencia sobre las jugadas hípicas virtuales ([prensa](https://focusgn.com/latinoamerica/comision-hipica-de-republica-dominicana-responde-a-bancas-deportivas-y-defiende-su-rol-en-la-regulacion-de-los-juegos-virtuales)). Lo prudente es pedir un criterio por escrito a la DGJA.
- Quien programa: de 2 a 5 años de prisión y multa por diseñar aplicaciones con las que se puedan comercializar juegos no autorizados o por no pedir la licencia a quien contrata ([Ley 86-26, art. 163](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf)). El gremio ASOPOS pidió precisar esa responsabilidad ([prensa](https://focusgn.com/latinoamerica/asopos-ley-juegos-azar-proveedores-tecnologicos)).
- Los operadores tuvieron 30 días para entregar los datos de sus programadores y proveedores ([Res. DGJA 01-2026, art. 11](https://dgja.gob.do/wp-content/uploads/2026/10/RESOLUCION-DGJA-NO.-01-1.pdf)). El proveedor debe exigir la licencia de su cliente, impedir cambios en el plan de premios y guardar registros ([Res. DGJA 05-2026, arts. 6 y 9](https://dgja.gob.do/wp-content/uploads/2026/12/RESOLUCION-05-DGJA-SCAN-1.pdf)).
- Tiendas: Google señala como violación usar monedas de la app para obtener un premio físico o en dinero ([política](https://support.google.com/googleplay/android-developer/answer/9877032?hl=en)). Apple pide que las apps de sectores muy regulados las envíe una entidad legal, norma 5.1.1(ix) ([guías](https://developer.apple.com/app-store/review/guidelines/)), y da 18+ al juego simulado frecuente ([edades](https://developer.apple.com/help/app-store-connect/reference/age-ratings)).
- Con dinero sería otro proyecto: persona jurídica con licencia de 10 años (arts. 75 y 77), 10 % mensual sobre las operaciones (art. 78) o, de forma provisional, 5,000,000 de pesos al mes (art. 186), y dominio .do (art. 147.2) ([Ley 86-26](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf)).

## 8. La matemática de una casa

Los ejemplos son cálculo propio, comprobados con Python. La fórmula lleva su fuente.

### Margen

- Se suma 1 ÷ cuota de cada opción. Margen = 1 - 1 ÷ suma ([matemática de las cuotas](https://en.wikipedia.org/wiki/Mathematics_of_bookmaking)).
- -110 por los dos lados es 1.9091. La suma da 1.0476: sobrecuota de 4.76 % y margen de 4.55 %. Para no perder hay que acertar el 52.38 %.
- En combinadas se acumula: 8.88 % con 2 patas, 13.03 % con 3 y 16.98 % con 4. A -130 y con 2 patas de 50 % sube a 21.75 %.
- Error común: llamar margen a la sobrecuota.

### Conversión de cuotas

| Americana | Decimal | Fraccionaria | Probabilidad implícita |
|---|---|---|---|
| -250 | 1.4000 | 2/5 | 71.43 % |
| -130 | 1.7692 | 10/13 | 56.52 % |
| -110 | 1.9091 | 10/11 | 52.38 % |
| +130 | 2.3000 | 13/10 | 43.48 % |
| +150 | 2.5000 | 3/2 | 40.00 % |

- Con signo más: 1 + A ÷ 100. Con signo menos: 1 + 100 ÷ A sin signo. De decimal a americana: (D - 1) × 100 desde 2.00 y -100 ÷ (D - 1) por debajo ([formatos](https://the-odds-api.com/sports-odds-data/odds-format.html)).
- Error común: guardar la cuota ya redondeada. -148 es 1.6757; si se guarda 1.68, cada boleto paga de más.

### Hándicap con media devolución

- Una línea de cuarto son dos medias jugadas: -1.75 es la mitad a -1.5 y la mitad a -2 ([hándicap asiático](https://en.wikipedia.org/wiki/Asian_handicap), [Bally](https://massgaming.com/wp-content/uploads/Bally-Bet-House-Rules-9.24.26.pdf)).
- 100 fichas a -1.75 con cuota 2.29 y el equipo gana por 2: una mitad cobra 50 × 2.29 = 114.50 y la otra devuelve 50. Total, 164.50.
- Más de 2.25 con 2 goles devuelve 50. Más de 1.75 con 2 goles, a 1.90, paga 145.
- Error común: olvidar que media pérdida todavía devuelve la mitad.

### Combinada del mismo partido

- Si las jugadas se relacionan, su probabilidad conjunta no es el producto de las dos ([Sportradar](https://docs.sportradar.com/resources/unified-odds-feed/docs/bet-builder/intro)).
- Modelo de Poisson con 1.6368 y 1.1109 goles esperados: gana el local, 49.61 % (cuota justa 2.02); más de 2.5 goles, 51.80 % (1.93). Multiplicar da 3.89. La probabilidad conjunta es 30.54 %, cuota justa 3.27. Pagar 3.89 regala 18.8 % de lo jugado.
- También falla al revés: gana la visita y menos de 2.5 goles vale 9.03; multiplicando saldría 8.03.
- En la app el precio sale de la tabla de marcadores posibles, más un margen que crece con cada parte.

### Cash out

- Valor justo = fichas × cuota del boleto × probabilidad actual de lo que falta ([Sportradar](https://docs.sportradar.com/resources/unified-odds-feed/static/assets/Cashout_Function_201119%20.pdf)).
- 100 fichas a 1.90 que ahora tienen 80 % valen 152. La app retiene 4 % y ofrece 145.
- 100 fichas a 2.00 × 1.80 × 1.50 = 5.40. Ganó la primera y las otras dos tienen 60 % y 70 %: 540 × 0.60 × 0.70 = 226.80.
- Error común: multiplicar por el cociente entre la probabilidad de ahora y la inicial. Una ficha a 100 que pasa de 0.5 % a 80 % daría 160, más que el premio máximo. Lo correcto es 80.

### Fondo hípico

- Ganador en RD: el descuento solo toca lo que perdió ([Reglamento 352-99, art. XXVI-35](https://hvc.com.do/wp-content/uploads/2023/09/Reglamento-Hipico-No.-352-99.pdf)). Fondo de 1,000, 200 al ganador y descuento de 24.25 %: 1 + 800 × 0.7575 ÷ 200 = 4.03. Baja a 4.00 y paga 80 pesos por cada 20.
- Con la regla internacional se descuenta del total: 1,000 × 0.7575 ÷ 200 = 3.79. Con el mismo redondeo baja a 3.75 y paga 75 pesos ([ARCI](https://racingcommission.nd.gov/sites/www/files/documents/horsemen/ARCI%20104-105%202023.pdf)).
- Dupleta sin aciertos: 1,000 × 49.60 % = 496, en dos mitades de 248. Con 100 jugados al ganador de la primera, 2.48 baja a 2.25 y paga 45 pesos. Con 40 al de la segunda, 6.20 baja a 6.00 y paga 120 pesos. Así paga el totalizador ([27-dic-2025](https://hvc.com.do/wp-content/uploads/2025/12/DIVIDENDOS-V-CENTENARIO-SABADO-27-DE-DICIEMBRE-2025.pdf)), aunque el reglamento describe un reparto único.
- Si tampoco hay nadie en el consuelo, se baja otro nivel; al final se devuelve o se acumula, según la jugada ([Reglamento 352-99](https://hvc.com.do/wp-content/uploads/2023/09/Reglamento-Hipico-No.-352-99.pdf), [Res. 03-2018](https://chn.gob.do/index.php/marco-legal/category/19-resoluciones-2018?download=33:resolucion-03-2018-dispone-la-creacion-de-la-jugada-pentafecta)).
- Pool de 6 con 1, 2, 1, 3, 2 y 1 ejemplares: 12 combinaciones × 16 + 20 = 212 pesos ([cómo jugar](https://hvc.com.do/como-jugar/), [Res. 01-2021](https://chn.gob.do/index.php/marco-legal/category/29-resoluciones-2021?download=207:resolucion-no-01-2021-establece-que-el-cobro-de-veinte-pesos-sea-aplicado-al-cien-por-ciento-al-poolpote-dominicano)).
- En la app, el juego Amistosa no descuenta: el primer ejemplo pagaría 1,000 ÷ 200 = 5.00. Lo que sobra del redondeo queda anotado en el fondo.

### Exposición

- Resultado de cada desenlace = todo lo recibido menos lo que habría que pagar ([Genius Sports](https://geniussports.atlassian.net/wiki/spaces/BID/pages/4396679349/GTS+Liability+Calculations+Explanations)). Ejemplo con 185 recibidos:

| Desenlace | Jugado | Habría que pagar | Resultado |
|---|---|---|---|
| Local | 100 a 1.50 | 150 | +35 |
| Empate | 10 a 6.50 | 65 | +120 |
| Visitante | 50 a 3.00 y 25 a 4.00 | 250 | -65 |

- Tope de la próxima jugada = disponible ÷ (cuota - 1) ([Genius Sports](https://geniussports.atlassian.net/wiki/spaces/BID/pages/4396679325/GTS+Bet+Assessment+Calculations)). Con un límite de 200 y 65 ya en riesgo quedan 135: a 2.80 caben 75 fichas.
- Error común: mirar solo lo jugado por lado. Aquí el visitante tiene menos fichas que el local y es el único que hace perder.

### Otras cuentas rápidas

- Sistemas: con n selecciones salen 2^n - 1 - n combinadas. Un Yankee son 4 selecciones y 11 combinadas; un Goliath, 8 y 247 ([BetMGM](https://massgaming.com/wp-content/uploads/BetMGM-House-Rules-11.5.26.pdf)).
- Teaser de 2 equipos de la NFL con 6 puntos, a -135 ([DraftKings](https://massgaming.com/wp-content/uploads/DraftKings-House-Rules-10.7.26.pdf)): cada pata debe acertar el 75.8 % para no perder.
- Empate por un puesto: 100 a 3.00 con 5 empatados para 2 puestos paga 100 × 2 ÷ 5 × 3 = 120 ([BetMGM](https://massgaming.com/wp-content/uploads/BetMGM-House-Rules-11.5.26.pdf)).

## 9. Qué entra en Copa Amistosa y qué no

| Función | Dónde se vio | Decisión | Motivo |
|---|---|---|---|
| Simples, combinadas y sistemas | [BetMGM](https://massgaming.com/wp-content/uploads/BetMGM-House-Rules-11.5.26.pdf), [Bally](https://massgaming.com/wp-content/uploads/Bally-Bet-House-Rules-9.24.26.pdf) | Entra | Es el idioma común del sector |
| Teaser | [DraftKings](https://massgaming.com/wp-content/uploads/DraftKings-House-Rules-10.7.26.pdf), [Juancito](https://www.juancitosport.com.do/reglas/) | Entra | Tabla fija y publicada |
| Condicional y reverse | [boleto de Juancito](https://deportes.juancitosport.com.do/BOSSWagering/Sportsbook/InternetBetTaker/?siteid=jssport&lng=es-ES) | Entra | Se usan en la banca local |
| Jugada del mismo partido | [FanDuel](https://massgaming.com/wp-content/uploads/FanDuel-House-Rules-11.5.26.pdf), [Penn](https://massgaming.com/wp-content/uploads/Penn-Sports-Interactive-House-Rules-5.23.25.pdf) | Entra | Precio por probabilidad conjunta y una sola regla de anulación |
| Cash out total, parcial y automático | [FanDuel](https://massgaming.com/wp-content/uploads/FanDuel-House-Rules-11.5.26.pdf), [Gogo](https://gogobanca.com/cerrar_apuesta.html) | Entra | Fórmula publicada y retención fija de 4 % |
| Vales de mejora y de seguro | Cuotas mejoradas en [Caesars](https://massgaming.com/wp-content/uploads/Caesars-House-Rules-11.5.26.pdf) y [FanDuel](https://massgaming.com/wp-content/uploads/FanDuel-House-Rules-11.5.26.pdf) | Entra, con tope | Se consiguen con puntos a precio fijo. El de seguro devuelve como mucho lo jugado |
| Regla legal del parley | [Ley 86-26, art. 94](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf) | Entra como opción del grupo | Realismo local para quien lo quiera |
| Pago anticipado | [SuperBets](https://www.superbets.do/informacion/reglas-de-deportes) (sin segunda verificación) | Entra; en los grupos, como opción | Reparte más fichas: en un grupo lo decide quien organiza |
| Abridores anunciados | [SuperBets](https://www.superbets.do/informacion/reglas-de-deportes), [FanDuel](https://massgaming.com/wp-content/uploads/FanDuel-House-Rules-11.5.26.pdf) | Entra | En béisbol el abridor cambia el partido |
| En vivo con espera y suspensión | [Sportradar](https://docs.sportradar.com/resources/mts/docs/features/live-time-delay), [Caesars](https://massgaming.com/wp-content/uploads/Caesars-House-Rules-11.5.26.pdf) | Entra | Evita jugar con el resultado ya visto |
| Fondos hípicos y acumulados | [V Centenario](https://hvc.com.do/como-jugar/), [ARCI](https://racingcommission.nd.gov/sites/www/files/documents/horsemen/ARCI%20104-105%202023.pdf) | Entra | Es la forma local de jugar caballos; el acumulado lleva fecha de reparto |
| Boleto por partes, el «serrucho» | Parley compartido de [FanDuel](https://casinobeats.com/2025/11/26/thanksgiving-football-parlays-fanduel-holiday-group-betting/) | Entra | Cada quien pone lo suyo; nadie le pasa fichas a otro |
| Retos entre amigos | Apuestas cruzadas en la [Res. 136-2024, art. 3](https://www.casinos.gob.do/wp-content/uploads/2024/03/Resolucion-num.-136-2024-2.pdf) | Entra, sin comisión | Es el centro de la app |
| Pronósticos, survivor, confianza y llave | [ITV7](https://itv7.itv.com/terms), [Derby Wars](https://blog.derbywars.com/official-rules-1/), [Yahoo](https://help.yahoo.com/kb/SLN6654.html) (sin segunda verificación) | Entra | Diversión larga con pocas fichas |
| Preguntas del grupo | [Twitch](https://dev.twitch.tv/docs/api/predictions) (sin segunda verificación) | Entra | Con aviso de conflicto de interés y devolución si no se resuelven |
| Límites, pausas y autoexclusión | [RTS 12](https://www.gamblingcommission.gov.uk/consultation-response/definition-of-deposit-limits-in-the-remote-gambling-and-software-technical/annex-2-rts-12-wording-in-full-from-30-september-2026), [Res. 184-2026](https://www.casinos.gob.do/wp-content/uploads/2026/05/Resolucion-Num.-184-2026.pdf) | Entra | El hábito se cuida aunque no haya dinero |
| Libro contable y auditoría | [GLI-33 v2.0](https://gaminglabs.com/wp-content/uploads/2026/11/GLI-33-v2.0-Standards-for-Event-Wagering-Systems.pdf) | Entra | Cada ficha se puede rastrear |
| Premios del grupo a cambio de puntos | Aviso de [Pigskin](https://pigskinpickem.com/home/tos) sobre ligas con premios | Entra con reparos | Solo simbólicos; es el punto legal más delicado (sección 7) |
| Compra, venta, regalo o canje de fichas | [Ley 86-26, art. 3](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf) | No entra | Le daría valor económico a la ficha |
| Premio con valor, cuota en dinero o comisión | [Google Play](https://support.google.com/googleplay/android-developer/answer/9877032?hl=en), [Pigskin](https://pigskinpickem.com/home/tos) | No entra | Cambia la naturaleza legal de la app |
| Ruletas, cofres y sorteos con premio | [Ley 86-26, arts. 4.51 y 112](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf) | No entra | Azar puro y trámite de rifa |
| Bono con apuesta exigida | [LCCP 5.1.1](https://www.gamblingcommission.gov.uk/licensees-and-businesses/lccp/condition/5-1-1-sr-code/) | No entra | Empuja a jugar de más |
| Jugada gratis comprada con puntos | Apuestas de bono en [Caesars](https://massgaming.com/wp-content/uploads/Caesars-House-Rules-11.5.26.pdf) | No entra | Convertiría puntos en fichas |
| Combinada con margen de fallo | [DraftKings](https://massgaming.com/wp-content/uploads/DraftKings-House-Rules-10.7.26.pdf), [Caesars](https://massgaming.com/wp-content/uploads/Caesars-House-Rules-11.5.26.pdf) | No entra | Un sistema hace lo mismo a la vista |
| Protección por lesión de pago | [FanDuel](https://massgaming.com/wp-content/uploads/FanDuel-House-Rules-11.5.26.pdf) | No entra | Añade costo y no hay jugadas de jugador |
| Espacios abiertos | [Gogo](https://gogobanca.com/reglamento.html) | No entra | Dejan fichas retenidas durante semanas |
| Jugadas de jugador, PA y HCE | [Juancito](https://www.juancitosport.com.do/reglas/) | No por ahora | Piden datos por jugador o por entrada que no toda fuente entrega; el grupo puede crear la pregunta |
| Apuestas a cada lanzamiento | [MLB](https://www.mlb.com/press-release/press-release-mlb-in-collaboration-with-major-sportsbook-partners-announce-new-limits-on-pitch-level-markets) | No entra | Ritmo compulsivo y riesgo de amaño |
| Transmisión de partidos | [Orobet](https://orobet.do/es/sportsbook/sports) | No entra | Los derechos son de otros |
| Casino, lotería y juegos de números | [Ley 86-26](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf) | No entra | No son pronóstico deportivo |
| Mercados de predicción con dinero | [Aviso del regulador](https://www.casinos.gob.do/wp-content/uploads/2026/04/MHE-2026-013889-Aviso-de-advertencia-Plataforma-de-prediccion.pdf) | No entra | Ninguna plataforma tiene autorización en RD |
| Enlaces o anuncios de casas | [Ley 86-26, art. 148.17](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf) | No entra | Riesgo legal y conflicto con el objetivo de la app |
| Clasificación por saldo | [Yahoo](https://help.yahoo.com/kb/sln28432.html) califica por percentil (sin segunda verificación) | No entra | Premia apostar más; se mide acierto con mínimo de jugadas |
| Datos cuyos términos lo impiden | [ESPN](https://disneytermsofuse.com/english/), [NHL](https://www.nhl.com/info/terms-of-service) (sin segunda verificación) | No entra | Se usan [OpenLigaDB](https://www.openligadb.de/lizenz), de licencia abierta; [Jolpica F1](https://raw.githubusercontent.com/jolpica/jolpica-f1/main/TERMS.md), para uso no comercial, y [MLB](http://gdx.mlb.com/components/copyright.txt), para uso individual, no comercial y no masivo (sin segunda verificación). Si no, el simulador rotulado |

## 10. Glosario dominicano

| Voz | Qué quiere decir | Fuente |
|---|---|---|
| Macho y hembra | El favorito, con signo menos, y el no favorito, con signo más | [Listín Diario](https://listindiario.com/el-deporte/2022/10/17/743823/cuando-las-hembras-son-las-ganadoras.html), [labanca.do](https://labanca.do/cuotas/lidom/) |
| Cuota, línea, logro o momio | El precio de la jugada | [labanca.do](https://labanca.do/cuotas/lidom/) |
| A juego | Jugada a ganador, sin ventaja para nadie | [Reglamento 530-99](https://fc-abogados.com/reglamento-no-530-99-para-la-administracion-y-cobro-de-las-licencias-a-las-bancas-deportivas/) |
| Gabela | Ventaja que se concede. El diccionario la recoge como ventaja o privilegio en general | [ASALE](https://www.asale.org/damer/gabela) |
| Run line o RL | Hándicap de 1.5 carreras | [labanca.do](https://labanca.do/cuotas/lidom/) |
| Da o coge | Dar o recibir ventaja en el hándicap | [Juancito](https://www.juancitosport.com.do/reglas/) |
| Carreraje | El total de carreras | [Juancito](https://www.juancitosport.com.do/reglas/) |
| Al solo | El total de un equipo | [Juancito](https://www.juancitosport.com.do/reglas/) |
| Medio tiempo y primer tercio | En béisbol, las primeras 5 y las primeras 3 entradas | [Juancito](https://www.juancitosport.com.do/reglas/) |
| PA y HCE | Primero en anotar; suma de hits, carreras y errores | [Juancito](https://www.juancitosport.com.do/reglas/) |
| Directo | Jugada a un solo equipo | [Listín Diario](https://listindiario.com/la-republica/2017/05/25/467419/el-pais-esta-inundado-de-bancas-para-las-apuestas.html) |
| Palé, tripleta y setexta | Combinadas de 2, 3 y 6. Los dos primeros son también nombres de juegos de azar y la app no los usa | [Listín Diario](https://listindiario.com/la-republica/2017/05/25/467419/el-pais-esta-inundado-de-bancas-para-las-apuestas.html), [Res. DGJA 05-2026](https://dgja.gob.do/wp-content/uploads/2026/12/RESOLUCION-05-DGJA-SCAN-1.pdf) |
| Parley | Un boleto con varias jugadas que cobra solo si todas se dan | [labanca.do](https://labanca.do/cuotas/calculadora-parley/) |
| Tisa o tiza | Teaser | [Juancito](https://www.juancitosport.com.do/reglas/) |
| Acción y (PL) | Vale con cualquier lanzador; vale solo con el abridor listado | [SuperBets](https://www.superbets.do/informacion/reglas-de-deportes) |
| Banca | Local que vende jugadas deportivas | [Reglamento 530-99](https://fc-abogados.com/reglamento-no-530-99-para-la-administracion-y-cobro-de-las-licencias-a-las-bancas-deportivas/) |
| Cartel | El programa de carreras del día | [programa](https://hvc.com.do/wp-content/uploads/2026/12/Prog.-HVC.-Sabado-26-Diciembre-2026-1.pdf) |
| Mandil | Paño con el número del ejemplar: 1 rojo, 2 blanco, 3 azul oscuro, 4 amarillo, 5 verde, 6 negro, 7 mamey, 8 rosado, 9 azul claro, 10 morado, 11 gris | [programa del 25-abr-2026](https://hvc.com.do/wp-content/uploads/2026/04/Prog.-HVC-Sabado-25-Abril-2026.pdf) |
| Dupleta | Acertar el ganador de dos carreras seguidas | [cómo jugar](https://hvc.com.do/como-jugar/) |
| Quiniela | En hípica, los dos primeros sin orden. A secas es un juego de azar de números, por eso la app dice «quiniela hípica» | [cómo jugar](https://hvc.com.do/como-jugar/), [Res. DGJA 05-2026](https://dgja.gob.do/wp-content/uploads/2026/12/RESOLUCION-05-DGJA-SCAN-1.pdf) |
| Papeleta y cuadro | Boleto del Pool de 6 con una combinación; boleto con varios ejemplares por carrera | [cómo jugar](https://hvc.com.do/como-jugar/) |
| Poolpote | Acumulado del Pool de 6 para el boleto único con seis aciertos | [Decreto 480-19](https://chn.gob.do/index.php/marco-legal/category/15-decretos?download=188:decreto-480-19-que-modifica-el-reglamento-hipico) |
| Llave y field | Dos ejemplares que se juegan como uno; del 12 en adelante, como uno solo | [Reglamento 352-99](https://hvc.com.do/wp-content/uploads/2023/09/Reglamento-Hipico-No.-352-99.pdf) |
| Descartado | Corre por el premio y no cuenta para las jugadas | [informe del jurado](https://hvc.com.do/wp-content/uploads/2026/12/INFORME-DEL-JURADO-22-12-2026.pdf) |
| Distanciado | Queda colocado justo detrás del ejemplar que perjudicó | [Reglamento 352-99](https://hvc.com.do/wp-content/uploads/2023/09/Reglamento-Hipico-No.-352-99.pdf) |
| La línea | El favorito más firme de la jornada | [hipódromo](https://hvc.com.do/alil-nalot-es-la-linea-esta-tarde-en-el-quinto-centenario/) |
| Serrucho | Colecta entre varios. En la app, un boleto pagado por partes | [ASALE](https://www.asale.org/damer/serrucho) (sin segunda verificación) |

## 11. Lo que no se pudo comprobar

- Betcris: mínimos, topes y espacios abiertos en RD. Su web no dejó leerlos y los extractos se contradicen.
- VIP987: su producto. La web no abrió el día de la consulta.
- Cuántas bancas deportivas hay. Las cifras son de los gremios y la de la ley las suma con las de lotería.
- Cómo aplica cada casa la cuota de -13.00. La tabla de pagos que publica [Gogo](https://gogobanca.com/reglamento.html) está calculada a -110.
- El valor del «súper run line». Los 2.5 solo salieron en un blog de 2012; en la app es una línea alterna más.
- Qué pasa en la serie de MLB si solo se juegan dos partidos y quedan 1-1. El texto de [Juancito](https://www.juancitosport.com.do/reglas/) no lo dice.
- Por qué el Pool de 6 paga 47.616 % y no el 49.60 % de la norma. Es el 96 % de esa cifra y el resto parece alimentar el Poolpote. Es deducción propia con los [dividendos publicados](https://hvc.com.do/dividendos-hipodromo-v-centenario/); no se encontró una norma que lo diga.
- Si el Pool de 5 cobra 20 pesos fijos aparte. La [Res. 05-2021](https://chn.gob.do/index.php/marco-legal/category/29-resoluciones-2021?download=211:resolucion-no-05-crea-poolpote-del-pool-de-v) lo dispone y la página [cómo jugar](https://hvc.com.do/como-jugar/) no lo menciona.
- Los colores de mandil del 12 en adelante.
- Desde cuándo funciona el 811.
- El reglamento de la Ley 86-26 y un criterio de la DGJA sobre apps sociales sin dinero. No se encontraron.
- Las casillas «no comprobado» de la sección 3. El dato no salió en lo leído; la casa puede tenerlo.
- Los reglamentos son los de Massachusetts. En otros estados pueden cambiar.

## 12. Fuentes

Agrupadas y sin repetir. Consultadas el 26 de diciembre de 2026.

- **Leyes y regulador dominicano:** [Ley 86-26](https://abogadom.net/uploads/legislaciones/leyes/20261004142436-937654fb295c.pdf), [Ley 139-11](https://dgii.gov.do/legislacion/leyesTributarias/Documents/Codigo%20Tributario%20y%20leyes%20que%20lo%20modifican%20y%20complementan/139-11.pdf), [Reglamento 530-99](https://fc-abogados.com/reglamento-no-530-99-para-la-administracion-y-cobro-de-las-licencias-a-las-bancas-deportivas/), [Res. 136-2024](https://www.casinos.gob.do/wp-content/uploads/2024/03/Resolucion-num.-136-2024-2.pdf), [Res. 184-2026](https://www.casinos.gob.do/wp-content/uploads/2026/05/Resolucion-Num.-184-2026.pdf), [Res. DGJA 01-2026](https://dgja.gob.do/wp-content/uploads/2026/10/RESOLUCION-DGJA-NO.-01-1.pdf), [Res. DGJA 05-2026](https://dgja.gob.do/wp-content/uploads/2026/12/RESOLUCION-05-DGJA-SCAN-1.pdf), [operadores autorizados](https://www.casinos.gob.do/juegos-autorizados/juegos-de-azar-por-internet/), [operadores no autorizados](https://www.casinos.gob.do/juegos-autorizados/operadores-no-autorizados/), [preguntas del regulador](https://www.casinos.gob.do/nav-juego/preguntas-frecuentes/), [aviso sobre mercados de predicción](https://www.casinos.gob.do/wp-content/uploads/2026/04/MHE-2026-013889-Aviso-de-advertencia-Plataforma-de-prediccion.pdf).
- **Hipismo dominicano:** [Hipódromo V Centenario](https://hvc.com.do/), [cómo jugar](https://hvc.com.do/como-jugar/), [programa del 26-dic-2026](https://hvc.com.do/wp-content/uploads/2026/12/Prog.-HVC.-Sabado-26-Diciembre-2026-1.pdf), [programa del 25-abr-2026](https://hvc.com.do/wp-content/uploads/2026/04/Prog.-HVC-Sabado-25-Abril-2026.pdf), [dividendos](https://hvc.com.do/dividendos-hipodromo-v-centenario/), [27-dic-2025](https://hvc.com.do/wp-content/uploads/2025/12/DIVIDENDOS-V-CENTENARIO-SABADO-27-DE-DICIEMBRE-2025.pdf), [7-abr-2026](https://hvc.com.do/wp-content/uploads/2026/04/DIVIDENDOS-V-CENTENARIO-MARTES-07-ABRIL-2026.pdf), [17-oct-2026](https://hvc.com.do/wp-content/uploads/2026/10/DIVIDENDOS-V-CENTENARIO-SABADO-17-DE-OCTUBRE-2026.pdf), [22-dic-2026](https://hvc.com.do/wp-content/uploads/2026/12/DIVIDENDOS-V-CENTENARIO-MARTES-22-DE-DICIEMBRE-2026.pdf), [informe del jurado](https://hvc.com.do/wp-content/uploads/2026/12/INFORME-DEL-JURADO-22-12-2026.pdf), [nota sobre «la línea»](https://hvc.com.do/alil-nalot-es-la-linea-esta-tarde-en-el-quinto-centenario/), [Reglamento Hípico 352-99](https://hvc.com.do/wp-content/uploads/2023/09/Reglamento-Hipico-No.-352-99.pdf), [Decreto 480-19](https://chn.gob.do/index.php/marco-legal/category/15-decretos?download=188:decreto-480-19-que-modifica-el-reglamento-hipico), [Res. 11-2017](https://chn.gob.do/index.php/marco-legal/category/18-resoluciones-2017?download=29:resolucion-no-11-2017), [Res. 03-2018](https://chn.gob.do/index.php/marco-legal/category/19-resoluciones-2018?download=33:resolucion-03-2018-dispone-la-creacion-de-la-jugada-pentafecta), [Res. 01-2021](https://chn.gob.do/index.php/marco-legal/category/29-resoluciones-2021?download=207:resolucion-no-01-2021-establece-que-el-cobro-de-veinte-pesos-sea-aplicado-al-cien-por-ciento-al-poolpote-dominicano), [Res. 05-2021](https://chn.gob.do/index.php/marco-legal/category/29-resoluciones-2021?download=211:resolucion-no-05-crea-poolpote-del-pool-de-v), [Res. 01-2024](https://chn.gob.do/phocadownload/RESOLUCIONES/2024/RESOLUCION%2001-2024%20HIPODROMO%20CHARLES%20TOWN.pdf).
- **Operadores autorizados en RD:** [SuperBets](https://www.superbets.do/), [su app](https://www.superbets.do/app), [sus preguntas](https://www.superbets.do/informacion/preguntas-frecuentes), [sus reglas](https://www.superbets.do/informacion/reglas-de-deportes), [Juancito Sport, reglas](https://www.juancitosport.com.do/reglas/), [términos](https://www.juancitosport.com.do/banca/terminos/), [empresa](https://www.juancitosport.com.do/nosotros/), [boleto](https://deportes.juancitosport.com.do/BOSSWagering/Sportsbook/InternetBetTaker/?siteid=jssport&lng=es-ES), [Gogo Banca, reglamento](https://gogobanca.com/reglamento.html), [cierre](https://gogobanca.com/cerrar_apuesta.html), [locales](https://gogobanca.com/locaciones.html), [Orobet, deportes](https://orobet.do/es/sportsbook/sports), [reglas](https://orobet.do/es/sportsbook-rules), [Appuesta](https://www.appuesta.do/).
- **Prensa y lenguaje:** [Listín Diario 2017](https://listindiario.com/la-republica/2017/05/25/467419/el-pais-esta-inundado-de-bancas-para-las-apuestas.html), [Listín Diario 2022](https://listindiario.com/el-deporte/2022/10/17/743823/cuando-las-hembras-son-las-ganadoras.html), [El Nacional 2025](https://elnacional.com.do/deportes/industria-de-apuestas-en-republica-dominicana_540566.html), [Betcris en RD](https://focusgn.com/latinoamerica/la-casa-de-apuestas-deportivas-betcris-celebra-su-8-aniversario-en-republica-dominicana), [Appuesta en RD](https://focusgn.com/latinoamerica/la-plataforma-appuesta-inicia-operaciones-en-republica-dominicana), [Comisión Hípica y juegos virtuales](https://focusgn.com/latinoamerica/comision-hipica-de-republica-dominicana-responde-a-bancas-deportivas-y-defiende-su-rol-en-la-regulacion-de-los-juegos-virtuales), [ASOPOS](https://focusgn.com/latinoamerica/asopos-ley-juegos-azar-proveedores-tecnologicos), [parley compartido](https://casinobeats.com/2025/11/26/thanksgiving-football-parlays-fanduel-holiday-group-betting/), [labanca.do, cuotas](https://labanca.do/cuotas/lidom/), [labanca.do, parley](https://labanca.do/cuotas/calculadora-parley/), [ASALE, gabela](https://www.asale.org/damer/gabela), [ASALE, serrucho](https://www.asale.org/damer/serrucho).
- **Reglamentos de casas con licencia en Estados Unidos:** [DraftKings](https://massgaming.com/wp-content/uploads/DraftKings-House-Rules-10.7.26.pdf), [FanDuel](https://massgaming.com/wp-content/uploads/FanDuel-House-Rules-11.5.26.pdf), [Caesars](https://massgaming.com/wp-content/uploads/Caesars-House-Rules-11.5.26.pdf), [Caesars 2023](https://massgaming.com/wp-content/uploads/Caesars-House-Rules-3.8.23.pdf), [BetMGM](https://massgaming.com/wp-content/uploads/BetMGM-House-Rules-11.5.26.pdf), [Penn](https://massgaming.com/wp-content/uploads/Penn-Sports-Interactive-House-Rules-5.23.25.pdf), [Bally](https://massgaming.com/wp-content/uploads/Bally-Bet-House-Rules-9.24.26.pdf), [comunicado de MLB](https://www.mlb.com/press-release/press-release-mlb-in-collaboration-with-major-sportsbook-partners-announce-new-limits-on-pitch-level-markets).
- **Proveedores y matemática:** [Sportradar, reglas prepartido](https://docs.sportradar.com/resources/unified-odds-feed/static/assets/Pre-Match%20Betting%20Rules%20Document%20July%2026.pdf), [espera en vivo](https://docs.sportradar.com/resources/mts/docs/features/live-time-delay), [señal de vida](https://docs.sportradar.com/uof/data-and-features/messages/system/alive), [jugada del mismo partido](https://docs.sportradar.com/resources/unified-odds-feed/docs/bet-builder/intro), [cash out](https://docs.sportradar.com/resources/unified-odds-feed/static/assets/Cashout_Function_201119%20.pdf), [Genius Sports, exposición](https://geniussports.atlassian.net/wiki/spaces/BID/pages/4396679349/GTS+Liability+Calculations+Explanations), [Genius Sports, topes](https://geniussports.atlassian.net/wiki/spaces/BID/pages/4396679325/GTS+Bet+Assessment+Calculations), [ARCI, fondo común](https://racingcommission.nd.gov/sites/www/files/documents/horsemen/ARCI%20104-105%202023.pdf), [matemática de las cuotas](https://en.wikipedia.org/wiki/Mathematics_of_bookmaking), [hándicap asiático](https://en.wikipedia.org/wiki/Asian_handicap), [formatos de cuota](https://the-odds-api.com/sports-odds-data/odds-format.html).
- **Concursos y apps sociales:** [Derby Wars](https://blog.derbywars.com/official-rules-1/), [Santa Anita](https://www.santaanita.com/assets/rkhnw24d6im5/3GEC9hlxvFQiHXesK9bKwS/9f9fb4e33d459826aeb125262d14fbb9/2020_Handicapping_Contest_Rules-2025.pdf), [ITV7](https://itv7.itv.com/terms), [Yahoo, términos](https://legal.yahoo.com/us/en/yahoo/terms/product-atos/fantasy-football/pickem/), [Yahoo, llaves](https://help.yahoo.com/kb/SLN6654.html), [Pigskin Pick'em](https://pigskinpickem.com/home/tos), [concurso de fichas](https://intercom.help/entertainment-only-help-center/en/articles/16532219-what-is-a-shares-contest), [visibilidad de selecciones](https://intercom.help/entertainment-only-help-center/en/articles/16532158-nfl-shares-commissioner-picks-settings-visibility-manager-picks), [confianza](https://intercom.help/entertainment-only-help-center/en/articles/15925865-nfl-pick-em-private-contests-commissioner-setup-confidence-spreads-totals), [survivor](https://intercom.help/splashsports-helpcenter/en/articles/11585080-nfl-survivor-settings-for-commissioners), [ESPN](https://espnpressroom.com/press-release/espn-launches-new-streak-inside-espn-fantasy-app/), [UEFA](https://www.uefa.com/uefachampionsleague/news/0260-1012db888a31-81ce728f6ff6-1000--champions-league-predict-six-terms-and-conditions-202627/), [Twitch](https://dev.twitch.tv/docs/api/predictions), [FinalCall](https://apps.apple.com/us/app/id6761139857), [Sleeper](https://support.sleeper.com/en/articles/4251896-which-commish-actions-trigger-a-league-message), [WagerLab](https://apps.apple.com/us/app/wagerlab-place-track-bets/id1460332027), [doble moneda, California](https://www.dlapiper.com/insights/publications/intellectual-property-news/2026/states-prohibit-dual-currency-game-models-key-implications), [doble moneda, otros estados](https://www.infolawgroup.com/insights/2026/7/27/sweepstakes-casino-laws-in-2026-new-bans-proposed-legislation-and-regulatory-trends).
- **Diseño y comportamiento:** [Duolingo, racha](https://blog.duolingo.com/improving-the-streak), [Duolingo, ligas](https://blog.duolingo.com/duolingo-leagues-leaderboards/), [Yahoo, calificación](https://help.yahoo.com/kb/sln28432.html), [BIT 2022](https://www.bi.team/wp-content/uploads/2022/07/Behavioural-Risk-Audit-of-Gambling-Operator-Platforms-findings-report-July-2022.pdf), [BIT 2026](https://www.bi.team/wp-content/uploads/2026/05/Gambling-Policy-and-Research-Unit-Synthesis-Report-compressed.pdf).
- **Juego responsable y estándares:** [RTS 1](https://www.gamblingcommission.gov.uk/standards/remote-gambling-and-software-technical-standards/rts-1-customer-account-information), [RTS 2](https://www.gamblingcommission.gov.uk/standards/remote-gambling-and-software-technical-standards/rts-2-displaying-transactions), [RTS 12](https://www.gamblingcommission.gov.uk/consultation-response/definition-of-deposit-limits-in-the-remote-gambling-and-software-technical/annex-2-rts-12-wording-in-full-from-30-september-2026), [RTS 14](https://www.gamblingcommission.gov.uk/standards/remote-gambling-and-software-technical-standards/rts-14-responsible-product-design), [LCCP 3.3.4](https://www.gamblingcommission.gov.uk/licensees-and-businesses/lccp/condition/3-3-4-remote-time-out-facility), [LCCP 5.1.1](https://www.gamblingcommission.gov.uk/licensees-and-businesses/lccp/condition/5-1-1-sr-code/), [PGSI](https://www.gamblingcommission.gov.uk/statistics-and-research/publication/problem-gambling-screens), [GLI-33 v2.0](https://gaminglabs.com/wp-content/uploads/2026/11/GLI-33-v2.0-Standards-for-Event-Wagering-Systems.pdf), [NCPG](https://www.ncpgambling.org/wp-content/uploads/2024/01/Internet-Responsible-Gambling-Standards-Rev.-12-2023-FINAL.pdf), [Nueva Jersey](https://www.nj.gov/oag/ge/docs/ProposedRules/oct2026/OnlineResponsibleGamingAdoption10192026.pdf), [EN 18144](https://www.egba.eu/news-post/european-standard-on-markers-of-harm-now-published-egba-members-commit-to-alignment/), [España, RD 176/2023](https://www.boe.es/buscar/pdf/2023/BOE-A-2023-6735-consolidado.pdf), [España, Ley 13/2011](https://www.boe.es/buscar/act.php?id=BOE-A-2011-9280), [Presidencia, 811](https://presidencia.gob.do/noticias/presidente-abinader-encabeza-presentacion-de-avances-en-salud-mental-nivel-nacional-y-se), [directorio de líneas de ayuda](https://www.therapyroute.com/article/suicide-hotlines-and-crisis-lines-in-dominican-republic-by-therapyroute).
- **Tiendas y datos:** [Google Play](https://support.google.com/googleplay/android-developer/answer/9877032?hl=en), [Apple, guías](https://developer.apple.com/app-store/review/guidelines/), [Apple, edades](https://developer.apple.com/help/app-store-connect/reference/age-ratings), [MLB, términos](http://gdx.mlb.com/components/copyright.txt), [OpenLigaDB](https://www.openligadb.de/lizenz), [Jolpica F1](https://raw.githubusercontent.com/jolpica/jolpica-f1/main/TERMS.md), [ESPN, términos](https://disneytermsofuse.com/english/), [NHL, términos](https://www.nhl.com/info/terms-of-service).
