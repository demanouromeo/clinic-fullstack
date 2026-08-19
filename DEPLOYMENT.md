# Deployment — Cliniques Sainte Sylvie

Target: Hostinger hPanel account `dmsacad`.

| App | Host | Path |
|---|---|---|
| Backend (Laravel API) | `dmsacad.com` | `public_html/cliniquess-backend/` |
| Frontend (React SPA) | `cliniquess.dmsacad.com` | subdomain's own docroot |

Shared hosting here has no way to point a subfolder's docroot at a nested
`public/` directory, so the backend is deployed with Laravel's `public/`
contents **hoisted up** into `cliniquess-backend/` itself — `index.php` and
`.htaccess` sit next to `vendor/`, `app/`, `storage/`, etc. This mirrors the
existing `dmsacad_backend_dev` deployment on the same hosting account.
Because everything is technically inside the docroot, `.htaccess` rules deny
direct web access to `app/`, `bootstrap/`, `config/`, `database/`,
`resources/`, `routes/`, `storage/`, `vendor/`, dotfiles (`.env` etc.), and a
few sensitive extensions/filenames — see `backend/deploy/root-htaccess` and
`backend/deploy/deny-all-htaccess`.

The frontend is a separate static SPA build served from its own subdomain —
plain Vite output, no PHP involved.

## Why two origins need special handling

`dmsacad.com` (backend) and `cliniquess.dmsacad.com` (frontend) are
different origins, so Sanctum's cookie-session SPA auth needs:
- `SESSION_DOMAIN=.dmsacad.com` (leading dot) so the session/XSRF cookies are
  readable on both the apex domain and the subdomain — they share the same
  registrable domain, so this is Sanctum's supported "same-site,
  cross-subdomain" pattern, not a cross-site one.
- `CORS_ALLOWED_ORIGINS` / `SANCTUM_STATEFUL_DOMAINS` naming the frontend's
  exact origin/host (already set in `backend/.env.production`).
- The frontend's axios client (`frontend/src/lib/api.js`) using an absolute
  `VITE_API_URL` with `withCredentials`/`withXSRFToken` in production,
  instead of the relative `/api` path the dev proxy makes same-origin.
- Both apps served over **HTTPS** — `SESSION_SECURE_COOKIE=true` means the
  session cookie is dropped entirely over plain HTTP.

## One-time prerequisites (hPanel)

1. MySQL database + user already created (`u732363477_clinique` /
   `u732363477_clinique_U` — already in `backend/.env.production`).
2. SSL certificate issued for both `dmsacad.com` and `cliniquess.dmsacad.com`
   (Hostinger auto-issues these for the primary domain + subdomains — verify
   in hPanel > SSL before going further, since secure cookies require it).
3. `cliniquess.dmsacad.com` subdomain created in hPanel, with its own docroot
   (hPanel creates one automatically, e.g. `public_html/cliniquess.dmsacad.com/` —
   use whatever it assigns).
4. SSH access enabled in hPanel (needed to run `composer`/`artisan` commands
   remotely — Advanced > SSH Access). If unavailable, hPanel's file manager
   can still be used for upload, but migrations will need hPanel's "Run PHP
   script" or a support-assisted one-off instead of the SSH commands below.

## Backend

### 1. Build the package locally

```powershell
powershell -ExecutionPolicy Bypass -File backend\deploy\build-package.ps1
```

This copies `backend/`, runs `composer install --no-dev --optimize-autoloader`
in the copy, hoists `public/`'s `index.php`/`.htaccess`/`favicon.ico`/
`robots.txt` to the package root, writes the deny-access `.htaccess` files,
swaps in `.env.production` as `.env`, and zips the result to
`.deploy/cliniquess-backend.zip` (a sibling of `backend/` and `frontend/`,
outside both git repos). **This zip contains live secrets (DB password, mail
password, APP_KEY) in plaintext `.env` — treat it like a credential, delete
it after upload, don't attach it anywhere.**

Re-run this script any time `backend/.env.production` or the app code
changes and you need a fresh deploy.

### 2. Upload and extract

1. hPanel > File Manager > `public_html/`, create `cliniquess-backend/` if it
   doesn't exist.
2. Upload `cliniquess-backend.zip` into it, then use File Manager's
   "Extract" (or `unzip` over SSH) so the zip's contents land directly in
   `cliniquess-backend/` (not a nested subfolder).
3. Delete the uploaded zip once extracted — it has the plaintext `.env` in it.

### 3. Server-side setup (SSH)

```bash
cd public_html/cliniquess-backend

# Writable runtime directories
chmod -R 775 storage bootstrap/cache

# Schema + seed data (roles/permissions, service/ward/lab/imaging/medication
# catalogs, and the seeded admin@cliniquess.cm / password login)
php artisan migrate --force
php artisan db:seed --force

# Makes avatar/imaging-attachment uploads reachable at
# https://dmsacad.com/cliniquess-backend/public/storage/... (see
# PUBLIC_STORAGE_URL_PATH in .env and config/filesystems.php — the URL has an
# extra /public segment here because the docroot isn't Laravel's public/ folder)
php artisan storage:link

# Optional perf: caches config/routes/views using the .env values as they are
# right now. Re-run after any future .env change, or stale cached config wins.
php artisan config:cache
php artisan route:cache
php artisan view:cache
```

Do **not** run `DemoDataSeeder` in production — it's the 500-fake-patient dev
dataset, not for a real clinic (see `CLAUDE.md`).

### 4. Smoke test

- `https://dmsacad.com/cliniquess-backend/up` → Laravel's built-in health
  check, should return 200.
- `https://dmsacad.com/cliniquess-backend/.env` → must NOT be reachable
  (should 403, confirms the hardening `.htaccess` is active).
- Log in from the deployed frontend as `admin@cliniquess.cm` / `password`,
  **then immediately change that password** (Profile page) — it's a
  well-known seeded credential, not fit to leave live.

## Frontend

### 1. Build

```bash
cd frontend
npm run build
```

`vite build` automatically loads `.env.production` (already pointed at
`https://dmsacad.com/cliniquess-backend/api` and
`https://cliniquess.dmsacad.com`). Output lands in `frontend/dist/`,
including `public/.htaccess` (SPA deep-link fallback to `index.html` + asset
caching — copied in verbatim by Vite on every build, safe to rely on).

### 2. Upload

Zip `frontend/dist/`'s contents for a one-shot File Manager upload+extract
(same idea as the backend package, just no secrets in it this time):

```powershell
Push-Location frontend\dist; tar.exe -a -c -f ..\..\.deploy\cliniquess-frontend.zip *; Pop-Location
```

Upload `.deploy/cliniquess-frontend.zip` to `cliniquess.dmsacad.com`'s
docroot and extract there — the zip's contents must land directly in the
docroot, not a nested `dist/` subfolder.

### 3. Smoke test

- Load `https://cliniquess.dmsacad.com` — login page should render (crossfade
  slideshow, no console errors).
- Log in as `admin@cliniquess.cm` — confirms cross-origin cookie/CSRF flow
  (dashboard loading after login is the real test of the Sanctum
  cross-subdomain auth setup, not just the login page rendering).
- Refresh on a deep link (e.g. `/patients`) — confirms the SPA rewrite
  `.htaccess` is working (a 404 here means it isn't).

## Android app

`frontend/android/` is a Capacitor wrapper around the same Vite build used for
the web frontend — not a separate app. `frontend/capacitor.config.json` sets
`server.hostname` to `cliniquess.dmsacad.com` so the WebView's origin matches
the real production frontend exactly, which is what lets Sanctum's
cross-subdomain cookie auth keep working with no backend changes. This means
the packaged app only works correctly once `https://cliniquess.dmsacad.com`
and the backend are actually live — see the Frontend/Backend sections above.

### Prerequisites (already set up on this machine, note for a fresh one)

- Android SDK (platform 36, build-tools 36.0.0) at whatever path
  `frontend/android/local.properties`'s `sdk.dir` points to.
- A JDK 17+ for Gradle 9 — this project pins
  `org.gradle.java.home` in `frontend/android/gradle.properties` to Android
  Studio's bundled JBR (`...\Android Studio\jbr`, JDK 21) rather than relying
  on system `JAVA_HOME`, since the system default here is JDK 8.

### Build

```powershell
cd frontend
npm run build          # loads .env.production, same as the web deploy
npx cap sync android    # copies dist/ into android/app/src/main/assets/public
cd android
./gradlew.bat assembleDebug                  # unsigned debug APK, for testing
./gradlew.bat bundleRelease assembleRelease  # signed release AAB + APK
```

Outputs:
- `android/app/build/outputs/apk/debug/app-debug.apk`
- `android/app/build/outputs/apk/release/app-release.apk` (signed)
- `android/app/build/outputs/bundle/release/app-release.aab` (signed, for
  Play Store upload)

### Signing key — do not lose this

`android/app/cliniquess-release.keystore` + `android/keystore.properties`
(store/key password, alias `cliniquess`) are what `app/build.gradle`'s
`signingConfigs.release` reads to sign release builds. **Neither file is
meant to be committed or shared casually — back both up somewhere safe
outside this repo (password manager / secure storage).** Every future update
to an already-installed or already-published app must be signed with this
exact same key; if it's lost, users can never receive an update to the same
`applicationId` (`com.dmsacad.cliniquess`) again — only a reinstall under a
new app ID, losing all existing installs.

### Installing / testing

`adb install app-debug.apk` (or the signed release APK) onto a device/emulator
with USB debugging enabled, or just copy the APK to a device and open it
(enable "install unknown apps" for the file source first).



Same steps, minus the one-time hPanel setup. Re-run
`backend\deploy\build-package.ps1` / `npm run build`, re-upload, and only
re-run `migrate --force` (not `db:seed` — it's not idempotent and will
duplicate the admin user / catalogs) plus `config:cache`/`route:cache`/
`view:cache` if you changed `.env` or routes/config.
