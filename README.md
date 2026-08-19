# Cliniques Sainte Sylvie — Application web

Application web de gestion pour les Cliniques Sainte Sylvie, un établissement de santé basé à Yaoundé, Cameroun. Elle permet au personnel de l'établissement (accueil, infirmerie, médecins, laboratoire, imagerie, pharmacie, caisse, direction) de gérer l'ensemble du parcours patient — de la prise de rendez-vous à la facturation — depuis un simple navigateur, sur ordinateur comme sur mobile.

## Description de l'application

L'application couvre l'ensemble du système d'information de la clinique :

- Dossiers patients et parcours de soins ambulatoires et hospitaliers
- Rendez-vous et consultations
- Hospitalisation (services, lits, admissions, sorties)
- Suivi de maternité (visites prénatales, accouchements, nouveau-nés)
- Laboratoire et imagerie médicale
- Pharmacie et prescriptions
- Facturation, encaissement et export de documents (factures, rapports)
- Gestion du personnel, des rôles et des accès
- Tableau de bord et rapports d'activité

C'est une application web monopage (SPA), interrogeant en continu une API centrale plutôt que de recharger des pages complètes, avec une interface entièrement bilingue français/anglais.

## Architecture

### Vue d'ensemble

```
┌─────────────────────────────┐   Cookie de session   ┌───────────────────────────┐        ┌─────────────┐
│  Navigateur                  │  ────────────────────▶ │   API REST (backend)      │ ──────▶│  MySQL       │
│  Application web (ce dépôt)  │  ◀──────────────────── │   Laravel                 │ ◀──────│  `clinique`  │
└─────────────────────────────┘   (Sanctum, même site)  └───────────────────────────┘        └─────────────┘
```

L'application ne contient aucune règle métier critique côté client : elle affiche et collecte des données, mais toute validation, tout calcul (facturation, occupation des lits, stocks, etc.) et tout contrôle d'accès est appliqué par l'API. En développement, le serveur de développement Vite fait office de proxy vers l'API (`/api`, `/sanctum`), de sorte que le navigateur perçoive le frontend et le backend comme une seule et même origine — condition nécessaire au fonctionnement de l'authentification par cookie de session sans complexité liée au CORS.

### Structure du projet

```
src/
  pages/            Un dossier par module fonctionnel (patients, appointments, billing, wards, ...)
  components/        Composants d'interface partagés (Modal, Button, Field, PatientPicker, ...)
  context/            Contexte d'authentification (session, permissions)
  lib/                Client HTTP (axios), formatage (devise, dates)
  i18n/locales/       Dictionnaires de traduction français (par défaut) et anglais
  assets/             Illustrations et ressources graphiques de la marque
android/              Projet Capacitor packageant le build web en application Android native
```

- **Routage** : `react-router-dom`, avec des routes protégées par permission (`ProtectedRoute`), redirigeant vers l'écran de connexion si l'utilisateur n'est pas authentifié ou n'a pas le droit requis.
- **État serveur** : l'ensemble des données provenant de l'API transite par `@tanstack/react-query` (mise en cache, invalidation après mutation, états de chargement) — aucun appel réseau manuel géré à la main.
- **Formulaires** : `react-hook-form` couplé à des schémas de validation `zod`.
- **Interface** : composants Tailwind CSS partagés dans `components/ui.jsx`, réutilisés sur l'ensemble des écrans pour garantir une apparence cohérente.
- **Application Android** : le même build de production est empaqueté via Capacitor (`android/`) en application Android native, sans logique spécifique à la plateforme — seule une WebView charge l'application déployée.

## Fonctionnalités

- **Connexion / authentification** — connexion, option « rester connecté », récupération de mot de passe par e-mail.
- **Tableau de bord** — indicateurs clés d'activité et graphiques (patients, rendez-vous, recettes, occupation des lits, hospitalisations/accouchements, analyses/imagerie en attente, stocks de médicaments), sur une fenêtre glissante de douze mois.
- **Patients** — liste, recherche, création, modification, fiche détaillée, photo de profil.
- **Rendez-vous** — planification, suivi par statut.
- **Consultations** — enregistrement des consultations ambulatoires (constantes, diagnostic, prescription).
- **Hospitalisation** — services hospitaliers et gestion des lits, admissions, notes de suivi, sortie du patient.
- **Maternité** — suivi des visites prénatales et des accouchements, avec fiches de nouveau-nés.
- **Laboratoire** — catalogue des analyses, prise en charge des demandes, prélèvement, saisie des résultats.
- **Imagerie** — catalogue des examens, demandes, comptes rendus avec pièces jointes.
- **Pharmacie** — catalogue des médicaments, suivi des stocks, mouvements de stock tracés.
- **Prescriptions** — délivrance liée à la pharmacie, avec dispensation partielle ou totale.
- **Prestations** — catalogue des actes et tarifs.
- **Facturation** — factures et lignes d'articles, encaissement des paiements, téléchargement de factures au format PDF.
- **Personnel** — gestion des comptes, rôles, activation/désactivation, photo de profil.
- **Rapports** — recettes, patients, rendez-vous, activité clinique, inventaire, chacun filtrable par période, avec export CSV et PDF.
- **Profil** — modification de ses informations et de son mot de passe, photo de profil personnelle.
- **Bilinguisme** — interface intégralement disponible en français (par défaut) et en anglais.

## Technologies utilisées

**Frontend**

- React 19
- Vite 8 — serveur de développement et empaquetage
- Tailwind CSS v4 — mise en forme (thème de marque défini par jetons de conception)
- `@tanstack/react-query` — gestion de l'état serveur (requêtes, cache, mutations)
- `react-hook-form` + `zod` — formulaires et validation
- `react-router-dom` — routage
- `react-i18next` — internationalisation français/anglais
- `recharts` — graphiques du tableau de bord
- `axios` — client HTTP
- Capacitor — empaquetage de l'application en application Android native

**Backend**

- Laravel 13 (API REST)
- Laravel Sanctum — authentification par cookie de session (SPA, même site)
- `spatie/laravel-permission` — rôles et permissions
- `barryvdh/laravel-dompdf` — génération de documents PDF
- MySQL — base de données `clinique`

## Sécurité

- **Authentification par cookie de session (Sanctum SPA)** : aucun jeton n'est manipulé côté JavaScript ; l'authentification repose sur un cookie de session HttpOnly, ce qui limite l'exposition aux attaques de type vol de jeton par script.
- **Protection CSRF** : les requêtes de mutation sont protégées par le mécanisme de jeton XSRF de Sanctum, automatiquement géré par le client HTTP.
- **Origines de confiance explicites** : seuls les domaines déclarés (`SANCTUM_STATEFUL_DOMAINS`, `CORS_ALLOWED_ORIGINS`) sont autorisés à établir une session authentifiée — un site tiers ne peut pas exploiter la session d'un utilisateur connecté.
- **Contrôle d'accès par rôle** : neuf rôles (administrateur, direction, médecin, infirmier, accueil, caisse, pharmacien, technicien de laboratoire, technicien d'imagerie), avec des permissions par domaine fonctionnel (ex. `patients.manage`, `invoices.manage`) vérifiées côté serveur sur chaque route de l'API — les routes et actions masquées côté interface ne sont jamais la seule protection.
- **Anti-énumération sur la récupération de mot de passe** : le formulaire de mot de passe oublié renvoie toujours le même message de confirmation, qu'un compte existe ou non pour l'adresse indiquée.
- **Aucune suppression physique des données cliniques ou de facturation** : les dossiers patients et le personnel sont désactivés (suppression logique) plutôt que supprimés ; les factures sont annulées, jamais supprimées ; les enregistrements cliniques (admissions, analyses, prescriptions) sont clôturés par changement de statut.
- **Validation systématique côté serveur** : chaque requête est revalidée par l'API indépendamment des contrôles déjà effectués côté client.
- **Compte administrateur protégé contre l'auto-verrouillage** : un administrateur ne peut ni désactiver ni supprimer son propre compte.
- Le mot de passe de démonstration fourni avec les données d'essai (`admin@cliniquess.cm` / `password`) doit être changé avant tout déploiement réel.

## Démarrage (développement local)

Prérequis : backend Laravel démarré (`php artisan serve --port=8010`) et base de données `clinique` migrée/alimentée.

```bash
npm install
npm run dev
```

Le serveur de développement Vite proxifie automatiquement `/api` et `/sanctum` vers le backend local — aucune configuration CORS n'est nécessaire en développement.
