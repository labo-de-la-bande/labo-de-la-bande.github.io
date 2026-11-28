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

## Ce qui est codé : le moteur, pas encore le jeu

`src/Labo.Jeu/Conseil.fs` calcule le vote ; `labo conseil [stratégie…]` montre, pour chaque dilemme
d'une façon de jouer, ce que l'assemblée puis le conseil auraient décidé. **La partie applique
toujours le choix du joueur** : le conseil ne décidera à sa place qu'après relecture.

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
- Puis : le conseil décide à la place du joueur ; le délégué peut s'écarter du mandat, et la
  confiance en tient compte ; la réunion montre le risque des délégués.
