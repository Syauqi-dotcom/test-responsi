--KaryawanSelect
CREATE OR REPLACE FUNCTION kr_select()
RETURNS TABLE (
    _id_karyawan CHARACTER,
    _nama CHARACTER VARYING,
    _id_dep CHARACTER VARYING,
    _nama_dep CHARACTER VARYING
)
LANGUAGE plpgsql AS $$
BEGIN
    RETURN QUERY
    SELECT
        karyawan.id_karyawan,
        karyawan.nama,
        departemen.id_dep,
        departemen.nama_dep
    FROM departemen
    JOIN karyawan ON karyawan.id_dep = departemen.id_dep;
END;
$$;

--KaryawanInsert
CREATE OR REPLACE FUNCTION kr_insert(
    _nama CHARACTER VARYING,
    _id_dep CHARACTER VARYING
)
RETURNS INT AS $$
BEGIN
    INSERT INTO public.karyawan (nama, id_dep)
    VALUES (_nama, _id_dep);

    RETURN 1;
EXCEPTION
    WHEN OTHERS THEN
        RETURN 0;
END;
$$ LANGUAGE plpgsql;

--KaryawanUpdate
CREATE OR REPLACE FUNCTION kr_update(
    _id_karyawan CHARACTER,
    _nama CHARACTER VARYING,
    _id_dep CHARACTER VARYING
)
RETURNS INT AS $$
BEGIN
    UPDATE karyawan
    SET
        nama = _nama,
        id_dep = _id_dep
    WHERE id_karyawan = _id_karyawan;

    RETURN 1;
EXCEPTION
    WHEN OTHERS THEN
        RETURN 0;
END;
$$ LANGUAGE plpgsql;

--KaryawanDelete
CREATE OR REPLACE FUNCTION kr_delete(
    _id_karyawan CHARACTER VARYING
)
RETURNS INT AS $$
BEGIN
    DELETE FROM public.karyawan
    WHERE id_karyawan = _id_karyawan;

    RETURN 1;
EXCEPTION
    WHEN OTHERS THEN
        RETURN 0;
END;
$$ LANGUAGE plpgsql;
