CREATE TABLE IF NOT EXISTS "Patients" (
    "Id" SERIAL PRIMARY KEY,
    "FullName" TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS "Doctors" (
    "Id" SERIAL PRIMARY KEY,
    "FullName" TEXT NOT NULL,
    "Specialty" INTEGER NOT NULL
);

CREATE TABLE IF NOT EXISTS "MedicalServices" (
    "Id" SERIAL PRIMARY KEY,
    "Name" TEXT NOT NULL,
    "Type" INTEGER NOT NULL
);

CREATE TABLE IF NOT EXISTS "Appointments" (
    "Id" SERIAL PRIMARY KEY,
    "PatientId" INTEGER NOT NULL REFERENCES "Patients" ("Id"),
    "DoctorId" INTEGER NOT NULL REFERENCES "Doctors" ("Id"),
    "AppointmentDate" TIMESTAMP NOT NULL
);

CREATE TABLE IF NOT EXISTS "TreatmentPlans" (
    "Id" SERIAL PRIMARY KEY,
    "PatientId" INTEGER NOT NULL REFERENCES "Patients" ("Id"),
    "DoctorId" INTEGER NOT NULL REFERENCES "Doctors" ("Id"),
    "DateCreated" TIMESTAMP NOT NULL
);

CREATE TABLE IF NOT EXISTS "PlanServices" (
    "Id" SERIAL PRIMARY KEY,
    "PlanId" INTEGER NOT NULL REFERENCES "TreatmentPlans" ("Id") ON DELETE CASCADE,
    "ServiceId" INTEGER NOT NULL REFERENCES "MedicalServices" ("Id"),
    "Quantity" INTEGER NOT NULL
);
