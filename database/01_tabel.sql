CREATE TABLE departemen (
    id_dep CHARACTER VARYING PRIMARY KEY,
    nama_dep CHARACTER VARYING(30)
);

CREATE TABLE jabatan (
    id_jabatan CHARACTER VARYING PRIMARY KEY,
    nama_jabatan CHARACTER VARYING(50),
    salary NUMERIC
);

CREATE SEQUENCE users_id START 1;
CREATE TABLE karyawan (
    id_karyawan CHARACTER(6) DEFAULT 'K-' || NEXTVAL('users_id') PRIMARY KEY,
    nama VARCHAR(30),
    id_dep CHARACTER VARYING REFERENCES departemen(id_dep),
    id_jabatan CHARACTER VARYING REFERENCES jabatan(id_jabatan)
);
