# Le conseil des délégués

Document de travail, ouvert le 28 novembre 2026. Il sépare ce que l'auteur a décidé, ce qui est
codé, et ce que l'assistant propose (à contester).

## Décisions de l'auteur (28 novembre 2026)

- Les conversations de la partie sont des **réunions** : la cellule débat en assemblée, vote un
  mandat et le confie à son délégué, qui le porte au **conseil** du palier du dessus. On combine
  les deux échelles : ce qui regarde la cellule seule se décide dans l'assemblée.
- **Le joueur est un septième habitant**, qui choisit son prénom. Il est **délégué, tiré au sort**,
  et aura d'autres rôles au fil de la partie.
- **Chaque levier a un palier** qui dit qui tranche (colonne `palier` de `data/leviers.csv`) :
  `cellule`, `entre-cellules` ou `pays`. Le classement actuel est une proposition de l'assistant
  (`palier_par = assistant`), à corriger.
- **Les autres cellules votent avec leurs propres habitants**, comme la tienne.
- **Les paliers du modèle** : cellule (50 personnes), puis des conseils de `del` unités (30), jusqu'au
  sommet.

## Ce qui est codé

`src/Labo.Jeu/Conseil.fs` calcule le vote. **Dans la partie, le vote décide** (décision de l'auteur,
28 novembre 2026 : « laisser le conseil décider à la place du joueur ») :

- pour un **dilemme à un levier**, le choix du joueur est **son vote** (le bouton dit « Voter ») ;
  l'assemblée, puis les conseils jusqu'au palier du levier, décident, et c'est leur décision qui
  s'applique (`Journal.deciderEnConseil`). Le journal d'actions garde le vote du joueur ; le code de
  partie rejoue les mêmes votes. Après le vote, la carte montre ton vote, l'assemblée, le mandat, ce
  qu'a décidé chaque conseil, puis la décision ;
- les préventions, les paris et les dilemmes à plusieurs leviers restent décidés par le joueur
  (proposition de l'assistant : il n'y a pas encore de règle pour voter un ensemble de choix) ;
- le modèle, lui, se joue sans vote : `labo explorer` et `labo sensibilite` appliquent le choix de
  chaque stratégie ; `labo conseil [stratégie…]` montre, à côté, ce que le vote aurait décidé ;
- un conseil de Labo n'est « suivi » que si le joueur l'a voté **et** que le vote l'a décidé : Labo
  ne reconnaît sa part que dans ce qui s'est appliqué.

Règles proposées par l'assistant, à contester :

- **chacun vote pour l'option dont les effets lui conviennent le mieux**, d'après le modèle : les
  jauges que l'option fait bouger, pondérées par ce qui compte pour lui (`data/jeu/attachements.csv`) ;
  s'il hésite entre deux options aussi bonnes, il s'abstient ;
- **une autre cellule a six membres, tirés selon leur part dans la population adulte** parmi huit
  profils (`data/jeu/profils.csv`, d'après l'Insee) : retraités 28, jeunes 10, cadres 13, professions
  intermédiaires 14, employés 14, ouvriers 10, artisans et commerçants 4, agriculteurs 1. Cinq
  reprennent les attachements d'un habitant (les retraités ceux de Jeanne, les professions
  intermédiaires ceux d'Inès…) ; les cadres, les employés et les ouvriers ont les leurs, proposés
  par l'assistant (`attachements.csv`), à valider ;
- **plus haut**, on n'énumère pas les millions de cellules : à chaque palier, 300 unités tirées donnent
  la distribution de leurs mandats, et le palier du dessus tire dans cette distribution ;
- **la majorité relative décide ; à égalité, ou si personne ne vote, un tirage au sort** parmi les
  options en tête (décision de l'auteur, 28 novembre) ;
- une même partie donne les mêmes votes (la graine de la partie).

## Ce que montre `labo conseil` (28 novembre 2026)

- Avec le chemin le plus fidèle, le vote aurait décidé autrement **une fois sur 24** (les dettes des
  ménages : l'assemblée vote « les dettes restent dues », contre le joueur) ; avec la première
  option partout, **12 fois sur 24** ; avec les autres façons de jouer, 4 ou 5 fois.
- **Beaucoup d'habitants hésitent.** Chaque profil ne tient qu'à trois jauges ; une question qui ne
  les touche pas le laisse indifférent. Les questions de société (l'accueil, les contrôles, le
  meurtre de sang-froid) sont alors tranchées par les seuls profils qui tiennent à l'égalité, à la
  liberté ou aux principes (l'adolescent, l'infirmière, la garde) ; ceux qui tiennent aux ressources,
  à la nourriture ou aux échanges (l'aînée, le boulanger, l'agriculteur) ne votent que sur les
  questions matérielles. **Ce sont les attachements, proposés par l'assistant et pas encore validés,
  qui décident des votes.**
- ~~Quand toute une cellule hésite, l'option en vigueur l'emporte~~ (le statu quo) : remplacé par un
  tirage au sort (décision de l'auteur). Avec le chemin le plus fidèle, le vote décide maintenant
  autrement deux fois sur 24 (les engrais, où personne n'est touché, se tirent au sort).
- **Les cellules se ressemblent** : six profils fixes, des votes sans nuance ; les conseils tendent à
  l'unanimité (« Ouvert » au commerce, par exemple).

## À décider

- ~~Relire les attachements~~ : **décision de l'auteur (28 novembre)**, ils restent tels quels, trois
  par habitant, avec la coupure entre ceux qui tiennent au matériel et ceux qui tiennent au social ;
  l'indifférence est réelle (on ne vote pas sur ce qui ne nous touche pas). Validés par l'auteur
  (colonne `valide_par`).
- **Décisions de l'auteur (28 novembre)** : qui n'est pas touché par une question **s'abstient** ;
  une égalité se règle **par tirage au sort**, comme le tirage des délégués.
- ~~Plus de variété dans les autres cellules~~ : **décision de l'auteur (28 novembre), ajouter des
  profils** pour les groupes que les six habitants ne couvraient pas (ouvriers, employés, cadres).
  Fait ; les parts viennent de l'Insee (`insee-emploi-2024`, `insee-ages-2025`), les attachements des
  trois nouveaux profils sont des propositions : le pouvoir d'achat d'abord pour les ouvriers et
  les employés (`lobsoco-cevipof-2025`), le climat rangé sous Ressources pour les cadres
  (`sdes-opinions-2025`, un rapprochement à contester) ; aucune enquête trouvée sur la sécurité par
  catégorie. Avec le chemin le plus fidèle, le vote décide autrement trois fois sur 24.
- ~~Le conseil décide à la place du joueur~~ : fait (28 novembre). Premier effet visible : en
  suivant Labo partout, l'exil pour le meurtre de sang-froid (`secu.froid`) est battu au conseil des
  cellules voisines, qui vote « accepter le risque » ; la société ne garde plus l'exil par ce chemin.
- ~~Revenir sur une décision~~ : **décision de l'auteur (28 novembre)**, on ne revient plus sur
  aucune décision, votée ou non : ça casse la temporalité. En solo, le joueur pourra plus tard
  sauvegarder. Retiré du jeu (l'action, la liste « Revenir dessus », la carte du revirement et ses
  deux coefficients).
- **Le militantisme** (idée de l'auteur, 28 novembre) : codé, voir plus bas.
- Puis : le délégué peut s'écarter du mandat, et la confiance en tient compte ; la réunion montre
  le risque des délégués.

## Le militantisme (28 novembre 2026)

**Décisions de l'auteur** : le militantisme **mobilise et convainc** ; il coûte **du temps et de la
confiance** ; on milite **avant un vote et en campagne longue** ; **d'autres militent aussi**.

Règles proposées par l'assistant, à contester (`src/Labo.Jeu/Conseil.fs`, coefficients
`militantisme-*`) :

- **avant un vote** qui monte au conseil, le joueur visite 3 cellules voisines sur les 29
  (`militantisme-cellules`, jugement : une personne seule ne visite pas tout le conseil). Ceux qui
  s'abstiennent votent pour son option avec une probabilité de 8,7 % (`gerber-green2000` : le
  porte-à-porte en personne fait monter la participation d'environ 8,7 points) ; ceux qui votent
  autrement changent d'avis avec 2 % (`kalla-broockman2018` : nul dans les élections générales,
  réel dans les votes sur une question, ampleur non relue ; hypothèse) ;
- **en campagne**, une révolution pour une cause (une jauge) : chez les 3 cellules visitées, une
  personne sur dix adopte la cause (`broockman-kalla2016`), qui compte alors pour elle avec le plus
  petit poids d'attachement. Sur les 29 voisines, cela fait environ 1 % de convaincus par révolution ;
- **d'autres militent** : dans chaque cellule, partout, 24 % de ceux qui votent militent dans leur
  cellule pour ce qu'ils votent (`rs-france-benevole2024` : la part des bénévoles, presque la même à
  tout âge ; l'idée que les retraités militent plus ne tient plus) ; chaque campagne du joueur en
  appelle une autre, pour une cause tirée au sort ;
- **avec d'autres habitants** (décision de l'auteur, 28 novembre : on milite avec d'autres
  habitants de la cellule) : viennent ceux qui votent pour l'option et font confiance au joueur
  (confiance positive ou nulle) ; pour une campagne, ceux qui tiennent à la cause et lui font
  confiance (proposition de l'assistant). Chaque militant visite 3 voisines de plus. Les campagnes
  des autres ont la même force que celle du joueur ;
- **le temps** : une action militante par révolution (`militantisme-par-revolution`). Le nombre de
  décisions par révolution, lui, n'est pas limité (100), d'où ce budget à part ;
- **la confiance** : militer pour une option coûte 0,5 de confiance auprès de chaque habitant de ta
  cellule qui vote autrement, 0,25 auprès de qui s'abstient ; une campagne coûte 0,25 auprès de qui
  ne tient pas à la cause ;
- le militantisme ne touche que les voisines (le premier conseil) ; il monte plus haut par leurs
  mandats. Le militantisme des autres joue partout, mais pas dans l'assemblée de ta cellule, qui
  est la réunion du jeu.

**Ce que montre `labo conseil`** : en militant avant chacun des 20 votes qui montent au conseil, avec
trois façons de jouer, le joueur gagne 1 à 5 voix et fait parfois basculer jusqu'à 3 cellules, mais
**ne change jamais la décision**, même avec d'autres habitants (jusqu'à 12 voisines visitées). Deux
raisons de fond :

- **quand le joueur vote à contre-courant de sa cellule, personne ne vient avec lui** : ce sont
  justement les votes qu'il perd ;
- **la plupart des leviers se décident au palier du pays** : même retourné en entier, le premier
  conseil ne pèse qu'une voix sur `del` au palier du dessus, et ainsi jusqu'au sommet. Militer chez
  les voisines ne peut changer que les décisions `entre-cellules`. Pour peser sur le pays, il
  faudrait que le militantisme se propage (des militants qui en entraînent d'autres, un mouvement).

À décider :

- ~~si un militant seul doit pouvoir changer un vote~~ : décision de l'auteur, on milite avec
  d'autres habitants (fait) ; reste à décider si le militantisme se propage au-delà des voisines ;
- ce que valent les campagnes à la longue : elles ne s'effacent pas aujourd'hui, alors qu'une
  persuasion précoce s'efface avant le vote (`kalla-broockman2018`) ;
- les campagnes des autres : une cause tirée au sort est une proposition, faute de mieux.
