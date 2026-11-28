# Mises à jour

La France bouge, et ses chiffres aussi. Cette liste dit quelles valeurs revoir, quand, et où chercher. Chaque valeur France affiche sa date dans le jeu (atelier) et dans la bannière du Labo (au survol).

Pour signaler un chiffre dépassé : le lien « signaler » à côté de chaque source, ou un [formulaire de correction](https://github.com/labo-de-la-bande/labo-de-la-bande.github.io/issues/new?template=correction.yml).

## Les valeurs France des jauges

| Jauge | Valeur | Date | Source | Rythme |
|---|---|---|---|---|
| Sécurité | 78 (5 attaques sur 9 tiennent, 4 se fissurent) | oct. 2026 | jugement | si le stress test change |
| Criminalité | 975 homicides | 2025 (bilan de juillet 2026) | Ministère de l'Intérieur (SSMSI) | chaque année, début d'année |
| Liberté | 90 020 détenus + au plus 1 959 personnes en centre de rétention (le nombre de places) | sept. 2026 ; 2024 pour la rétention | statistiques pénitentiaires mensuelles ; rapport annuel des associations présentes en rétention | chaque mois ; chaque année |
| Moyens libérés | 29,5 Md€ (prisons, police, gendarmerie) | 2025 | loi de finances (avis parlementaires) | chaque année |
| Niveau de vie | 15,4 % sous le seuil de pauvreté, écart de 3,5 | 2023 | Insee Première n° 2063 | chaque année, automne |
| Nourriture | 12 % n'ont pas assez à manger | 2024 | Crédoc | chaque année ; repas des Restos du Cœur à chaque campagne |
| Ressources | 9 sur 10 couvertes, surtout par import | oct. 2026 | jugement | si les importations changent |
| Échanges | exportations = 88 % des importations | 2024 | Douanes | chaque année, février |
| Pouvoirs | 45 | oct. 2026 | jugement appuyé sur des faits (voir plus bas) | à chaque grand événement, au moins tous les trois mois |
| Égalité | 35 | oct. 2026 | jugement appuyé sur Insee (Mayotte), Défenseur des droits, IPP | chaque année et à chaque nouvelle enquête |
| Principes | 15 | oct. 2026 | jugement | sans rythme fixe |

## Suivis datés

| À revoir | Quand | Pourquoi |
|---|---|---|
| Suites des enquêtes IGPN après le mouvement lycéen et le 17 octobre 2026 (Lens, Bastille, Caen…) | avril 2027, puis tous les six mois | mesurer la justice à deux vitesses : combien de procès, dans quels délais |
| Grenades assourdissantes : suspendues le 7 octobre 2026 pour les lycéens, réautorisées le 16 octobre | à chaque annonce | suivre les armes utilisées en manifestation |
| Justice à deux vitesses (depuis les gilets jaunes, 2018-2019 ; émeutes de 2023 ; octobre 2026) | à chaque mouvement social | valeur France de Pouvoirs |
| Chiffres CEPEJ (11,3 juges pour 100 000 habitants, médiane 17,6) | dès que possible | lus dans des sources secondaires : à vérifier dans le rapport du Conseil de l'Europe |
| Part des viols jugés par les cours criminelles départementales (85 % ?) | dès que possible | chiffre lu dans un amendement : à vérifier dans le rapport parlementaire de 2025 |
| Pauvreté à Mayotte (77 %, données 2018) | à la prochaine publication Insee | donnée ancienne, avant le cyclone Chido |
| Contrôles au faciès (20 fois plus, enquête 2017) | à la prochaine enquête du Défenseur des droits | donnée ancienne |
| Violences sexuelles non poursuivies (83 %, affaires de 2012 à 2019 ; viols : 92 % en 2019) | à la prochaine note IPP | la première version donnait 86 %, corrigée en mai 2025 |
| Technique et IA (constat d'octobre 2026) : électricité des data centers (RTE), empreinte du numérique (ADEME-Arcep), parts du cloud (Synergy), vidéosurveillance algorithmique (expérimentation jusqu'à fin 2027), recours contre l'algorithme de la CNAF (Conseil d'État), illectronisme (Insee) | tous les trois mois | sujet qui bouge très vite ; plusieurs chiffres lus dans des sources secondaires |
| Autres privations de liberté à ajouter à la jauge Liberté de la France : psychiatrie sans consentement (76 000 personnes en 2022), garde à vue, zones d'attente | dès qu'on trouve le nombre de personnes enfermées à un instant donné | le Contrôleur général des lieux de privation de liberté publie des « éléments de chiffrage » |
| Temporalité jusqu'à la rupture (chantier du 28 novembre 2026) : prévision climatique de l'OMM | chaque année, mai (la mise à jour 2026 reste à lire) | `omm2025` : la date du seuil de +1,5 °C |
| Temporalité : intérêts de la dette (Cour des comptes) | février et juin | `cdc-spfp2026` : la projection pour 2029 |
| Temporalité : Haut Conseil pour le climat | chaque année, juillet | `hcc2025`, `hcc2026` : la France prête ou non face au climat |
| Temporalité : bilan énergétique (SDES) | chaque année, avril (provisoire) | `sdes24`, `sdes25-provisoire` : part du pétrole, indépendance énergétique |
| Temporalité : limites planétaires (Planetary Health Check) | chaque année, septembre | `phc2025` |
| Temporalité : Global Risks Report (Forum économique mondial) | chaque année, janvier | `wef2026` |
| Temporalité : TRACC et Revue nationale stratégique | à chaque révision | `tracc`, `rns2025` : si l'État change sa trajectoire climatique ou sa lecture des menaces |

## Comment faire une mise à jour

1. Vérifier le nouveau chiffre dans la source d'origine, pas dans un article qui la cite.
2. Changer la valeur, son texte et sa date dans le moteur (`FRD` et la valeur `now` de la jauge), et la source dans le registre des sources.
3. Relancer les vérifications du réseau, puis noter ici la nouvelle date.

## La défense civile : ce que l'occupant convoite (à venir)

La raison de l'occupant dépend de la région et de la situation politique actuelle (décision de
l'auteur, 21 novembre 2026). Quand `data/pays/fr/convoitises.csv` existera, chaque ligne aura sa
date et sa date de révision : au moins une fois par an, et à chaque grand événement. Voir
[docs/defense-civile.md](docs/defense-civile.md).

## Les sources elles-mêmes

`labo sources verifier` (au moins une fois par mois) : liens morts, rétractations et corrections
(Crossref, qui intègre Retraction Watch). Il écrit un rapport dans `.tmp/sources-rapport.md` et ne
modifie rien. `labo doctor` avertit quand la date `revoir` d'une source est passée et compte les
sources sans point de vigilance.

Premier passage, 22 novembre 2026 : 143 adresses sur 177 répondent ; 6 pages introuvables (dont
`dirm-namo-peche`, ajoutée la veille d'après un résultat de recherche, sur laquelle s'appuie une
ligne validée de la Bretagne), 6 sites injoignables, 22 accès refusés aux programmes (à vérifier
à la main). Aucune rétractation sur l'unique DOI renseigné.
Le jour même, `dirm-namo-peche` est remplacée par `ifremer-sih-bzh-2023` (document téléchargé et
lu) ; la ligne de la pêche est réécrite et attend d'être revalidée par l'auteur.
