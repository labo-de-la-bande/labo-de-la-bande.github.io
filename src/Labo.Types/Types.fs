// Les formes des données du jeu. Les valeurs sont dans Generated/, produites depuis data/ par
// `labo generate` ; ce fichier-ci est écrit à la main.
namespace Labo.Data

type Source =
    { id: string
      titre: string
      url: string
      producteur: string
      genre: string
      methode: string
      limites: string
      /// l'identifiant d'un article scientifique (pour vérifier rétractations et corrections)
      doi: string
      /// quand la source a été vérifiée pour la dernière fois, et quand la revoir (AAAA-MM-JJ)
      verifieLe: string
      revoir: string
      /// ce qu'il faut surveiller : résultat discuté, répliqué ou non, lu seulement par son résumé…
      vigilance: string
      /// ce que la source vaut pour une société sans monnaie ni police : france (la France
      /// d'aujourd'hui, point de départ), mecanisme (mesuré ailleurs : le mécanisme peut valoir, pas
      /// le chiffre), precedent (un cas réel, avec son contexte), idee (rien de mesuré), technique
      /// (vaut dans toute société) ; vide = à classer
      transposition: string
      /// qui a classé : auteur, assistant ou un contributeur
      transpositionPar: string
      /// quand la source réunit plusieurs documents (sources-documents.csv) : titre, url
      documents: (string * string) list }

type Jauge =
    { id: string
      libelle: string
      ancre: string
      /// la jauge mesure le but (Liberté, Moyens libérés, Égalité, Principes) et n'entre pas dans le score
      horsScore: bool
      /// au-dessous, le modèle n'est pas viable (jugement) ; seulement pour les jauges vitales
      seuilVital: float option
      /// seuil « solide » qui pondère la légitimité : pays fermé ou entrouvert, pays ouvert, France
      solide: float option
      solideOuvert: float option
      solideFrance: float option
      aide: string }

/// La valeur d'une jauge pour un pays, aujourd'hui, avec sa date et son rythme de révision.
type ValeurPays =
    { jauge: string
      valeur: float option
      texte: string
      date: string
      revoir: string }

type GenreLevier =
    | Choix
    | OuiNon
    | Curseur
    /// des options qui règlent un curseur ou appliquent un préréglage nommé
    | Prereglage

type Levier =
    { id: string
      titre: string
      ancre: string
      genre: GenreLevier
      /// champ de l'état écrit par le levier : `c.<nom>` (un choix) ou `s.<nom>` (un curseur) ; vide pour un préréglage pur
      champ: string
      /// l'option que le moteur suppose quand le levier n'est pas touché ; pour un curseur, sa valeur
      defaut: string option
      min: float option
      max: float option
      pas: float option
      /// qui tranche : l'assemblée de la cellule (`cellule`), ou le conseil des délégués, entre
      /// cellules (`entre-cellules`) ou pour tout le pays (`pays`)
      palier: string
      /// qui a proposé ce palier : `auteur`, `assistant`, ou un contributeur
      palierPar: string }

type Ecriture =
    /// `s.supply=829` : un autre champ que l'option écrit
    | Champ of champ: string * valeur: string
    /// `@paliers` : un préréglage défini dans le moteur
    | Nomme of nom: string

type OptionLevier =
    { levier: string
      rang: int
      id: string
      libelle: string
      note: string
      /// la valeur écrite dans le champ du levier
      valeur: string
      ecritAussi: Ecriture list }

type Statut =
    | Sourcé
    | Hypothèse
    | Jugement
    /// connu de première main par quelqu'un qui l'a vécu ou connu sur place ; cite une source de
    /// type « témoignage » qui dit qui témoigne et à quel titre
    | Témoignage
    /// écrit sans source vérifiée : la source reste à trouver
    | DeMémoire
    /// recopié de l'ancien moteur, d'où il vient reste à documenter
    | ADocumenter

type Nature =
    | Contrainte
    | Egalite
    | Danger
    | Capacite
    | Cout
    | Concentration
    | Dependance
    | Dissuasion
    | Privation

/// `coord=plateforme|ia` ou `relais!=relais` ; `accueil=*` : n'importe quelle option.
type Atome =
    { levier: string
      egal: bool
      /// vide = n'importe quelle option (`*`)
      options: string list }

type Poids =
    | Plein
    /// `monnaie!=sans:0.5` : ce facteur quand la condition est vraie, 1 sinon
    | Si of condition: Atome list * facteur: float
    /// `@risque-gang` : un facteur calculé par le moteur
    | Facteur of nom: string

type Courbe = { nom: string; args: string list }

type Lien =
    { id: string
      jauge: string
      effet: float
      statut: Statut
      /// la lentille théorique dont relève le lien (data/lentilles.csv)
      lentille: string
      /// qui a choisi cette lentille : `auteur`, `assistant` (une proposition à vérifier), ou un contributeur
      lentillePar: string
      nature: Nature
      raison: string
      source: string option
      contreSource: string option
      /// toutes les conditions doivent être vraies ; vide = toujours
      quand: Atome list
      poids: Poids
      /// le lien dépend d'un curseur ou d'une valeur calculée : une fonction du moteur
      courbe: Courbe option }

/// Une lentille théorique : le cadre dont relève un lien ou un coefficient. Le joueur pourra en
/// changer ou en superposer (CHANTIERS.md).
type Lentille =
    { id: string
      nom: string
      penseurs: string
      description: string
      /// qui a proposé cette lentille : `auteur`, `assistant`, ou un contributeur
      proposePar: string }

/// Un curseur de l'état (`s.<id>`) : sa valeur par défaut dans le moteur, et dans l'état de départ.
type Curseur =
    { id: string
      defaut: float option
      depart: float option
      description: string }

/// Une attaque du stress test de la société sans police.
type Attaque =
    { id: string
      attaque: string
      /// tient, fissure, casse ou ouvert
      verdict: string
      verdictAvant: string option
      pourquoi: string
      /// la France passée au même stress test, avec sa police et ses prisons
      verdictFrance: string
      pourquoiFrance: string }

/// Une affirmation du « Vrai ou faux », vérifiée dans les documents d'origine.
type Question =
    { id: string
      affirmation: string
      juste: bool
      explication: string
      /// la référence telle qu'on la lit sous la réponse
      origine: string
      sources: string list
      statut: Statut }

/// Une fonction de la monnaie, et ce qu'elle devient sans monnaie.
type EpreuveMonnaie =
    { id: string
      libelle: string
      /// tient, fissure, casse ou ouvert
      verdict: string
      note: string }

/// Ce qu'une forme de monnaie change à une épreuve ; sans verdict, seule la note change.
type VerdictMonnaie =
    { epreuve: string
      verdict: string option
      note: string }

/// Une forme de monnaie (une option du levier `monnaie`), au-delà de son libellé et de sa note.
type Monnaie =
    { id: string
      court: string
      distance: string
      couts: string list
      verdicts: VerdictMonnaie list }

/// Un régime d'héritage (une option du levier `heritage`), au-delà de son libellé et de sa note.
type RegimeHeritage =
    { id: string
      description: string
      egalite: string
      /// pour chaque forme de monnaie, ce que le régime y devient
      selonMonnaie: (string * string) list }

type Maturite = { id: string; libelle: string; rang: int }

/// Un pari sur une solution en développement.
type Pari =
    { id: string
      categorie: string
      titre: string
      maturite: string
      /// années avant d'être prêt
      pretDans: int
      confort: float
      energie: float
      rendement: float
      besoin: float
      captation: float
      /// la ressource du test de fermeture qu'il couvre, et jusqu'où
      couvre: (string * string) option
      /// ne joue qu'avec une monnaie fondante ou plafonnée
      avecMonnaie: bool
      statut: Statut
      sources: string list
      description: string
      effet: string
      echec: string }

/// Une faiblesse du passage à l'échelle.
type Faiblesse =
    { id: string
      titre: string
      probleme: string
      fait: string
      statut: Statut
      sources: string list }

type Automatique =
    | MonnaiePlafonnee
    /// monnaie fondante ou plafonnée, avec un écart de revenus d'au moins 2
    | MonnaieAvecEcart
    | ProtocoleAdopte

type Parade =
    { faiblesse: string
      rang: int
      id: string
      libelle: string
      adoptee: bool
      captation: float
      automatique: Automatique option
      automatiqueTexte: string }

/// Un moyen de prévention du gang : il multiplie la probabilité du scénario.
type Prevention =
    { levier: string
      facteur: float
      statut: Statut
      sources: string list
      raison: string
      contre: string
      contreSource: string option }

/// Un coefficient du modèle : un nombre qui était écrit dans une formule.
type Coefficient =
    { id: string
      valeur: float
      statut: Statut
      lentille: string
      lentillePar: string
      sources: string list
      raison: string }

/// Une constante d'un pays : un fait, avec son unité et sa source.
type Constante =
    { id: string
      valeur: float
      unite: string
      statut: Statut
      sources: string list
      description: string }

/// Une ressource du test de fermeture, pour un pays.
type RessourcePays =
    { id: string
      nom: string
      /// couverture : manq, nv, part, imp ou ok
      metropole: string
      franceEntiere: string
      /// niveau d'ouverture à partir duquel elle est importée
      importeeDes: int option
      /// le levier de la table des ressources qui manquent qui la règle
      regleePar: string option
      pourquoi: string }

type OptionRessource =
    { levier: string
      option: string
      couverture: string
      importe: bool
      cout: string
      effet: string }

type Importation =
    { ouverture: int
      rang: int
      libelle: string
      valeur: float
      note: string }

type ValeurExportation =
    | Fixe of float
    /// calculée par le moteur
    | Calcul of nom: string

type Exportation =
    { id: string
      libelle: string
      parDefaut: bool
      valeur: ValeurExportation
      note: string }

// ---------- Le jeu (data/jeu/) ----------

/// Une tranche du jeu : un parcours de situations autour de quelques jauges.
type Tranche =
    { id: string
      rang: int
      titre: string
      sousTitre: string
      couleur: string
      embleme: string
      jauges: string list
      provenance: string }

type GenreSituation =
    /// des chiffres réels et sourcés, sans décision
    | Constat
    /// une décision : les options d'un levier
    | Dilemme
    /// plusieurs leviers oui-non à cocher (la prévention)
    | Prevention
    /// le bilan de la tranche
    | Bilan
    /// miser sur un pari parmi quelques-uns
    | Paris

type Situation =
    { id: string
      tranche: string
      rang: int
      genre: GenreSituation
      leviers: string list
      /// les paris proposés (genre Paris)
      paris: string list
      titre: string
      texte: string
      embleme: string
      /// quand la situation peut se présenter (mini-langage des liens) ; vide = toujours
      quand: Atome list
      provenance: string }

type Chiffre =
    { situation: string
      rang: int
      valeur: string
      legende: string
      sources: string list
      provenance: string }

type Position =
    | Pour
    | Contre
    | Reserve

/// Ce qu'un habitant dit d'une option.
type Voix =
    { situation: string
      rang: int
      habitant: string
      precision: string
      texte: string
      option: string
      position: Position
      provenance: string
      /// qui a lu la position dans le texte : `auteur`, `assistant`…
      positionPar: string }

/// Un membre de la cellule de départ. L'identifiant est son rôle ; son prénom est tiré à chaque
/// partie dans la banque du pays, selon son âge et son sexe (`nom` : le prénom par défaut).
type Habitant =
    { id: string
      nom: string
      age: int
      /// `f`, `m`, ou `x` (prénom tiré parmi tous)
      sexe: string
      portrait: string
      provenance: string
      /// `ici` : né·e dans le pays (le récit le fixe) ; `tirée` : le lieu de naissance est tiré
      /// selon la part de personnes nées à l'étranger à son âge
      naissance: string }

/// Un effet qui dure : des points sur une jauge pendant quelques révolutions.
type EffetTemps =
    { jauge: string
      points: float
      duree: int }

type Comparaison =
    | Inferieur
    | Superieur

/// Ce qui arrive sans qu'on l'ait décidé : déclenché par l'état de la société, ou par le hasard.
type Evenement =
    { id: string
      /// la tranche où il peut survenir ; aucune = toutes
      tranche: string option
      titre: string
      texte: string
      /// conditions sur les leviers (mini-langage des liens)
      quand: Atome list
      /// conditions sur les jauges : jauge, comparaison, seuil (entre 0 et 1)
      siJauge: (string * Comparaison * float) list
      /// chance de survenir à chaque révolution où les conditions sont réunies
      probabilite: float
      uneFois: bool
      effets: EffetTemps list
      reputation: (string * float) list
      statut: Statut
      sources: string list
      provenance: string }

type NatureReplique =
    /// un personnage de fiction (un habitant) parle
    | Dit
    /// une lentille : la paraphrase d'un argument, rattachée à une source ou à un lien du modèle
    | Paraphrase
    /// Labo rappelle ce que dit le modèle
    | Rappel
    /// ce que le joueur peut répondre
    | Joueur
    /// un habitant parle depuis un autre contexte (son passé, ou celui des siens : antecedents.csv),
    /// rattaché à une source comme une lentille, parce que les faits évoqués sont réels
    | Souvenir

type ActionReplique =
    /// le joueur écrit sa propre idée
    | Idee
    /// la scène se termine : place à la décision
    | Decider

type MomentScene =
    | Avant
    /// après la décision : la réaction à l'option choisie
    | Apres

/// Une réplique d'une scène : une conversation avant une décision, ou la réaction qui la suit.
/// Plusieurs répliques possibles au même moment (même rang à l'entrée, ou plusieurs suites qui ne
/// sont pas du joueur) : le jeu en tire une au sort, parmi celles dont la condition de confiance
/// est remplie.
type Replique =
    { situation: string
      id: string
      rang: int
      moment: MomentScene
      /// après la décision : l'option qui déclenche la réaction
      option: string option
      /// un habitant, une lentille, `labo` ou `joueur`
      locuteur: string
      nature: NatureReplique
      texte: string
      sources: string list
      /// le lien du modèle dont la réplique est la paraphrase ou le rappel
      lien: string option
      /// les répliques suivantes ; plusieurs répliques du joueur = un choix
      suite: string list
      action: ActionReplique option
      /// la réplique n'est possible que si la confiance d'un habitant passe un seuil
      siConfiance: (string * Comparaison * float) list
      /// ce qu'une réplique du joueur change à la confiance des habitants
      confiance: (string * float) list
      provenance: string }

/// L'humeur d'un habitant après une décision, tirée de ce qu'il avait dit.
type Humeur =
    /// l'option qu'il soutenait est choisie
    | Approuve
    /// l'option qu'il redoutait est choisie
    | Desapprouve
    /// l'option qu'il soutenait est écartée
    | Decu
    /// l'option qu'il redoutait est écartée
    | Soulage
    /// il était réservé sur l'option choisie
    | Dubitatif
    /// il n'avait rien dit
    | Neutre

/// Un geste d'un habitant pour une humeur : ce que font ceux qui ne parlent pas.
type Attitude =
    { habitant: string
      humeur: Humeur
      rang: int
      texte: string
      provenance: string }

/// Un prénom de la banque d'un pays : combien d'enfants l'ont reçu, par sexe et décennie de
/// naissance.
type Prenom =
    { /// `france` pour la banque nationale, sinon l'identifiant d'une région
      region: string
      sexe: string
      decennie: int
      prenom: string
      naissances: int }

/// Les personnes nées à l'étranger qui vivent dans le pays, par groupe de pays de naissance :
/// combien, et leur répartition par âge (0-17, 18-44, 45-64, 65 ans ou plus, en %).
type Origine =
    { id: string
      nom: string
      effectif: float
      ages: float list
      /// les pays du groupe (codes ISO) : leurs banques de prénoms servent à ce groupe
      pays: string list
      statut: Statut
      sources: string list }

/// Un prénom porté par les personnes d'un pays (data/prenoms/pays.csv), avec son poids dans
/// ce pays (pour mille), tous âges confondus.
type PrenomPays =
    { pays: string
      nomPays: string
      sexe: string
      prenom: string
      poids: float }

/// Un prénom déclaré par des joueurs nés dans un pays (data/prenoms/joueurs.csv) : des comptes
/// agrégés, jamais une personne. `usage` : `f` (donné aux filles), `m` (aux garçons), `fm` (aux
/// deux), `x` (le joueur ne sait pas).
type PrenomJoueur =
    { pays: string
      decennie: int
      usage: string
      prenom: string
      declarations: int
      /// validé par l'auteur (ou un contributeur) : seul un prénom validé sert au tirage
      valide: bool }

/// Une région d'un pays : où peut se trouver la cellule de départ.
type Region =
    { id: string
      nom: string
      outreMer: bool
      departements: string list }

/// Ce qu'est devenue une idée proposée par un joueur.
type StatutIdee =
    | Integree
    | AEtudier
    | Ecartee

/// Une idée de joueur (un ticket GitHub) et ce qu'elle est devenue dans le jeu.
type IdeeJoueur =
    { id: string
      ticket: int
      titre: string
      /// la signature choisie par la personne, « un joueur » par défaut
      par: string
      statut: StatutIdee
      /// l'option qui la porte dans le jeu, si elle est intégrée
      levier: string
      option: string
      reponse: string }

/// Ce qui compte pour un habitant : une jauge du modèle, son poids, et pourquoi.
/// Un profil d'habitant des autres cellules (le conseil des délégués) : sa part dans la population
/// adulte, et ce qui compte pour lui (les attachements de l'habitant qu'il désigne, ou les siens).
type Profil =
    { id: string
      libelle: string
      /// l'habitant de la cellule dont il reprend les attachements, ou rien : les siens
      habitant: string option
      /// sa part, relative aux autres profils
      part: float
      sources: string list
      raison: string
      provenance: string }

type Attachement =
    { /// un habitant de la cellule, ou un profil des autres cellules (data/jeu/profils.csv)
      habitant: string
      jauge: string
      poids: float
      raison: string
      provenance: string
      validePar: string }

/// Un type de partie : les réglages de départ qui la définissent, et ses enjeux.
/// Le point de départ d'une partie (la situation, les rôles des habitants) : le modèle, sans enjeu.
type TypePartie =
    { id: string
      titre: string
      description: string
      provenance: string }

/// Un défi, la couche de jeu par-dessus le modèle (data/jeu/defis.csv) : ce qu'il faut pour le
/// réussir. Sans défi, la partie observe : elle montre ce qui se passe, sans gagner ni perdre.
type Defi =
    { id: string
      titre: string
      description: string
      /// ce qui fait rater le défi : des familles ou des identifiants de data/jeu/abolitions.csv
      interdits: string list
      /// la société doit tenir debout (aucune jauge vitale sous son seuil)
      viable: bool
      /// le score doit dépasser celui de la France
      mieuxQueFrance: bool
      /// des jauges au-dessus ou au-dessous d'un seuil (entre 0 et 1)
      seuils: (string * Comparaison * float) list
      provenance: string }

/// Une chose que la société voulait abolir et qu'elle garde, quand sa condition est vraie.
type Abolition =
    { id: string
      famille: string
      /// cellule, entre-cellules ou pays
      palier: string
      libelle: string
      quand: Atome list
      /// un test nommé du moteur, pour ce que le mini-langage ne sait pas dire (un curseur)
      calcul: string option
      raison: string
      provenance: string }

/// Le rôle qu'une personne tient dans un type de partie, d'une révolution à une autre.
type Role =
    { typePartie: string
      habitant: string
      role: string
      depuis: int
      /// la dernière révolution où elle tient ce rôle (aucune : jusqu'à la fin)
      jusqua: int option
      titre: string
      description: string
      acces: string
      provenance: string }

/// Ce qu'une personne a été ou vécu avant la cellule : le contexte d'où elle peut parler.
type Antecedent =
    { habitant: string
      role: string
      texte: string
      provenance: string }
