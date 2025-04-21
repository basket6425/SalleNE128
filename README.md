# 🏫 Salle de classe NE128

## 📌 Description générale

La salle **NE128** est une salle de classe interactive développée sous Unity dans le cadre d’un projet du cours "3292.2 Infographie Unity IL". Elle intègre plusieurs fonctionnalités immersives qui permettent à un joueur de :

- Interagir avec les **lampes** (allumer / éteindre)
- **Voir la lumière réagir visuellement** via les matériaux (émission dynamique)
- **S’asseoir** sur une chaise réalistement
- Accéder à une **zone de danse** avec musique et animations déclenchables

---

## 🛠️ Fonctionnalités implémentées

### 🪑 Meublage de la classe
- La salle est entièrement meublée : chaises, tables, lampes, etc.
- Tous les meubles sont dotés de colliders physiques pour empêcher le joueur de les traverser
- Le joueur peut se déplacer librement dans la salle tout en respectant les collisions

### 💡 Gestion de la lumière
- Interrupteur permettant d’allumer ou éteindre les lampes
- Les **“Spot Light”** s’activent/désactivent dynamiquement
- Les **matériaux des lampes changent** d’émission (noir/blanc) selon l’état (allumé/éteint)

### 🪑 Système d’interaction avec chaise
- Le joueur peut s’asseoir s’il est proche d’une chaise (`E`)
- Animation de position assise déclenchée automatiquement
- Le joueur revient à sa **position initiale** en se relevant
- Caméra toujours active, mouvements bloqués uniquement en entrée

### 💃 Zone de danse surprise
- Zone dédiée où le joueur peut activer le mode danse (`R`)
- Une fois activé :
  - Touche `1`, `2`, `3`, `4` : lance différentes animations de danse
  - Touche `R` : quitte le mode danse
- Une **musique** se déclenche automatiquement pendant le mode danse

---

## 🧭 Mode d’emploi (utilisateur)

| Action                        | Touche            | Condition                   |
|-----------------------------|------------------|-----------------------------|
| Allumer/éteindre les lampes  | `E`              | Proche de l’interrupteur    |
| S’asseoir sur une chaise     | `E`              | Proche d’une chaise         |
| Se relever                   | `E`              | En position assise          |
| Activer le mode danse        | `R`              | Dans la zone de danse       |
| Changer d’animation de danse | `1`, `2`, `3`     | En mode danse               |
| Quitter le mode danse        | `R`              | En mode danse               |

---

## 🧱 Structure du projet

- `LightSwitch.cs`  
  → Gère les lumières et l'émission des matériaux

- `ChairInteraction.cs`  
  → Gère l’assise, le retour à la position initiale et l’animation associée

- `DanceZone.cs`  
  → Gère l’entrée en zone de danse, la musique, et les animations dynamiques

- `InteractionUIManager.cs`  
  → Gère l’affichage des textes d’interaction à l’écran

---

## 📝 À noter
- Le système d'interaction est centralisé et peut être réutilisé facilement sur d'autres objets.
- Tous les comportements utilisent des composants Unity standards (`Animator`, `AudioSource`, `Collider` avec `IsTrigger`).
- Certains scripts utilisés sur les GameObject dans la scène ont besoin d'une référence pour le Player (personnage). Pour le bon fonctionnement de ses fonctionnalités, il suffit de chercher dans la scène le player et de glisser **PlayerArmature** comme référence dans les scripts qui ont besoin d'interaction avec le player.
- Les animations ont été trouvés sur "Mixamo".

## 👤 Auteur

Projet réalisé par Annen Julien et Berthoud Simon. Dans le cadre du projet Unity - Simulation de la salle de classe NE128
- Cours : 3292.2 Infographie Unity IL  
- Année : 2025