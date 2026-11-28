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
          } ]
