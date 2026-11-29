/// Le conseil des délégués : la majorité, le palier, une même partie donne les mêmes votes.
module Labo.Tests.ConseilTests

open Expecto
open Labo.Jeu
open Labo.Jeu.Partie

let ok r =
    match r with
    | Ok v -> v
    | Error e -> failtest $"%A{e}"

let tests =
    testList
        "conseil"
        [ test "la majorité relative, et rien à égalité" {
              Expect.equal (Conseil.majorite [ Some "a"; Some "a"; Some "b"; None ]) (Some "a") "a l'emporte"
              Expect.equal (Conseil.majorite [ Some "a"; Some "b" ]) None "égalité"
              Expect.equal (Conseil.majorite [ None; None ]) None "personne ne vote"
          }
          test "le palier dit jusqu'où monte la décision" {
              let p = ok (nouvelle "vivre")
              let s = situationDe["vivre.monnaie"]
              let v = Conseil.voter p s "monnaie" "sans" |> Option.get
              Expect.equal v.palier "pays" "la monnaie se décide pour le pays"
              Expect.isGreaterThan v.etages.Length 2 "plusieurs conseils au-dessus de l'assemblée"

              let s2 = situationDe["vivre.relais"]
              let v2 = Conseil.voter p s2 "relais" "relais" |> Option.get
              Expect.equal v2.etages.Length 1 "un levier de la cellule s'arrête à l'assemblée"
          }
          test "une même partie donne les mêmes votes" {
              let p = ok (nouvelle "vivre")
              let s = situationDe["vivre.monnaie"]
              Expect.equal (Conseil.voter p s "monnaie" "bons") (Conseil.voter p s "monnaie" "bons") "rejouable"
          }
          test "on ne vote que parmi les options ouvertes" {
              let p = ok (nouvelle "vivre")
              Expect.isNone (Conseil.voter p situationDe["vivre.monnaie"] "monnaie" "inconnue") "option inconnue"
          }
          test "dans la partie, le vote décide, et le choix du joueur est son vote" {
              let p = ok (nouvelle "vivre")
              let s = situationDe["vivre.monnaie"]
              // chaque option votée par le joueur : la décision appliquée est celle du vote
              for o in Options.optionsDe["monnaie"] do
                  match Conseil.voter p s "monnaie" o.id with
                  | None -> ()
                  | Some v ->
                      let p2 = ok (Journal.jouer (Action.Decider(s.id, [ { levier = "monnaie"; option = o.id } ])) p)
                      Expect.equal (Journal.decisionDe p2 s.id) (Some [ { levier = "monnaie"; option = v.decision } ]) "le vote s'applique"
                      Expect.equal (p2.votes.TryFind s.id |> Option.map _.joueur) (Some o.id) "le vote du joueur est gardé"
                      Expect.equal p2.actions [ Action.Decider(s.id, [ { levier = "monnaie"; option = o.id } ]) ] "le journal garde le vote du joueur"
                      // le code de partie rejoue le même vote
                      let p3 = ok (Journal.decoder (Journal.encoder p2) |> Result.mapError Journal.decrireErreur)
                      Expect.equal (Journal.decisionDe p3 s.id) (Journal.decisionDe p2 s.id) "rejoué à l'identique"
          }
          test "on milite pour un vote qui monte au conseil, une fois par révolution, et ça coûte de la confiance" {
              let p = ok (nouvelle "vivre")
              Expect.isSome (Conseil.empechementDeMiliter p "vivre.relais") "le relais se décide dans la cellule"
              Expect.isNone (Conseil.empechementDeMiliter p "vivre.coord") "la coordination monte au conseil"
              let cout = Conseil.coutDuMilitantisme p situationDe["vivre.coord"] "registre"
              let p2 = ok (Journal.jouer (Action.Militer("vivre.coord", "registre")) p)
              Expect.equal (Conseil.militePour p2 "vivre.coord") (Some "registre") "au journal"
              Expect.isNonEmpty cout "quelqu'un vote autrement ou s'abstient"

              for (h, d) in cout do
                  Expect.floatClose Accuracy.high (p2.reputation[h] - p.reputation[h]) d h

              Expect.isError (Journal.jouer (Action.MenerCampagne "egalite") p2) "plus de temps pendant cette révolution"
              let p3 = ok (Journal.decoder (Journal.encoder p2) |> Result.mapError Journal.decrireErreur)
              Expect.equal p3.reputation p2.reputation "le code rejoue le militantisme"
          }
          test "militer fait voter les voisins : mobilisés et convaincus à coup sûr, ils suivent" {
              let p = ok (Journal.jouer (Action.Militer("vivre.coord", "registre")) (ok (nouvelle "vivre")))
              let s = situationDe["vivre.coord"]
              let certain: Conseil.Forces = { mobilisation = 1.0; persuasionVote = 1.0; engagement = 0.0; cellules = 1000 }
              let v = Conseil.voterAvec certain p s "coord" "registre" |> Option.get
              Expect.equal v.palier "entre-cellules" "un seul conseil"
              Expect.equal v.decision "registre" "toutes les voisines visitées votent registre"
              Expect.isGreaterThan v.voixGagnees 0 "des voix gagnées"
              let sans = { certain with mobilisation = 0.0; persuasionVote = 0.0 }
              Expect.equal (Conseil.voterAvec sans p s "coord" "registre" |> Option.get).voixGagnees 0 "sans force, rien"
          }
          test "on milite avec ceux de la cellule qui votent pareil et font confiance" {
              let p0 = ok (nouvelle "vivre")
              let s = situationDe["vivre.coord"]
              let avec = Conseil.compagnons p0 s "registre"
              let p = ok (Journal.jouer (Action.Militer("vivre.coord", "registre")) p0)
              Expect.equal (Conseil.militeAvec p "vivre.coord") avec "au journal"
              let effets = Conseil.effetsDesOptions p0 s "coord"
              for h in avec do Expect.equal (Conseil.voteDe effets h) (Some "registre") $"{h} vote registre"
              let v = Conseil.voter p s "coord" "registre" |> Option.get
              Expect.equal v.avec avec "le vote le dit"
              // pas de compagnon qui se méfie
              let mefiants = { p0 with reputation = p0.reputation |> Map.map (fun _ _ -> -1.0) }
              Expect.isEmpty (Conseil.compagnons mefiants s "registre") "qui se méfie ne vient pas"
          }
          test "une campagne convainc une part des voisins, et en appelle une autre" {
              let p = ok (Journal.jouer (Action.MenerCampagne "egalite") (ok (nouvelle "vivre")))
              let cs = Conseil.campagnes p
              Expect.equal cs.Length 2 "la tienne et celle des autres"
              Expect.equal (snd cs[0]) (snd cs[1]) "de même force"
              Expect.equal (snd cs[0]) (1 + (Conseil.compagnonsDeCampagne (ok (nouvelle "vivre")) "egalite").Length) "avec ceux qui tiennent à l'égalité"
              let q = Conseil.convaincus p 30 |> Map.ofList
              Expect.isGreaterThan q["egalite"] 0.0 "une part convaincue"
          }
          // une campagne avant le début de la partie : un mouvement qui a déjà des années (une mesure)
          test "une campagne fait naître un mouvement : il recrute, puis s'use quand il n'a plus personne à convaincre" {
              let p = ok (nouvelle "vivre")
              let mouvement ans = Conseil.mouvements { p with journal = [ Campagne(-ans, "egalite", []) ] } |> List.find (fun m -> m.cause = "egalite")
              Expect.isGreaterThan (mouvement 0).militants 0.0 "des convaincus militent à leur tour"
              Expect.isGreaterThan (mouvement 5).militants (mouvement 0).militants "il grandit"
              Expect.isGreaterThan (mouvement 20).convaincus (mouvement 5).convaincus "la cause gagne du terrain"
              Expect.isLessThan (mouvement 75).militants (mouvement 20).militants "des militants arrêtent"
              Expect.isLessThanOrEqual (mouvement 75).convaincus 1.0 "pas plus que tout le monde"
          }
          test "aux votes, un mouvement milite pour l'option qui sert sa cause, partout dans le pays" {
              let p0 = ok (nouvelle "vivre")
              let s = situationDe["vivre.coord"]
              let sans = Conseil.voter p0 s "coord" "registre" |> Option.get
              Expect.isEmpty sans.mouvements "pas de campagne, pas de mouvement"
              let p = { p0 with journal = Campagne(-10, "egalite", []) :: p0.journal }
              let effets = Conseil.effetsDesOptions p s "coord"
              let v = Conseil.voter p s "coord" "registre" |> Option.get

              match Conseil.optionDeLaCause effets "egalite" with
              | Some o -> Expect.exists v.mouvements (fun (j, o2, q) -> j = "egalite" && o2 = o && q > 0.0) "le mouvement pour l'égalité y milite"
              | None -> Expect.isFalse (v.mouvements |> List.exists (fun (j, _, _) -> j = "egalite")) "aucune option ne sert mieux l'égalité"
          } ]
