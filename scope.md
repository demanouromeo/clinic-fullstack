# Project Scope — Cliniques Sainte Sylvie Management App

## Client

- **Name:** Cliniques Sainte Sylvie
- **Location:** Yaoundé, Cameroon
- **Email:** cliniquess@gmail.com
- **Tel.:** +237 675 527 145

## Objective

Build a full-stack management application for Cliniques Sainte Sylvie, a small clinic/hospital, covering patient records, clinical workflow (consultation, hospitalization, maternity, surgery, lab, imaging, pharmacy), and billing/payments.

## Tech stack

- **Backend:** Laravel (REST API)
- **Frontend:** React
- **Database:** MySQL, database name `clinique` (already created by the client)

## Brand assets

- **Logo:** [`cliniquess_logo.png`](cliniquess_logo.png) — white circle, magenta ring, blue medical-card/heart icon, "Clinique S.S." wordmark on a green background. These colors (green, magenta/pink, blue) are the basis for the app's UI theme (implemented as Tailwind tokens in `frontend/src/index.css`).
- **Illustrations:** [`illustration/`](illustration/) — photos of the clinic's actual service areas (consultation room, hospitalization ward, delivery room, operating room, sample-collection room, scanner room, infusion room, pharmacy), usable as reference imagery in the app (e.g. service selection screens, marketing/landing content).

## Functional scope

Full functional breakdown, based on research into typical Cameroonian clinic/hospital software plus the services implied by the clinic's own illustrations, is documented in [`implementation_plan.md`](implementation_plan.md). Summary of modules:

1. Patient records
2. Appointments
3. Consultations (outpatient)
4. Hospitalization (wards/beds)
5. Maternity/delivery
6. Operating room / surgery
7. Laboratory
8. Imaging
9. Pharmacy & inventory
10. Nursing/treatment tracking
11. Billing & payments (cash)
12. Staff & role-based access
13. Reporting/dashboard
14. Notifications
15. Administration & settings (bilingual FR/EN)

## Deliverables of this planning phase

- [`implementation_plan.md`](implementation_plan.md) — research findings, functional modules, architecture, data model, roadmap.
- [`CLAUDE.md`](CLAUDE.md) — project memory/conventions for future development sessions.
- `scope.md` (this file) — canonical statement of project scope.

## Status

**Phase 1 (outpatient + billing core) and Phase 2 (inpatient & clinical support) built and working** (2026-08-09). Phase 1: patients, appointments, consultations, service price list, cash invoicing/payments, staff & roles, dashboard. Phase 2: wards/beds & admissions (hospitalization), laboratory (test orders/results), imaging (exam orders/reports with file attachments), pharmacy (stock-tracked medication catalog), and prescriptions tied to dispensing. **Phase 3's maternity module** (antenatal visits, deliveries, newborns) is also built (2026-08-09). **A Phase 4 slice — Reports & Exports** (invoice PDF download, plus a Reports module with CSV/PDF export) — was built ahead of the rest of Phase 3 (2026-08-09). All implemented in `backend/` (Laravel API) and `frontend/` (React), verified end-to-end in a browser including role-based access checks across every staff role. See [`CLAUDE.md`](CLAUDE.md) for how to run it locally and current implementation details. Next up: the rest of Phase 3 (surgery, Mobile Money/CNPS/CSU billing integration) or the remaining Phase 4 items, per the roadmap in `implementation_plan.md` §9.
