/// Le conseil des délégués (décisions de l'auteur, 28 novembre 2026) : la cellule débat en
/// assemblée et vote un mandat ; son délégué, tiré au sort (le joueur), le porte au conseil du
/// palier du dessus ; les mandats montent de palier en palier jusqu'à la décision. Les autres
/// cellules votent avec leurs propres habitants, comme la tienne.
///
/// Règles proposées par l'assistant, à contester :
/// - chacun vote pour l'option dont les effets lui conviennent le mieux, d'après le modèle : les
///   jauges que l'option fait bouger, pondérées par ce qui compte pour lui (data/jeu/attachements.csv) ;
///   s'il hésite entre deux options aussi bonnes, il s'abstient. Personne n'écrit son vote d'avance ;
/// - une autre cellule a six membres, tirés parmi les profils de data/jeu/profils.csv selon leur part
///   dans la population adulte (Insee) : retraités, jeunes, cadres, professions intermédiaires,
///   employés, ouvriers, artisans, agriculteurs (décision de l'auteur : ajouter les profils manquants) ;
/// - un conseil regroupe `del` unités (le curseur du modèle, 30 par défaut), jusqu'au sommet ;
/// - la majorité relative décide ; à égalité, ou si personne ne vote, un tirage au sort parmi les
///   options en tête (décision de l'auteur, 28 novembre 2026) ; qui n'est pas touché s'abstient
///   (décision de l'auteur).
///
/// Le militantisme (décisions de l'auteur, 28 novembre 2026 : mobiliser et convaincre, avant un vote
/// et en campagne longue ; il coûte du temps et de la confiance ; d'autres militent aussi) :
/// - avant un vote, le joueur visite quelques cellules voisines (`militantisme-cellules`) : ceux qui
///   s'abstiennent votent pour son option avec la probabilité d'un contact au porte-à-porte
///   (gerber-green2000), ceux qui votent autrement changent d'avis, rarement (kalla-broockman2018) ;
/// - une campagne, une révolution pour une cause (une jauge), convainc une part des voisins
///   rencontrés (broockman-kalla2016) : la cause compte désormais pour eux ;
/// - partout, des membres militent dans leur cellule pour ce qu'ils votent (`militantisme-engagement`),
///   et chaque campagne du joueur en appelle une autre, pour une cause tirée au sort ;
/// - chaque action militante prend le temps d'une révolution (`militantisme-par-revolution`) et
///   coûte de la confiance auprès de ceux de la cellule qui ne pensent pas comme lui.
///
/// Le levier dit jusqu'où monte la décision : `cellule` (l'assemblée seule), `entre-cellules` (le
/// premier conseil), `pays` (jusqu'au sommet). Tout dépend de la graine de la partie : une même
/// partie donne les mêmes votes.
module Labo.Jeu.Conseil

open Labo.Data
open Labo.Engine
open Labo.Jeu.Partie

module C = Labo.Data.Coefficients

/// Les effets à terme de chaque option d'un levier : la variation de chaque jauge.
let effetsDesOptions p (s: Situation) (levier: string) =
    Options.optionsDe[levier]
    |> List.choose (fun o ->
        match apercu p s.id [ { levier = levier; option = o.id } ] with
        | Ok a -> Some(o.id, a.jauges)
        | Error _ -> None)

/// Écart en dessous duquel deux options se valent pour quelqu'un : il hésite, et s'abstient.
let indifference = 1e-9

/// Le vote d'un profil (un habitant) : l'option au meilleur ressenti, ou rien s'il hésite.
let voteDe (effets: (string * (string * float) list) list) (habitant: string) =
    let scores = effets |> List.map (fun (o, d) -> o, ressenti d habitant)

    match scores |> List.sortByDescending snd with
    | (o, a) :: (_, b) :: _ when a - b > indifference -> Some o
    | [ (o, _) ] -> Some o
    | _ -> None

/// La majorité relative ; rien en cas d'égalité ou sans aucun vote.
let majorite (votes: string option list) =
    match votes |> List.choose id |> List.countBy id |> List.sortByDescending snd with
    | (o, a) :: (_, b) :: _ when a > b -> Some o
    | [ (o, _) ] -> Some o
    | _ -> None

/// Les options en tête : une seule si elle a la majorité ; plusieurs à égalité ; toutes les options
/// ouvertes si personne ne vote.
let enTete (options: string list) (votes: string option list) =
    match votes |> List.choose id |> List.countBy id with
    | [] -> options
    | compte ->
        let haut = compte |> List.map snd |> List.max
        compte |> List.filter (fun (_, n) -> n = haut) |> List.map fst |> List.sort

/// Ce que vote une assemblée, ou un conseil : la majorité relative ; à égalité, un tirage au sort
/// parmi les options en tête (décision de l'auteur, 28 novembre 2026 : comme le tirage des délégués).
let trancher options votes graine =
    match enTete options votes with
    | [ o ] -> o, graine
    | ex ->
        let x, g = tirer graine
        ex[min (ex.Length - 1) (int (x * float ex.Length))], g

// ---------- Le militantisme ----------

/// Les actions militantes du joueur pendant la révolution en cours.
let actionsMilitantes p =
    p.journal |> List.sumBy (function Milite(r, _, _, _) | Campagne(r, _, _) when r = p.revolution -> 1 | _ -> 0)

/// Le temps qui reste pour militer pendant cette révolution.
let tempsDeMilitantisme p = int C.militantismeParRevolution - actionsMilitantes p

/// L'option pour laquelle le joueur a milité avant le vote de cette situation.
let militePour p situation =
    p.journal |> List.tryPick (function Milite(_, s, o, _) when s = situation -> Some o | _ -> None)

/// Les habitants qui ont milité avec le joueur avant le vote de cette situation.
let militeAvec p situation =
    p.journal |> List.tryPick (function Milite(_, s, _, avec) when s = situation -> Some avec | _ -> None) |> Option.defaultValue []

/// La cause d'une campagne des autres : une jauge tirée au sort, d'après la partie et la révolution.
let causeDesAutres p (revolution: int) =
    let js = Jauges.tous |> List.map _.id
    let x, _ = tirer ((((p.graineDepart * 7919L + int64 revolution * 104729L + 17L) % 2147483648L) + 2147483648L) % 2147483648L)
    js[min (js.Length - 1) (int (x * float js.Length))]

/// Les campagnes menées, une par révolution : la cause et le nombre de militants (le joueur et ceux
/// qui sont venus avec lui) ; chacune en appelle une autre, de même force, pour une cause tirée au sort.
let semisDeCampagne p : (int * string * int) list =
    let duJoueur = p.journal |> List.choose (function Campagne(r, j, avec) -> Some(r, j, 1 + avec.Length) | _ -> None)
    let desAutres = duJoueur |> List.map (fun (r, _, n) -> r, causeDesAutres p r, n)
    duJoueur @ desAutres

let campagnes p : (string * int) list =
    semisDeCampagne p |> List.map (fun (_, j, n) -> j, n)

/// Un mouvement pour une cause (décisions de l'auteur, 29 novembre 2026 : le militantisme se propage
/// en mouvement ; des gens arrêtent ; au moment des votes, il milite pour sa cause).
type Mouvement =
    { cause: string
      /// ses militants, partout dans le pays
      militants: float
      /// la part de la population que la cause a convaincue
      convaincus: float }

/// Les cellules du pays : la population divisée par la taille d'une cellule.
let cellulesDuPays p =
    max 1.0 (Moteur.population p.etat / Moteur.curseur "cell" p.etat)

/// Les mouvements nés des campagnes (règles proposées par l'assistant, à contester). À chaque
/// révolution, chaque militant (ceux du mouvement, plus ceux qui font campagne cette révolution-là)
/// rencontre les gens de `militantisme-cellules` cellules ; une part des rencontrés qui n'ont pas
/// encore la cause l'adoptent (`militantisme-persuasion-campagne`), et une part de ces nouveaux
/// convaincus militent à leur tour (`militantisme-engagement`) ; une part des militants arrête
/// (`militantisme-usure`). Les convaincus le restent (question ouverte).
let mouvements p : Mouvement list =
    let pop = Moteur.population p.etat
    let taille = Moteur.curseur "cell" p.etat
    let semis = semisDeCampagne p

    semis
    |> List.map (fun (_, j, _) -> j)
    |> List.distinct
    |> List.sort
    |> List.map (fun j ->
        let debut = semis |> List.filter (fun (_, x, _) -> x = j) |> List.map (fun (r, _, _) -> r) |> List.min

        let m, c =
            [ debut .. p.revolution ]
            |> List.fold
                (fun (m, c) r ->
                    let enCampagne = semis |> List.filter (fun (r2, x, _) -> r2 = r && x = j) |> List.sumBy (fun (_, _, n) -> float n)
                    let rencontres = min 1.0 ((m + enCampagne) * C.militantismeCellules * taille / pop)
                    let nouveaux = C.militantismePersuasionCampagne * rencontres * (1.0 - c)
                    m * (1.0 - C.militantismeUsure) + C.militantismeEngagement * nouveaux * pop, c + nouveaux)
                (0.0, 0.0)

        { cause = j; militants = m; convaincus = c })

/// La part des cellules du pays qu'un mouvement visite pendant une révolution.
let presenceDe p (mv: Mouvement) =
    min 1.0 (mv.militants * C.militantismeCellules / cellulesDuPays p)

/// La part des voisins convaincue par les campagnes pour chaque cause : à chaque campagne, chaque
/// militant visite `militantisme-cellules` cellules sur les `d - 1` voisines, et y convainc
/// `militantisme-persuasion-campagne` des gens.
let convaincus p (d: int) =
    campagnes p
    |> List.groupBy fst
    |> List.map (fun (j, cs) ->
        let resteNonConvaincu =
            cs
            |> List.fold
                (fun reste (_, n) ->
                    let visitees = min 1.0 (float n * C.militantismeCellules / float (max 1 (d - 1)))
                    reste * (1.0 - C.militantismePersuasionCampagne * visitees))
                1.0

        j, 1.0 - resteNonConvaincu)
    |> List.sortBy fst

/// Ce qui compte pour un habitant de la cellule : ses attachements.
let tientA (habitant: string) (jauge: string) =
    Jeu.attachements |> List.exists (fun a -> a.habitant = habitant && a.jauge = jauge)

/// Ceux de ta cellule qui militent avec toi pour une option : ceux qui votent pour elle et te font
/// confiance (proposition de l'assistant ; décision de l'auteur : on milite avec d'autres habitants).
let compagnons (p: Partie) (s: Situation) (option: string) =
    let effets = effetsDesOptions p s (List.head s.leviers)

    Jeu.habitants
    |> List.filter (fun h -> voteDe effets h.id = Some option && (p.reputation.TryFind h.id |> Option.defaultValue 0.0) >= 0.0)
    |> List.map _.id

/// Ceux de ta cellule qui mènent campagne avec toi : ceux qui tiennent à la cause et te font confiance.
let compagnonsDeCampagne (p: Partie) (jauge: string) =
    Jeu.habitants
    |> List.filter (fun h -> tientA h.id jauge && (p.reputation.TryFind h.id |> Option.defaultValue 0.0) >= 0.0)
    |> List.map _.id

/// Ce que coûte de militer pour une option, dans ta cellule : ceux qui votent autrement t'en veulent,
/// ceux qui s'abstiennent un peu (tu passes ton temps chez les autres).
let coutDuMilitantisme p (s: Situation) (option: string) =
    let effets = effetsDesOptions p s (List.head s.leviers)

    Jeu.habitants
    |> List.map (fun h ->
        h.id,
        match voteDe effets h.id with
        | Some o when o = option -> 0.0
        | Some _ -> -C.militantismeConfiance
        | None -> -C.militantismeConfiance / 2.0)
    |> List.filter (fun (_, d) -> d <> 0.0)
    |> colorer p

/// Ce que coûte une campagne pour une cause : ceux qui n'y tiennent pas t'en veulent un peu.
let coutDeCampagne p (jauge: string) =
    Jeu.habitants
    |> List.filter (fun h -> not (tientA h.id jauge))
    |> List.map (fun h -> h.id, -C.militantismeConfiance / 2.0)
    |> colorer p

/// Pourquoi on ne peut pas militer pour le vote de cette situation, ou rien si on peut.
let empechementDeMiliter p situation =
    match situationDe.TryFind situation with
    | None -> Some "situation inconnue"
    | Some s when not (s.genre = Dilemme && s.leviers.Length = 1) -> Some "on ne milite que pour un vote : un dilemme à un levier"
    | Some _ when not (estOuverte p situation) -> Some "ce vote n'est pas ouvert"
    | Some s when Options.levierDe[List.head s.leviers].palier = "cellule" -> Some "cette question se décide dans la cellule : pas de conseil où militer"
    | Some _ when (militePour p situation).IsSome -> Some "tu as déjà milité pour ce vote"
    | Some _ when tempsDeMilitantisme p <= 0 -> Some "tu n'as plus de temps pour militer pendant cette révolution"
    | Some _ -> None

/// Militer chez les voisins pour une option, avant le vote.
let militer p situation (option: string) : Result<Partie, string> =
    match empechementDeMiliter p situation with
    | Some raison -> Error raison
    | None ->
        let s = situationDe[situation]

        if not (effetsDesOptions p s (List.head s.leviers) |> List.exists (fun (o, _) -> o = option)) then
            Error $"option fermée : {option}"
        else
            Ok
                { p with
                    reputation = ajouterReputation (coutDuMilitantisme p s option) p.reputation
                    journal = Milite(p.revolution, situation, option, compagnons p s option) :: p.journal }

/// Mener campagne pour une cause pendant cette révolution.
let menerCampagne p (jauge: string) : Result<Partie, string> =
    if not (Jauges.tous |> List.exists (fun j -> j.id = jauge)) then Error $"cause inconnue : {jauge}"
    elif terminee p then Error "la partie est finie"
    elif tempsDeMilitantisme p <= 0 then Error "tu n'as plus de temps pour militer pendant cette révolution"
    else
        Ok
            { p with
                reputation = ajouterReputation (coutDeCampagne p jauge) p.reputation
                journal = Campagne(p.revolution, jauge, compagnonsDeCampagne p jauge) :: p.journal }

// ---------- Les autres cellules ----------

/// Qui vote pour un profil : l'habitant dont il reprend les attachements, ou le profil lui-même.
let votant (pr: Profil) = defaultArg pr.habitant pr.id

/// Tous ceux dont on calcule le vote : les habitants de la cellule et les profils des autres.
let votants () =
    (Jeu.habitants |> List.map _.id) @ (Jeu.profils |> List.map votant) |> List.distinct

/// Membres d'une autre cellule : autant que d'habitants dans la tienne (six aujourd'hui).
let membresParCellule () = Jeu.habitants.Length

/// Tire un profil selon sa part dans la population adulte (data/jeu/profils.csv).
let tirerProfil graine =
    let total = Jeu.profils |> List.sumBy _.part
    let x, g = tirer graine

    let rec chercher (reste: Profil list) cumul =
        match reste with
        | [ pr ] -> pr
        | pr :: suite -> if x * total < cumul + pr.part then pr else chercher suite (cumul + pr.part)
        | [] -> failwith "aucun profil"

    votant (chercher Jeu.profils 0.0), g

/// Les forces du militantisme (data/coefficients.csv) ; les tests les forcent pour voir le mécanisme.
type Forces =
    { mobilisation: float
      persuasionVote: float
      engagement: float
      cellules: int }

let forces () =
    { mobilisation = C.militantismeMobilisation
      persuasionVote = C.militantismePersuasionVote
      engagement = C.militantismeEngagement
      cellules = int C.militantismeCellules }

/// Ce qu'il faut savoir pour tirer le vote d'une cellule : les effets des options, et ce que les
/// campagnes ont fait chez les voisines.
type Contexte =
    { forces: Forces
      options: string list
      effets: (string * (string * float) list) list
      /// la part convaincue de chaque cause, chez les voisines
      causes: (string * float) list
      /// l'option pour laquelle le joueur milite, s'il milite
      milite: string option
      /// les mouvements, partout : la cause, la part convaincue, la part des cellules visitées et
      /// l'option qui sert le mieux la cause (rien si aucune ne la sert mieux que les autres)
      mouvements: (string * float * float * string option) list }

/// L'option qui sert le mieux une cause, si une la sert mieux que les autres.
let optionDeLaCause (effets: (string * (string * float) list) list) (jauge: string) =
    let effet (d: (string * float) list) = d |> List.tryFind (fun (x, _) -> x = jauge) |> Option.map snd |> Option.defaultValue 0.0

    match effets |> List.map (fun (o, d) -> o, effet d) |> List.sortByDescending snd with
    | (o, a) :: (_, b) :: _ when a - b > indifference -> Some o
    | _ -> None

/// La part convaincue de chaque cause : chez les voisines, les campagnes du joueur et les
/// mouvements ; ailleurs, les mouvements seuls.
let partsConvaincues (ctx: Contexte) (voisine: bool) =
    let duPays = ctx.mouvements |> List.map (fun (j, c, _, _) -> j, c)
    let locales = if voisine then ctx.causes else []

    (duPays @ locales)
    |> List.groupBy fst
    |> List.map (fun (j, qs) -> j, 1.0 - (qs |> List.fold (fun r (_, q) -> r * (1.0 - q)) 1.0))
    |> List.filter (fun (_, q) -> q > 0.0)
    |> List.sortBy fst

/// Le vote de quelqu'un que des campagnes ont convaincu : les causes comptent pour lui en plus.
let voteConvaincu (ctx: Contexte) votant (causes: string list) =
    let poids (d: (string * float) list) =
        ressenti d votant
        + (causes |> List.sumBy (fun j -> C.militantismePoidsCause * (d |> List.tryFind (fun (x, _) -> x = j) |> Option.map snd |> Option.defaultValue 0.0)))

    let scores = ctx.effets |> List.map (fun (o, d) -> o, poids d)

    match scores |> List.sortByDescending snd with
    | (o, a) :: (_, b) :: _ when a - b > indifference -> Some o
    | [ (o, _) ] -> Some o
    | _ -> None

/// Un contact militant pour une option : qui s'abstient vote pour elle (mobilisation), qui vote
/// autrement change d'avis (persuasion), chacun avec sa probabilité.
let contacter (fs: Forces) (option: string) (votes: string option list) graine =
    votes
    |> List.fold
        (fun (acc, g) v ->
            let x, g2 = tirer g

            let v2 =
                match v with
                | None when x < fs.mobilisation -> Some option
                | Some o when o <> option && x < fs.persuasionVote -> Some option
                | v -> v

            (v2 :: acc), g2)
        ([], graine)
    |> fun (acc, g) -> List.rev acc, g

/// Le vote d'une autre cellule : ses membres, tirés selon leur part ; certains convaincus par les
/// campagnes (chez les voisines) et les mouvements (partout) ; puis ses propres militants ; puis les
/// mouvements qui passent ; puis le joueur s'il la visite. Rend son mandat, son mandat sans le
/// joueur, et les voix qu'il a gagnées.
///
/// Les campagnes et les mouvements tirent au sort à part, et chaque membre prend le même nombre de
/// tirages quoi qu'il vote : avec ou sans eux, le reste du vote tire les mêmes nombres, et seul ce
/// qu'ils font change le mandat.
let tirerCelluleAvec (ctx: Contexte) (votes: Map<string, string option>) (voisine: bool) (visitee: bool) graine =
    let membres, g =
        List.init (membresParCellule ()) id
        |> List.fold (fun (acc, g) _ -> let m, g2 = tirerProfil g in (m :: acc), g2) ([], graine)

    // les convaincus : par les campagnes chez les voisines, par les mouvements partout
    let parts = partsConvaincues ctx voisine
    let aPart = (g * 69621L + 7L) % 2147483648L

    let premiers, aPart =
        membres
        |> List.fold
            (fun (acc, ga) m ->
                if not parts.IsEmpty then
                    let causes, ga =
                        parts |> List.fold (fun (cs, ga) (j, q) -> let x, g2 = tirer ga in (if x < q then j :: cs else cs), g2) ([], ga)

                    ((if causes.IsEmpty then votes[m] else voteConvaincu ctx m causes) :: acc), ga
                else
                    (votes[m] :: acc), ga)
            ([], aPart)
        |> fun (acc, ga) -> List.rev acc, ga

    // ses propres militants : une part de ceux qui votent, chacun pour ce qu'il vote
    let apresMilitants, g =
        premiers
        |> List.fold
            (fun (vs, g) v ->
                // le contact se tire même quand il ne milite pas : le même nombre de tirages
                let x, g2 = tirer g
                let contactes, g3 = contacter ctx.forces (defaultArg v "") vs g2

                match v with
                | Some _ when x < ctx.forces.engagement -> contactes, g3
                | _ -> vs, g3)
            (premiers, g)

    // les mouvements qui passent par elle, chacun pour l'option qui sert sa cause
    let apresMilitants, _ =
        ctx.mouvements
        |> List.fold
            (fun (vs, ga) (_, _, presence, option) ->
                match option with
                | Some o when presence > 0.0 ->
                    let x, g2 = tirer ga
                    if x < presence then contacter ctx.forces o vs g2 else vs, g2
                | _ -> vs, ga)
            (apresMilitants, aPart)

    let sans, gTirage = trancher ctx.options apresMilitants g

    match ctx.milite with
    | Some o when visitee ->
        // son passage tire au sort à part : avec ou sans lui, la suite des cellules est la même, et
        // une égalité se départage avec le même tirage ; seul son passage change le mandat
        let avec, _ = contacter ctx.forces o apresMilitants ((gTirage * 48271L + 11L) % 2147483648L)
        let gagnees = List.zip apresMilitants avec |> List.filter (fun (a, b) -> a <> b) |> List.length
        let mandat, _ = trancher ctx.options avec g
        mandat, sans, gagnees, gTirage
    | _ -> sans, sans, 0, gTirage

/// Une cellule ordinaire, loin du joueur : ses membres et ses militants.
let tirerCellule (ctx: Contexte) votes graine =
    let m, _, _, g = tirerCelluleAvec { ctx with causes = []; milite = None } votes false false graine
    m, g

/// Tire `n` mandats d'unités d'un palier, connaissant comment se tire une unité.
let tirerMandats n (tirerUnite: int64 -> string * int64) graine =
    List.init n id |> List.fold (fun (acc, g) _ -> let m, g2 = tirerUnite g in (m :: acc), g2) ([], graine)

/// Un palier au-dessus : une unité est le conseil de `d` unités du palier d'en dessous.
let uniteDuDessus options d (tirerUnite: int64 -> string * int64) graine =
    let mandats, g = tirerMandats d tirerUnite graine
    trancher options (mandats |> List.map Some) g

/// Tire une option selon une distribution (option, part).
let tirerSelon (q: (string * float) list) graine =
    let x, g = tirer graine

    let rec chercher reste cumul =
        match reste with
        | [ (o, _) ] -> o
        | (o, f) :: suite -> if x < cumul + f then o else chercher suite (cumul + f)
        | [] -> failwith "distribution vide"

    chercher q 0.0, g

/// Combien d'unités on tire pour estimer comment vote une unité d'un palier : plus haut, une unité
/// réunit des millions de cellules, qu'on ne tire pas une à une.
let echantillon = 300

/// La distribution des mandats d'une unité, estimée sur `echantillon` tirages.
let estimer (tirerUnite: int64 -> string * int64) graine =
    let mandats, g = tirerMandats echantillon tirerUnite graine
    let n = float mandats.Length
    (mandats |> List.countBy id |> List.sortBy fst |> List.map (fun (o, k) -> o, float k / n)), g

// ---------- Le vote, de l'assemblée au sommet ----------

/// La graine d'un vote : celle de la partie, la situation et le levier (une même partie donne les
/// mêmes votes, deux votes différents des tirages différents).
let graineDuVote p (situation: string) (levier: string) =
    let h = (situation + "/" + levier) |> Seq.fold (fun (a: int64) c -> (a * 31L + int64 c) % 2147483647L) 7L
    (p.graineDepart * 1009L + h) % 2147483648L

/// Le vote d'une décision : l'assemblée de la cellule (avec le joueur), puis les conseils. Rien si
/// l'option du joueur n'est pas ouverte : on ne vote que parmi les options ouvertes.
let voterAvec (fs: Forces) p (s: Situation) (levier: string) (choixDuJoueur: string) : Vote option =
    let effets = effetsDesOptions p s levier
    let options = effets |> List.map fst

    if not (List.contains choixDuJoueur options) then None else

    let l = Options.levierDe[levier]
    let votes = votants () |> List.map (fun h -> h, voteDe effets h) |> Map.ofList
    let assemblee = Jeu.habitants |> List.map (fun h -> h.id, votes[h.id])
    let mandatCellule, graine = trancher options (Some choixDuJoueur :: (assemblee |> List.map snd)) (graineDuVote p s.id levier)

    let d = max 2 (int (Moteur.curseur "del" p.etat))
    let sommet, unitesAuSommet = Moteur.structure p.etat

    let ctx =
        { forces = fs
          options = options
          effets = effets
          causes = convaincus p d
          milite = militePour p s.id |> Option.filter (fun o -> List.contains o options)
          mouvements = mouvements p |> List.map (fun mv -> mv.cause, mv.convaincus, presenceDe p mv, optionDeLaCause effets mv.cause) }

    let celluleOrdinaire = tirerCellule ctx votes

    // combien de conseils au-dessus de l'assemblée
    let hauteur =
        match l.palier with
        | "cellule" -> 0
        | "entre-cellules" -> 1
        | _ -> sommet + 1

    // le premier conseil : les voisines, dont quelques-unes que le joueur a visitées
    let mutable voixGagnees = 0
    let mutable basculees = 0

    let voisines n graine =
        // chaque militant, le joueur et ceux qui viennent avec lui, visite `cellules` voisines
        let visites = fs.cellules * (1 + (militeAvec p s.id).Length)

        List.init n id
        |> List.fold
            (fun (acc, g) i ->
                let m, sans, gagnees, g2 = tirerCelluleAvec ctx votes true (i < visites) g
                voixGagnees <- voixGagnees + gagnees
                if m <> sans then basculees <- basculees + 1
                (m :: acc), g2)
            ([], graine)
        |> fun (acc, g) -> List.rev acc, g

    let rec monter niveau (mandat: string) (tirerUnite: int64 -> string * int64) graine etages =
        if niveau > hauteur then
            List.rev etages, mandat
        else
            // au sommet, le conseil réunit les unités qui restent ; plus bas, `d` unités
            let taille = if niveau = sommet + 1 then max 1 (int unitesAuSommet) else d
            let autres, g = if niveau = 1 then voisines (taille - 1) graine else tirerMandats (taille - 1) tirerUnite graine
            let decision, g = trancher options (Some mandat :: (autres |> List.map Some)) g
            let etage = { niveau = niveau; mandat = mandat; autres = autres; decision = decision }
            // une unité du palier suivant : un conseil de `d` unités de celui-ci, tirées selon leur distribution
            let q, g = estimer tirerUnite g
            monter (niveau + 1) decision (uniteDuDessus options d (tirerSelon q)) g (etage :: etages)

    let etageCellule =
        { niveau = 0
          mandat = choixDuJoueur
          autres = []
          decision = mandatCellule }

    let etages, decision = monter 1 mandatCellule celluleOrdinaire graine [ etageCellule ]

    Some
        { levier = levier
          palier = l.palier
          assemblee = assemblee
          joueur = choixDuJoueur
          etages = etages
          milite = ctx.milite
          avec = (if ctx.milite.IsSome then militeAvec p s.id else [])
          voixGagnees = voixGagnees
          basculees = basculees
          mouvements = ctx.mouvements |> List.choose (fun (j, _, presence, o) -> o |> Option.map (fun o -> j, o, presence))
          decision = decision }

let voter p s levier choixDuJoueur = voterAvec (forces ()) p s levier choixDuJoueur

/// La décision qui s'applique dans la partie (décision de l'auteur, 28 novembre 2026 : le conseil
/// décide à la place du joueur) : pour un dilemme à un levier, le choix du joueur est son vote, et
/// le vote décide ; ailleurs (prévention, paris, dilemme à plusieurs leviers), le choix du joueur.
let voteDeLaDecision p (situation: string) (choix: Choix list) : Vote option =
    match situationDe.TryFind situation, choix with
    | Some s, [ ch ] when s.genre = Dilemme && s.leviers = [ ch.levier ] && estOuverte p situation -> voter p s ch.levier ch.option
    | _ -> None
