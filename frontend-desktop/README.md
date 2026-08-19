# Cliniques Sainte Sylvie — Application de bureau

Application de bureau native Windows pour la gestion des Cliniques Sainte Sylvie, un établissement de santé basé à Yaoundé, Cameroun. Elle permet au personnel (accueil, infirmerie, médecins, caisse, administration) de gérer les patients, les rendez-vous, les consultations, l'hospitalisation, la facturation et le personnel depuis un poste Windows, sans passer par un navigateur.

## Description de l'application

L'application couvre le cœur du parcours administratif et clinique d'une clinique :

- Accueil et enregistrement des patients
- Prise de rendez-vous
- Suivi des consultations ambulatoires
- Gestion de l'hospitalisation (services hospitaliers, lits, admissions, sorties)
- Facturation et encaissement des paiements en espèces
- Gestion du personnel et des rôles
- Tableau de bord avec indicateurs clés et graphiques d'activité

Il s'agit d'une réécriture native (et non d'un simple emballage d'une page web) : l'interface, la navigation et les interactions sont entièrement construites avec les technologies natives de Windows, tout en s'appuyant sur la même API centrale que le reste du système d'information de la clinique.

## Architecture

### Vue d'ensemble

```
┌────────────────────────────┐        HTTPS / JSON        ┌───────────────────────────┐        ┌─────────────┐
│  Application de bureau      │  ─────────────────────────▶ │   API REST (backend)      │ ──────▶│  MySQL       │
│  (WPF, .NET, ce dépôt)      │  ◀───────────────────────── │   Laravel                 │ ◀──────│  `clinique`  │
└────────────────────────────┘   Jeton d'accès (Bearer)     └───────────────────────────┘        └─────────────┘
```

L'application ne contient aucune logique métier critique ni accès direct à la base de données : elle consomme exclusivement l'API REST du backend Laravel via des appels HTTP authentifiés. Toute règle de gestion (validation, calculs de facture, contrôle des droits, etc.) est appliquée côté serveur ; l'application de bureau se limite à la présentation et à la saisie.

### Architecture interne de l'application

- **Modèle** : MVVM (Model-View-ViewModel), avec `CommunityToolkit.Mvvm` pour la génération des propriétés observables (`[ObservableProperty]`) et des commandes (`[RelayCommand]`).
- **Composition/DI** : un hôte générique .NET (`Microsoft.Extensions.Hosting`) sert de racine de composition ; chaque module (Patients, Rendez-vous, Facturation, etc.) enregistre ses propres dépendances dans un fichier partiel dédié (`App.{Module}.cs`), plutôt que dans un unique fichier central.
- **Navigation** : deux services distincts, séparant clairement deux types d'écrans :
  - `INavigationService` — bascule le contenu de la fenêtre principale entre les pages de type liste/tableau de bord (implicitement liées à leur vue via des `DataTemplate` dans `App.xaml`).
  - `IDialogService` — ouvre les formulaires de création/modification et les fenêtres de détail comme des fenêtres modales indépendantes, chacune associée à son `ViewModel` via `DialogService.Register<TViewModel, TWindow>()`.
- **Listes paginées** : une classe de base commune (`PagedListViewModelBase<TItem>`) factorise la recherche avec anti-rebond (400 ms), la pagination et le chargement, réutilisée par tous les écrans de liste consommant les endpoints paginés du backend.
- **Composants réutilisables** : un contrôle de recherche/sélection de patient (`PatientPickerControl`) est partagé par tous les formulaires ayant besoin de rattacher un patient (rendez-vous, consultations, facturation, admissions).
- **Authentification** : le jeton d'accès est chiffré au repos via DPAPI (`DataProtectionScope.CurrentUser`) et stocké dans le profil Windows de l'utilisateur (`%LOCALAPPDATA%`), plutôt qu'en clair.

### Structure du projet

```
CliniquesSainteSylvie.Desktop/
  App.xaml(.cs), App.{Module}.cs   Racine de composition + enregistrement DI par module
  Models/                          Objets de transfert (DTO) reflétant les réponses de l'API
  Services/Api/                    Un client par ressource (PatientsApi, AdmissionsApi, ...)
  Services/Auth/                   Session, stockage sécurisé du jeton, en-tête d'autorisation
  Services/Navigation/             INavigationService
  Services/Dialogs/                IDialogService
  ViewModels/                      Un sous-dossier par module fonctionnel
  Views/                           Pages (UserControl) et fenêtres modales (Window), 1:1 avec les ViewModels
  Converters/, Controls/, Resources/  Éléments d'interface partagés (thème, badges de statut, contrôles)
```

## Backend (API)

Le backend est une API REST développée avec **Laravel 13**, partagée par l'ensemble des clients du système d'information (application de bureau comprise).

- **Base de données** : MySQL, base `clinique`.
- **Authentification** : Laravel Sanctum. L'application de bureau ne dispose pas d'un navigateur ni d'un système de cookies : elle s'authentifie via un jeton d'accès personnel (Bearer token), obtenu par un point d'entrée dédié (`POST /api/desktop/login`, limité en fréquence) et révoqué à la déconnexion (`POST /api/desktop/logout`). Ce jeton est ensuite transmis dans l'en-tête `Authorization` de chaque requête.
- **Autorisations** : gestion fine des rôles et permissions via `spatie/laravel-permission`. Neuf rôles sont définis : `super-admin`, `manager`, `doctor`, `nurse`, `receptionist`, `cashier`, `pharmacist`, `lab-technician`, `imaging-technician`. Les permissions suivent un modèle par domaine fonctionnel (ex. `patients.view`, `patients.manage`, `admissions.manage`, `wards.manage`) plutôt qu'une permission par action.
- **Modules exposés par l'API** (consommés en totalité ou en partie par l'application de bureau) : patients, rendez-vous, consultations, prestations/tarifs, factures et paiements, personnel/utilisateurs, tableau de bord (indicateurs + séries mensuelles), services hospitaliers et lits, admissions et notes de suivi, laboratoire, imagerie, pharmacie, prescriptions, suivi de maternité, rapports exportables (CSV/PDF), génération de factures en PDF.
- **Règle de non-suppression** : les dossiers cliniques et de facturation ne sont jamais supprimés physiquement. Les enregistrements sensibles (admissions, commandes de laboratoire/imagerie, prescriptions) sont clôturés par un changement de statut (sortie, annulation) et les catalogues (services hospitaliers, tarifs, médicaments) sont désactivés (`is_active`) plutôt que supprimés.
- **Fuseau horaire** : `Africa/Douala`, pour que les horodatages (rendez-vous, consultations, admissions) correspondent à l'heure locale de la clinique.

## Fonctionnalités

- **Connexion** — authentification par identifiant/mot de passe, option « rester connecté », récupération de mot de passe (renvoi vers la procédure du système).
- **Tableau de bord** — indicateurs clés (patients, rendez-vous du jour/à venir, recettes, factures impayées, occupation des lits, hospitalisations actives, analyses en attente, stocks bas) et graphiques d'activité sur douze mois (patients, recettes, rendez-vous par statut, occupation des lits par service, hospitalisations/accouchements, analyses/imagerie, stocks de médicaments).
- **Patients** — liste avec recherche, création, modification, fiche détaillée (rendez-vous, consultations et factures liés).
- **Rendez-vous** — liste avec recherche et prise de rendez-vous (patient, médecin, date/heure, motif).
- **Consultations** — liste avec recherche et enregistrement d'une consultation (constantes vitales, notes, diagnostic).
- **Prestations** — catalogue des actes et tarifs, création et modification.
- **Hospitalisation** :
  - *Services & lits* — liste des services hospitaliers avec taux d'occupation, création/modification d'un service, désactivation, gestion des lits (ajout, changement de statut disponible/occupé/maintenance/hors service).
  - *Admissions* — liste des hospitalisations, admission d'un patient (patient, lit disponible, médecin admettant, motif, diagnostic), fiche de suivi avec notes de suivi et sortie du patient (résumé de sortie, libération automatique du lit).
- **Facturation** — liste des factures, création avec lignes d'articles dynamiques calculées automatiquement, détail de facture, enregistrement de paiement, téléchargement de la facture en PDF.
- **Personnel** — liste du personnel, création/modification, activation/désactivation de compte, suppression, avec protection empêchant un administrateur d'agir sur son propre compte.
- **Profil** — consultation et modification de ses informations, changement de mot de passe.

## Technologies utilisées

**Application de bureau**

- .NET 10 / WPF (interface native Windows, XAML)
- C# — MVVM avec `CommunityToolkit.Mvvm`
- `Microsoft.Extensions.Hosting` / `Microsoft.Extensions.Http` — hôte générique, injection de dépendances, `IHttpClientFactory`
- `System.Net.Http.Json` — sérialisation JSON des échanges avec l'API
- `System.Security.Cryptography.ProtectedData` (DPAPI) — chiffrement du jeton d'authentification au repos
- `LiveChartsCore.SkiaSharpView.WPF` — graphiques du tableau de bord

**Backend**

- Laravel 13 (API REST)
- Laravel Sanctum — authentification par session (clients web) et par jeton d'accès personnel (clients natifs)
- `spatie/laravel-permission` — rôles et permissions
- `barryvdh/laravel-dompdf` — génération de documents PDF (factures, rapports)
- MySQL — base de données `clinique`

## Sécurité

- **Authentification par jeton, sans session ni cookie** : l'application native n'a pas de magasin de cookies ; elle utilise un jeton d'accès personnel Sanctum transmis via l'en-tête `Authorization: Bearer`, indépendant du mécanisme de session utilisé par les clients web.
- **Jeton chiffré au repos** : le jeton persistant (option « rester connecté ») est chiffré via l'API Windows DPAPI, liée au compte Windows de l'utilisateur (`DataProtectionScope.CurrentUser`) — il n'est pas exploitable hors de la session Windows de l'utilisateur, y compris par un autre compte sur le même poste.
- **Connexion limitée en fréquence** : le point d'entrée de connexion (`/api/desktop/login`) est protégé par une limitation de débit (`throttle`) côté serveur, contre les tentatives de force brute.
- **Validation systématique côté serveur** : indépendamment des contrôles de saisie côté client, chaque requête est revalidée par le backend (règles de validation Laravel) — l'application de bureau ne peut pas contourner les règles métier.
- **Autorisations vérifiées côté serveur** : chaque action sensible (modification, suppression, désactivation) est protégée par une permission vérifiée sur l'API, pas seulement masquée dans l'interface ; un écran ou un bouton caché côté client ne constitue jamais la seule protection.
- **Auto-déconnexion sur jeton expiré/révoqué** : une réponse 401 de l'API entraîne la purge du jeton local et le retour à l'écran de connexion.
- **Aucune suppression physique des données cliniques** : voir la règle de non-suppression décrite dans la section Backend — limite l'impact d'une erreur de manipulation ou d'un accès compromis sur l'intégrité de l'historique médical.
- **Compte administrateur protégé contre l'auto-verrouillage** : un administrateur ne peut ni désactiver ni supprimer son propre compte.
- Le mot de passe de démonstration fourni avec les données d'essai (`admin@cliniquess.cm` / `password`) doit être changé avant tout déploiement réel.

## Démarrage (développement local)

Prérequis : backend Laravel démarré (`php artisan serve --port=8010`) et base de données `clinique` migrée/alimentée.

```powershell
cd CliniquesSainteSylvie.Desktop
dotnet build
dotnet run
```

L'adresse de l'API est définie dans `appsettings.json` (`Api:BaseUrl`, `http://localhost:8010/api/` en développement) et peut être surchargée pour un environnement de production via `appsettings.Production.json`.
