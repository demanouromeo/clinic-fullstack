# Implementation Plan — Cliniques Sainte Sylvie Management System

## 1. Context

**Client:** Cliniques Sainte Sylvie, Yaoundé, Cameroon
**Contact:** cliniquess@gmail.com · +237 675 527 145
**Database:** MySQL database `clinique` (already created)
**Stack requested:** Laravel (backend/API) + React (frontend)

The images provided in [`illustration/`](illustration/) indicate the clinic's actual service lines, which anchors the functional scope below:

| Asset | Service implied |
|---|---|
| `consultation.jpg` | Outpatient consultation |
| `salle hospitallisation.png` | Inpatient ward / hospitalization |
| `salle accouchement.jpg` | Maternity / delivery room |
| `bloc operatoire.jpg` | Operating room / surgery |
| `salle de prelevement.jpg` | Lab sample collection |
| `scanner.jpg` | Medical imaging (CT/scanner) |
| `perfusion.jpg` | Nursing care / IV infusion |

## 2. Research: what Cameroonian clinic/hospital software typically includes

Findings from market research on hospital/clinic management systems used or sold in Cameroon and the wider Central/West African market:

- **Core clinical workflow**: patient files (dossier patient), appointment scheduling, consultation records, vital signs, prescriptions, lab test management, and clinical/operation reports. ([HopitalOS](https://numericvision.net/hopitalos.html), [Smart Hospital Manager Cameroon](https://smarthospitalmanager.com/pages/managementsoftware/cameroon/))
- **Operational modules**: OPD (outpatient) and IPD (inpatient) management, bed/ward management, pharmacy and inventory, cash register/billing, HR & payroll, and portals for doctors/patients/staff. ([Smart Hospital Manager Cameroon](https://smarthospitalmanager.com/pages/managementsoftware/cameroon/))
- **Local payment integration**: solutions built for the Cameroon/CEMAC market (e.g. KiboERP) integrate **MTN Mobile Money** and **Orange Money**, and support SYSCOHADA-compliant accounting. ([KiboERP](https://kiboerp.com/erp/cabinet-medical))
- **Insurance/coverage**: private insurers and *mutuelles de santé* are billed alongside cash-paying patients; CNPS (Caisse Nationale de Prévoyance Sociale) is the main social security body. ([CLEISS — Sécurité sociale au Cameroun](https://www.cleiss.fr/docs/regimes/regime_cameroun.html))
- **Couverture Santé Universelle (CSU)**: Cameroon's national universal health coverage scheme, rolled out since 2023, gives every enrolled citizen a unique CSU insured-person ID/card used to access subsidized care (free maternity care, HIV/malaria care, dialysis, etc.). As of 2026 over 9 million Cameroonians are enrolled, and providers are increasingly expected to record/verify CSU numbers at billing time. ([MINSANTE](https://www.minsante.cm/site/?q=en%2Fnode%2F5414), [csu.minsante.cm](https://csu.minsante.cm/))
- **Quality/compliance tooling**: some regional vendors offer ISO-9001-style quality-management add-ons for hospitals, reflecting growing accreditation pressure. ([WEBGRAM SmartSMQ](https://www.agencewebgram.com/2026/07/logiciel-qualite-pour-hopitaux-et-cliniques-en-afrique-iso-9001-sante.html))

**Practical implications for this project (not in the sources, but standard for the Cameroonian context):**
- The UI must be **bilingual (French default / English toggle)** — Cameroon is officially bilingual and Yaoundé is Francophone-majority.
- Currency is **FCFA (XAF)**, no decimals.
- Power and connectivity can be unreliable — the app should tolerate brief disconnects (autosave drafts, avoid destructive client-only state) even if a full offline mode is out of scope for v1.
- Paper trail still matters — printable receipts, prescriptions, and lab slips (PDF) are expected, not optional.

## 3. Goals

Build a single system that lets Cliniques Sainte Sylvie:
1. Register and track patients across outpatient, inpatient, maternity, and surgical care.
2. Manage the clinical workflow: appointments → consultation → orders (lab/imaging/pharmacy) → results → follow-up.
3. Manage beds/wards for hospitalization and maternity.
4. Bill patients (cash, Mobile Money, CNPS/mutuelle/CSU) and track payments.
5. Track pharmacy/medical stock.
6. Give management visibility via dashboards and reports.

## 4. Functional modules

1. **Patients (dossier patient)** — registration, demographics, medical history, allergies, document/scan attachments, search by name/phone/CSU number.
2. **Appointments** — scheduling by doctor/service, calendar view, reminders.
3. **Consultations (OPD)** — vitals, notes (SOAP-style), diagnosis (ICD-10 optional), prescriptions, orders to lab/imaging, referrals.
4. **Hospitalization (IPD)** — admission, ward/room/bed assignment & availability, daily notes, discharge summary.
5. **Maternity** — antenatal visit tracking, delivery record (mode, outcome, complications), newborn record.
6. **Operating room / Surgery** — surgery scheduling, pre-op checklist, operative report, post-op care link to IPD.
7. **Laboratory** — test catalog, sample collection, result entry, result validation, printable report.
8. **Imaging** — exam catalog (scanner/X-ray/echo), order tracking, report/attachment upload.
9. **Pharmacy & inventory** — drug catalog, stock levels, stock movements (in/out), expiry tracking, low-stock alerts, dispensing against prescriptions.
10. **Nursing/treatment tracking** — infusion/IV and treatment administration records tied to a patient's stay.
11. **Billing & payments** — itemized invoices per encounter, multiple payment methods (cash, MTN MoMo, Orange Money, bank/card), insurance/mutuelle billing, CNPS and CSU number capture and coverage rules, partial payments/deposits, receipts (PDF). Start with Cash payment method. Other method will be added later.
12. **Staff & roles (RBAC)** — doctors, nurses, lab techs, pharmacists, receptionists, cashiers, admins; per-role permissions.
13. **Reporting/dashboard** — daily admissions, revenue, occupancy, top diagnoses, stock alerts; exportable reports (for internal use and potential MINSANTE-style statistics).
14. **Notifications** — SMS/email appointment reminders and result-ready alerts (SMS gateway TBD, e.g. local aggregator).
15. **Administration** — clinic settings, service/price list, language (FR/EN), user management(including editing password and login), audit log.

## 5. Non-functional requirements

- **Security**: hashed passwords, Laravel Sanctum token auth, RBAC via policies/gates, encrypted sensitive fields where relevant, full audit trail on clinical/billing records.
- **Bilingual UI**: French default, English toggle (`react-i18next` + Laravel localization for backend-generated text/PDFs).
- **Responsive**: usable at reception desktops and on tablets in wards.
- **Auditability**: created_by/updated_by + timestamps on clinical and financial records; soft deletes, never hard-delete patient data.
- **Performance**: paginated APIs, indexed search on patient name/phone/CSU number.
- **Resilience**: autosave long forms (consultation notes), idempotent payment recording to avoid double-charging on retry.

## 6. Technical architecture

- **Backend**: Laravel (latest LTS-equivalent), REST JSON API, Laravel Sanctum for SPA session/token auth, Form Requests for validation, API Resources for response shaping, Policies for RBAC, Queues for notifications/PDF generation, MySQL database `clinique`.
- **Frontend**: React + Vite, React Router, TanStack Query for server state, React Hook Form + Zod for forms/validation, Tailwind CSS for styling (brand colors derived from the logo: green, magenta/pink, blue), `react-i18next` for FR/EN.
- **Repo layout** (proposed, to be created in a later step):
  ```
  clinic/
    backend/     # Laravel API
    frontend/    # React (Vite) app
    illustration/
    scope.md
    implementation_plan.md
    CLAUDE.md
  ```
- **Auth flow**: Sanctum SPA cookie auth (frontend and backend can share the same top-level domain in dev via XAMPP vhost, or use token auth if served separately).
- **File storage**: Laravel local disk (`storage/app/public`) for v1 (scanned documents, lab/imaging attachments); swappable to S3-compatible storage later.
- **PDFs**: `barryvdh/laravel-dompdf` (or similar) for invoices, receipts, prescriptions, lab slips.

## 7. Data model overview (key entities)

`patients`, `users` (staff), `roles`/`permissions`, `appointments`, `encounters` (consultation/admission wrapper), `vital_signs`, `prescriptions`, `prescription_items`, `medications`, `lab_orders`, `lab_results`, `imaging_orders`, `imaging_results`, `wards`, `beds`, `admissions`, `antenatal_visits`, `deliveries`, `newborns`, `surgeries`, `invoices`, `invoice_items`, `payments`, `insurance_providers`, `patient_insurance` (incl. CNPS/CSU/mutuelle numbers), `inventory_items`, `stock_movements`, `notifications`, `audit_logs`.

## 8. Roles

Super Admin, Doctor, Nurse, Lab Technician, Radiology/Imaging Technician, Pharmacist, Receptionist (front desk), Cashier/Accountant, Clinic Manager.

## 9. Roadmap

**Phase 1 — MVP (outpatient + billing core)** ✅ done (2026-08-09)
- Patients, Users/Roles/Auth, Appointments, Consultations, Service/price list, Invoices & cash payments, basic dashboard.

**Phase 2 — Inpatient & clinical support** ✅ done (2026-08-09)
- Wards/Beds/Admissions, Lab, Imaging, Pharmacy & inventory, prescriptions tied to dispensing. Billing integration (auto-generating invoice lines from lab/imaging/pharmacy activity) deliberately deferred — cashiers still bill these services manually via the existing price list, same as Phase 1.

**Phase 3 — Specialized care & payments**
- Maternity ✅ (2026-08-09) — antenatal visit tracking, delivery records (mode/outcome/complications), newborn records (Apgar, birth weight, status).
- Remaining: Operating room/Surgery, Mobile Money (MTN MoMo/Orange Money) payment integration, CNPS/CSU/mutuelle billing rules.

**Phase 4 — Polish & scale**
- Advanced reporting/exports ✅ (2026-08-09) — invoice/receipt PDF download, plus a Reports module (revenue, patients, appointments, clinical activity, inventory) with date-range filters and CSV/PDF export. Built ahead of the rest of Phase 3.
- Remaining: SMS notifications, audit log UI, performance hardening, optional patient self-service portal.

## 10. Open questions / assumptions to confirm with the client

1. Confirm which payment/insurance methods must be supported at launch (cash only for MVP is assumed).
2. Confirm whether SMS reminders are required at launch and which local SMS gateway/aggregator to use.
3. Confirm number of wards/beds and whether maternity/surgery are needed in Phase 1 or can wait.
4. Confirm printable document requirements (letterhead, receipt format) — logo (`illustration/cliniquess.png`) will be used as the app/report branding.
5. Confirm hosting target (local XAMPP for development is in place; production host TBD — VPS, shared hosting with Laravel support, etc.).

---
Sources consulted: [HopitalOS](https://numericvision.net/hopitalos.html) · [Smart Hospital Manager Cameroon](https://smarthospitalmanager.com/pages/managementsoftware/cameroon/) · [KiboERP – cabinet médical](https://kiboerp.com/erp/cabinet-medical) · [CLEISS – Sécurité sociale au Cameroun](https://www.cleiss.fr/docs/regimes/regime_cameroun.html) · [MINSANTE – CSU](https://www.minsante.cm/site/?q=en%2Fnode%2F5414) · [csu.minsante.cm](https://csu.minsante.cm/) · [WEBGRAM SmartSMQ](https://www.agencewebgram.com/2026/07/logiciel-qualite-pour-hopitaux-et-cliniques-en-afrique-iso-9001-sante.html)
