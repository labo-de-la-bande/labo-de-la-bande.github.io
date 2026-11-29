/// `labo conseil` : ce que l'assemblée de la cellule, puis le conseil des délégués, auraient décidé
/// à chaque décision d'une façon de jouer de `labo explorer`. Le parcours se joue comme dans
/// `labo explorer` (le choix de la stratégie s'applique, sans vote) : on regarde, à côté, ce
/// qu'aurait donné le vote. Dans le jeu, c'est le vote qui s'applique (Journal.deciderEnConseil).
module Labo.Jouer.ConseilRapport

open System
open Labo.Data
open Labo.Jeu
open Labo.Jeu.Partie
open Labo.Jouer.Explorer

let libelleOption levier option =
    match Options.optionsDe[levier] |> List.tryFind (fun o -> o.id = option) with
    | Some o -> o.libelle
    | None -> option

/// Joue le parcours comme `labo explorer`, en gardant l'état d'avant chaque décision.
let rec jouerEnGardant st p acc =
    match ouvertes p |> List.tryFind estDecision with
    | Some s ->
        let c = choisir st p s

        match decider p s.id c with
        | Ok p2 -> jouerEnGardant st p2 ((p, s, c) :: acc)
        | Error e -> Error(decrire e)
    | None when terminee p -> Ok(List.rev acc)
    | None ->
        match finirRevolution p with
        | Ok p2 -> jouerEnGardant st p2 acc
        | Error e -> Error(decrire e)

/// Les mouvements : comment grandit celui qu'une campagne fait naître, et ce qu'il change aux votes
/// quand il a quelques années (les campagnes sont placées avant le début de la partie : une mesure).
let mouvements (st: Strategie) (decisions: (Partie * Labo.Data.Situation * Choix list) list) =
    match decisions with
    | [] -> ()
    | (p0, _, _) :: _ ->
        let avec = [ "a"; "b" ]
        let cause = "egalite"
        printfn "\n  Les mouvements (campagne pour « %s » avec %d habitants ; une autre campagne, de même force, pour une cause tirée au sort) :" cause (1 + avec.Length)

        for (titre, campagnesDe) in [ "une seule campagne", (fun ans -> [ Campagne(-ans, cause, avec) ]); "une campagne chaque révolution", (fun ans -> [ for r in -ans .. 0 -> Campagne(r, cause, avec) ]) ] do
            let ligne ans =
                match Conseil.mouvements { p0 with journal = campagnesDe ans } |> List.tryFind (fun m -> m.cause = cause) with
                | Some m -> $"{ans} an(s) : {m.militants:F0} militants, {100.0 * m.convaincus:F2} %% convaincus, {100.0 * Conseil.presenceDe p0 m:F2} %% des cellules visitées"
                | None -> ""

            printfn "    %s :" titre
            for ans in [ 0; 1; 2; 5; 10; 20; 40; 75 ] do printfn "      %s" (ligne ans)

        for ans in [ 5; 10; 20; 40 ] do
            let mutable changees = 0
            let mutable total = 0
            let mutable details = []

            for (p, s, c) in decisions do
                match s.genre, c with
                | Dilemme, [ ch ] when s.leviers.Length = 1 ->
                    match Conseil.voter p s ch.levier ch.option, Conseil.voter { p with journal = Campagne(-ans, cause, avec) :: p.journal } s ch.levier ch.option with
                    | Some v, Some vm ->
                        total <- total + 1
                        if v.decision <> vm.decision then
                            changees <- changees + 1
                            let pour = vm.mouvements |> List.map (fun (j, o, q) -> $"{j} pour {o} ({100.0 * q:F1} %%)") |> String.concat ", "
                            details <- $"{s.titre} : {v.decision} → {vm.decision} [{pour}]" :: details
                    | _ -> ()
                | _ -> ()

            printfn "    un mouvement né il y a %d ans change %d vote(s) sur %d" ans changees total
            for d in List.rev details do printfn "      %s" d

let executer (args: string list) =
    let noms = args |> List.filter (fun a -> not (a.StartsWith "--"))
    let sts = match noms with [] -> [ strategies |> List.find (fun s -> s.id = "fidelite") ] | ns -> strategies |> List.filter (fun s -> List.contains s.id ns)

    printfn "Le conseil des délégués : ce que la cellule, puis le conseil, auraient décidé (le parcours applique le choix de la stratégie ; dans le jeu, le vote s'applique)."
    printfn "Chacun vote pour l'option dont les effets lui conviennent le mieux, d'après le modèle et ce qui compte pour lui (attachements.csv)."
    printfn "Règles proposées par l'assistant : src/Labo.Jeu/Conseil.fs."

    for st in sts do
        let config: Journal.Configuration = { region = "france"; graine = 1L; hasard = false; parcours = parcoursComplet }

        match Journal.commencer config |> Result.bind (fun p -> jouerEnGardant st p []) with
        | Error e -> eprintfn "%s : %s" st.id e
        | Ok decisions ->
            printfn "\n%s : %s" st.id st.description
            let mutable differentes = 0
            let mutable total = 0
            let mutable militables = 0
            let mutable gagnes = 0
            let mutable perdus = 0

            for (p, s, c) in decisions do
                // seulement les dilemmes à un levier : un choix parmi des options
                match s.genre, c with
                | Dilemme, [ ch ] when s.leviers.Length = 1 ->
                  match Conseil.voter p s ch.levier ch.option with
                  | None -> ()
                  | Some v ->
                    total <- total + 1
                    if v.decision <> ch.option then differentes <- differentes + 1

                    let assemblee =
                        v.assemblee
                        |> List.map (fun (h, o) -> $"""{(Jeu.habitants |> List.find (fun x -> x.id = h)).nom} {(match o with Some o -> o | None -> "hésite")}""")
                        |> String.concat ", "

                    let etages =
                        v.etages
                        |> List.filter (fun e -> e.niveau > 0)
                        |> List.map (fun e -> $"conseil {e.niveau} : {e.decision}")
                        |> String.concat " → "

                    let mandat = (v.etages |> List.head).decision
                    let marque = if v.decision = ch.option then "" else "   ≠ le choix du joueur"
                    printfn "  %s (palier %s)" s.titre v.palier
                    printfn "      joueur : %s · assemblée : %s → mandat : %s" ch.option assemblee mandat
                    if etages <> "" then printfn "      %s" etages
                    printfn "      décision : %s%s" (libelleOption ch.levier v.decision) marque

                    // si le joueur avait milité chez les voisins pour son choix, avant le vote
                    match Conseil.militer p s.id ch.option |> Result.map (fun pm -> Conseil.voter pm s ch.levier ch.option) with
                    | Ok(Some vm) ->
                        militables <- militables + 1
                        if vm.decision = ch.option && v.decision <> ch.option then gagnes <- gagnes + 1
                        if vm.decision <> ch.option && v.decision = ch.option then perdus <- perdus + 1
                        printfn "      en militant pour %s avec %d habitant(s) : %d voix gagnées, %d cellule(s) basculée(s) sur %d visitées → %s" ch.option vm.avec.Length vm.voixGagnees vm.basculees (int Labo.Data.Coefficients.militantismeCellules * (1 + vm.avec.Length)) vm.decision
                    | _ -> ()
                | _ -> ()

            printfn "  En tout : %d décision(s) sur %d où le vote aurait donné autre chose que le choix du joueur." differentes total
            printfn "  En militant avant chaque vote qui monte au conseil (%d) : %d vote(s) gagné(s) pour le choix du joueur, %d perdu(s)." militables gagnes perdus
            if List.contains "--mouvements" args then mouvements st decisions

    0
