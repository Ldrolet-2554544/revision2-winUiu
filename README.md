## Critères d'évaluation
1. Analyse et préparation correctes du projet de développement de l’application (SS.1, SS.2, SS.3) 15 %
2. Programmation rigoureuse de l’interface et de la logique applicative selon les normes et spécifications (SS.1, SS.4, SS.5) 55 %
3. Contrôle rigoureux de la qualité de l’application (SS.6) 15 %
4. Déploiement et production d’une documentation de qualité respectueuse des normes du cours et respect des règles d’orthographe et de grammaire dans l’interface (SS.2, SS.7, SS.8) 15 %

## Diagrammes 
Relations
- Plusieurs enfants peuvent visiter une maison et une maison est visitée par plusieurs enfants.
- Une maison propose plusieurs bonbons, un bonbon est proposé par une seule maison.

### Diagramme Entité Relation
```mermaid
erDiagram
    ENFANT }o--o{ MAISON : "visiter (DateVisite)"
    MAISON ||--o{ BONBON : "propose"

    ENFANT {
        int Id PK
        string Nom
    }

    MAISON {
        int Id PK
        string Adresse
        string CodePostal
        string Ville
        bool EstSignalee
    }

    BONBON {
        int Id PK
        string Nom
        int Quantite
        CategorieBonbon Categorie
    }
```

### Diagramme Relationnel
```mermaid
erDiagram

    ENFANT {
        int Id PK
        string Nom
    }

    MAISON {
        int Id PK
        string Adresse
        string CodePostal
        string Ville
        bool EstSignalee
    }

    VISITE {
        int EnfantId PK, FK
        int MaisonId PK, FK
        DateTime DateVisite PK
    }

    BONBON {
        int Id PK
        string Nom
        int Quantite
        CategorieBonbon Categorie
        int MaisonId FK
    }
```

### Diagramme du contexte de base de données

<img alt="Diagramme db context" src="DiagrammeDbContext.png" />

## Exigences de l'application
- L'application doit permettre l'affichage, l'ajout, la modification et la suppression d'une maison. Il y'a des bouts de code présents, vous devez les compléter afin de les faire fonctionner. La modification se fait dans la page ModifierMaisonPage (fournie) et la suppression doit être confirmée.
- Le filtre des maisons par statut (toutes, signalées, non signalées) doit fonctionner.
- Cocher ou décocher la case « Signaler » d'une maison doit être enregistré dans la base de données.
- L'application doit vérifier que l'adresse d'une maison est composée de 5 à 100 caractères
- L'application doit vérifier que le code postal respecte le format québécois (ex: H2X 1Y7) en utilisant une regex.
- L'application doit vérifier que la ville est composée de 2 à 50 caractères
- L'application doit vérifier que le nom d'un bonbon est composé de 3 à 50 caractères et ne contient pas les caractères spéciaux suivants : {}<>[]#*@
- L'application doit vérifier que la quantité de bonbons est entre 1 et 500
- On doit pouvoir voir les maisons visitées par les enfants.
- On doit pouvoir naviguer d'une maison vers une page contenant des détails sur les bonbons. On doit également pouvoir ajouter, modifier et supprimer des bonbons (Instructions plus bas)
- L'interface doit respecter les règles de conception et d'accessibilité vues en classe.

## Instructions
Après chaque question, créer un archivage descriptif (commit) qui contient uniquement la réponse à cette question.

### Base de données
- **Q1.** Ajouter la relation entre Maison et Bonbon selon le diagramme entité-relation, et la configurer avec Fluent API dans OnModelCreating : supprimer une maison doit aussi supprimer ses bonbon. Mettre à jour la base de données, la nouvelle relation doit apparaître.

### Seeding 
- **Q2.** Ajouter le seeding de bonbons pour créer au moins 11 bonbons répartis sur 4 maisons différentes. Assurer une variété de catégories.

### Logique applicative et interface
#### a) Maisons et visites
- **Q3.** Visites : compléter GetMaisonsVisiteesParEnfant du DataProvider pour afficher les maisons visitées par l'enfant sélectionné.
- **Q4.** Validations des maisons : Ajouter les validations des champs du formulaire d'ajout/modification d'une maison et afficher les messages d'erreurs.
- **Q5.** Ajout d'une maison : l'ajout ne doit se faire que si les valeurs sont valides, et le formulaire doit être vidé après l'ajout.
- **Q6.** Compléter la modification d'une maison.
- **Q7.** Compléter la suppression d'une maison, avec une confirmation.
- **Q8.** Filtrer les maisons par statut (toutes, signalées, non signalées).
- **Q9.** Cocher ou décocher la case « Signaler » d'une maison doit être enregistré dans la base de données.

#### b) Bonbons
- **Q10.** Page de gestion des bonbons d'une maison :
  - Créer une nouvelle page BonbonsMaisonPage qui affiche tous les bonbons d'une maison sélectionnée
  - Afficher : Nom du bonbon, Quantité, Catégorie
  - Permettre la navigation vers cette page depuis la carte d'une maison
- **Q11.** Calcul de la quantité totale de bonbons par maison :
  - Sur la page des maisons, afficher sur chaque carte de maison le nombre total de bonbon qu'elle possède.
- **Q12.** Suppression de bonbon :
  - Permettre la suppression d'un bonbon depuis la page des bonbons
  - Le bonbon doit disparaître de l'interface et de la base de données
  - La quantité totale de la maison doit se mettre à jour automatiquement
- **Q13.** Ajout et Modification de bonbon :
  - Ajouter les fonctionnalités d'ajout et de modification de bonbons dans une page séparée contenant le formulaire. En modification, le formulaire travaille sur une copie du bonbon : Annuler ne modifie rien.
  - Inclure : Nom, Quantité et Catégorie (ComboBox avec l'enum)
  - Sauvegarder dans la base de données
- **Q14.** Validations des bonbons :
  - Implémenter les validations du nom et de la quantité d'un bonbon spécifiés dans les exigences.
  - Afficher des messages d'erreur clairs sous chaque champ. L'enregistrement ne doit se faire que si les valeurs sont valides.

### Tests
- **Q15.** Test unitaire :
  - Vérifier que le calcul de la quantité totale de bonbons d'une maison est correct.
  - Ajoutez des tests pour au moin un ajout, une modification et une suppression.
  - Les tests sont des tests xUnit, dans le projet HalloWinUI.Tests (la méthode CreerContexte est fournie).

### Documentation
- **Q16.** Documenter adéquatement toutes les méthodes qui touchent :
  - Le calcul de la quantité totale de bonbons d'une maison
  - L'ajout, la modification et la suppression de bonbons
