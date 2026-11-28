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
              let v = Conseil.voter p s "monnaie" "sans"
              Expect.equal v.palier "pays" "la monnaie se décide pour le pays"
              Expect.isGreaterThan v.etages.Length 2 "plusieurs conseils au-dessus de l'assemblée"

              let s2 = situationDe["vivre.relais"]
              let v2 = Conseil.voter p s2 "relais" "relais"
              Expect.equal v2.etages.Length 1 "un levier de la cellule s'arrête à l'assemblée"
          }
          test "une même partie donne les mêmes votes" {
              let p = ok (nouvelle "vivre")
              let s = situationDe["vivre.monnaie"]
              Expect.equal (Conseil.voter p s "monnaie" "bons") (Conseil.voter p s "monnaie" "bons") "rejouable"
          } ]
