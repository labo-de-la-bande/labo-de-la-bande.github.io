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
/// Le levier dit jusqu'où monte la décision : `cellule` (l'assemblée seule), `entre-cellules` (le
/// premier conseil), `pays` (jusqu'au sommet). Tout dépend de la graine de la partie : une même
/// partie donne les mêmes votes.
module Labo.Jeu.Conseil

open Labo.Data
open Labo.Engine
open Labo.Jeu.Partie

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

/// Ce que vote une autre cellule, tirée au hasard : ses membres, selon leur part dans la
/// population, puis son mandat.
let tirerCellule options (votes: Map<string, string option>) graine =
    let membres, g =
        List.init (membresParCellule ()) id
        |> List.fold (fun (acc, g) _ -> let m, g2 = tirerProfil g in (m :: acc), g2) ([], graine)

    trancher options (membres |> List.map (fun m -> votes[m])) g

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
let voter p (s: Situation) (levier: string) (choixDuJoueur: string) : Vote option =
    let effets = effetsDesOptions p s levier
    let options = effets |> List.map fst

    if not (List.contains choixDuJoueur options) then None else

    let l = Options.levierDe[levier]
    let votes = votants () |> List.map (fun h -> h, voteDe effets h) |> Map.ofList
    let assemblee = Jeu.habitants |> List.map (fun h -> h.id, votes[h.id])
    let mandatCellule, graine = trancher options (Some choixDuJoueur :: (assemblee |> List.map snd)) (graineDuVote p s.id levier)

    let d = max 2 (int (Moteur.curseur "del" p.etat))
    let sommet, unitesAuSommet = Moteur.structure p.etat

    // combien de conseils au-dessus de l'assemblée
    let hauteur =
        match l.palier with
        | "cellule" -> 0
        | "entre-cellules" -> 1
        | _ -> sommet + 1

    let rec monter niveau (mandat: string) (tirerUnite: int64 -> string * int64) graine etages =
        if niveau > hauteur then
            List.rev etages, mandat
        else
            // au sommet, le conseil réunit les unités qui restent ; plus bas, `d` unités
            let taille = if niveau = sommet + 1 then max 1 (int unitesAuSommet) else d
            let autres, g = tirerMandats (taille - 1) tirerUnite graine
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

    let etages, decision =
        monter 1 mandatCellule (tirerCellule options votes) graine [ etageCellule ]

    Some
        { levier = levier
          palier = l.palier
          assemblee = assemblee
          joueur = choixDuJoueur
          etages = etages
          decision = decision }

/// La décision qui s'applique dans la partie (décision de l'auteur, 28 novembre 2026 : le conseil
/// décide à la place du joueur) : pour un dilemme à un levier, le choix du joueur est son vote, et
/// le vote décide ; ailleurs (prévention, paris, dilemme à plusieurs leviers), le choix du joueur.
let voteDeLaDecision p (situation: string) (choix: Choix list) : Vote option =
    match situationDe.TryFind situation, choix with
    | Some s, [ ch ] when s.genre = Dilemme && s.leviers = [ ch.levier ] && estOuverte p situation -> voter p s ch.levier ch.option
    | _ -> None
