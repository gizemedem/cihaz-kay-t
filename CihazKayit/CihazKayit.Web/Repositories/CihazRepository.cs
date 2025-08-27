using CihazKayit.Managers;
using CihazKayit.Web.Models.Domain;
using CihazKayit.Web.Models.ViewModels;
using CihazKayit.Web.Repositories;
using Oracle.ManagedDataAccess.Client;
using System.Collections.Generic;
using System.Threading.Tasks;

public class CihazRepository : ICihazRepository
{
    private readonly OracleDbManager _dbManager;

    public CihazRepository(OracleDbManager dbManager)
    {
        _dbManager = dbManager;
    }

    public async Task<Cihaz> GetByIdAsync(int id)
    {
        using (var connection = _dbManager.GetConnection())
        {
            var command = new OracleCommand("SELECT * FROM CIHAZ_KAYIT WHERE ID = :p_id", connection);
            command.Parameters.Add(new OracleParameter("p_id", id));

            await connection.OpenAsync();
            using (var reader = await command.ExecuteReaderAsync())
            {
                if (await reader.ReadAsync())
                {
                    return new Cihaz
                    {
                        Id = Convert.ToInt32(reader["ID"]),
                        CihazMarkaModel= reader["CIHAZ_MARKA_MODEL"].ToString(),
                        CihazAdetBilgisi = Convert.ToInt32(reader["CIHAZADETBILGISI"]),
                        AyniLokasyonCihazAdedi = Convert.ToInt32(reader["AYNI_LOKASYON_CIHAZ_ADEDI"]),
                        FarkliLokasyonCihazAdedi = Convert.ToInt32(reader["FARKLI_LOKASYON_CIHAZ_ADEDI"]),
                        AyniLokasyonFarklıZamanCihazAdedi = Convert.ToInt32(reader["AYNI_MARKA_AYNI_MODEL_ILAVE_FARKLI_LOKASYON_CIHAZ_ADEDI"]),
                        HastaneId = Convert.ToInt32(reader["HASTANEID"]),
                        CihazId = Convert.ToInt32(reader["CIHAZ_ID"]),
                        Konum = reader["KONUM"].ToString()
                    };
                }
            }
        }
        return null;
    }
    
    public async Task UpdateAsync(Cihaz cihaz)
    {
        using (var connection = _dbManager.GetConnection())
        {
            var query = @"
            UPDATE CIHAZ_KAYIT SET 
                CIHAZ_MARKA_MODEL = :p_cihazMarkaModel, 
                CIHAZADETBILGISI = :p_adet,
                CIHAZ_ID = :p_cihazId,
                KONUM = :p_konum,
                HASTANEID = :p_hastaneId,
                AYNI_LOKASYON_CIHAZ_ADEDI = :p_ayniLokasyonCihazAdedi,
                FARKLI_LOKASYON_CIHAZ_ADEDI = :p_farkliLokasyonCihazAdedi,
                AYNI_MARKA_AYNI_MODEL_ILAVE_FARKLI_LOKASYON_CIHAZ_ADEDI = :p_ayniLokasyonFarklıZamanCihazAdedi

            WHERE ID = :p_id";

            var command = new OracleCommand(query, connection);
            command.Parameters.Add(new OracleParameter("p_cihazMarkaModel", cihaz.CihazMarkaModel));
            command.Parameters.Add(new OracleParameter("p_adet", cihaz.CihazAdetBilgisi));
            command.Parameters.Add(new OracleParameter("p_cihazId", cihaz.CihazId));
            command.Parameters.Add(new OracleParameter("p_konum", cihaz.Konum));
            command.Parameters.Add(new OracleParameter("p_hastaneId", cihaz.HastaneId));
            command.Parameters.Add(new OracleParameter("p_ayniLokasyonCihazAdedi", cihaz.AyniLokasyonCihazAdedi));
            command.Parameters.Add(new OracleParameter("p_farkliLokasyonCihazAdedi", cihaz.FarkliLokasyonCihazAdedi));
            command.Parameters.Add(new OracleParameter("p_ayniLokasyonFarklıZamanCihazAdedi", cihaz.AyniLokasyonFarklıZamanCihazAdedi));
            command.Parameters.Add(new OracleParameter("p_id", cihaz.Id));


            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }
    }

    public async Task<List<CihazListViewModel>> GetAllForGridAsync()
    {
        var cihazlar = new List<CihazListViewModel>();
        using (var connection = _dbManager.GetConnection())
        {
            var query = @"
                SELECT 
                    C.ID, 
                    C.CIHAZ_MARKA_MODEL, 
                    C.CIHAZADETBILGISI, 
                    A.CIHAZ_ADI, 
                    C.KONUM, 
                    H.HASTANEADI,
                    A.PUAN,
                    A.AYNI_MARKA_AYNI_MODEL_ILAVE_AYNI_LOKASYON,
                    C.AYNI_LOKASYON_CIHAZ_ADEDI,
                    A.AYNI_MARKA_AYNI_MODEL_ILAVE_AYNI_LOKASYON_FARKLI_ZAMAN,
                    C.FARKLI_LOKASYON_CIHAZ_ADEDI,
                    A.AYNI_MARKA_AYNI_MODEL_ILAVE_FARKLI_LOKASYON,
                    C.AYNI_MARKA_AYNI_MODEL_ILAVE_FARKLI_LOKASYON_CIHAZ_ADEDI
                FROM CIHAZ_KAYIT C
                INNER JOIN CIHAZ A ON C.CIHAZ_ID = A.ID
                INNER JOIN HASTANE H ON C.HASTANEID = H.ID";

            var command = new OracleCommand(query, connection);

            await connection.OpenAsync();

            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    try
                    {
                        cihazlar.Add(new CihazListViewModel
                        {
                            Id = reader["ID"] == DBNull.Value ? 0 : Convert.ToInt32(reader["ID"]),
                            CihazAdetBilgisi = reader["CIHAZADETBILGISI"] == DBNull.Value ? 0 : Convert.ToInt32(reader["CIHAZADETBILGISI"]),
                            Puan = reader["PUAN"] == DBNull.Value ? 0 : Convert.ToInt32(reader["PUAN"]),
                            AyniLokasyonPuan = reader["AYNI_MARKA_AYNI_MODEL_ILAVE_AYNI_LOKASYON"] == DBNull.Value ? 0 : Convert.ToInt32(reader["AYNI_MARKA_AYNI_MODEL_ILAVE_AYNI_LOKASYON"]),
                            AyniLokasyonCihazAdedi = reader["AYNI_LOKASYON_CIHAZ_ADEDI"] == DBNull.Value ? 0 : Convert.ToInt32(reader["AYNI_LOKASYON_CIHAZ_ADEDI"]),
                            FarkliLokasyonPuan = reader["AYNI_MARKA_AYNI_MODEL_ILAVE_FARKLI_LOKASYON"] == DBNull.Value ? 0 : Convert.ToInt32(reader["AYNI_MARKA_AYNI_MODEL_ILAVE_FARKLI_LOKASYON"]),
                            FarkliLokasyonCihazAdedi = reader["FARKLI_LOKASYON_CIHAZ_ADEDI"] == DBNull.Value ? 0 : Convert.ToInt32(reader["FARKLI_LOKASYON_CIHAZ_ADEDI"]),
                            AyniLokasyonFarklıZamanPuan = reader["AYNI_MARKA_AYNI_MODEL_ILAVE_AYNI_LOKASYON_FARKLI_ZAMAN"] == DBNull.Value ? 0 : Convert.ToInt32(reader["AYNI_MARKA_AYNI_MODEL_ILAVE_AYNI_LOKASYON_FARKLI_ZAMAN"]),
                            AyniLokasyonFarklıZamanCihazAdedi = reader["AYNI_MARKA_AYNI_MODEL_ILAVE_FARKLI_LOKASYON_CIHAZ_ADEDI"] == DBNull.Value ? 0 : Convert.ToInt32(reader["AYNI_MARKA_AYNI_MODEL_ILAVE_FARKLI_LOKASYON_CIHAZ_ADEDI"]),
                            CihazMarkaModel = reader["CIHAZ_MARKA_MODEL"] == DBNull.Value ? string.Empty : reader["CIHAZ_MARKA_MODEL"].ToString(),
                            CihazAdi = reader["CIHAZ_ADI"] == DBNull.Value ? string.Empty : reader["CIHAZ_ADI"].ToString(),
                            Konum = reader["KONUM"] == DBNull.Value ? string.Empty : reader["KONUM"].ToString(),
                            HastaneAdi = reader["HASTANEADI"] == DBNull.Value ? string.Empty : reader["HASTANEADI"].ToString()
                        });
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException("Veri okuma sırasında hata oluştu. Detaylar için inner exception'a bakın.", ex);
                    }
                }
            }
        }
        return cihazlar;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using (var connection = _dbManager.GetConnection())
        {
            var query = "DELETE FROM CIHAZ_KAYIT WHERE ID = :p_id";
            using (var command = new OracleCommand(query, connection))
            {
                command.Parameters.Add(new OracleParameter("p_id", id));

                await connection.OpenAsync();
                var rowsAffected = await command.ExecuteNonQueryAsync();

                return rowsAffected > 0;
            }
        }
    }
    public async Task AddAsync(Cihaz cihaz)
    {
        using (var connection = _dbManager.GetConnection())
        {
            string query = "INSERT INTO CIHAZ_KAYIT (CIHAZ_MARKA_MODEL, CIHAZADETBILGISI, CIHAZ_ID, HASTANEID, KONUM, AYNI_LOKASYON_CIHAZ_ADEDI, FARKLI_LOKASYON_CIHAZ_ADEDI, AYNI_MARKA_AYNI_MODEL_ILAVE_FARKLI_LOKASYON_CIHAZ_ADEDI) VALUES (:CihazMarkaModel, :CihazAdetBilgisi, :CihazId, :HastaneId, :Konum, :AyniLokasyonCihazAdedi, :FarkliLokasyonCihazAdedi, :AyniLokasyonFarklıZamanCihazAdedi)";
            var command = new OracleCommand(query, connection);

            command.Parameters.Add(new OracleParameter("CihazMarkaModel", cihaz.CihazMarkaModel));
            command.Parameters.Add(new OracleParameter("CihazAdetBilgisi", cihaz.CihazAdetBilgisi));
            command.Parameters.Add(new OracleParameter("CihazId", cihaz.CihazId));
            command.Parameters.Add(new OracleParameter("HastaneId", cihaz.HastaneId));
            command.Parameters.Add(new OracleParameter("Konum", cihaz.Konum));
            command.Parameters.Add(new OracleParameter("AyniLokasyonCihazAdedi", cihaz.AyniLokasyonCihazAdedi));
            command.Parameters.Add(new OracleParameter("FarkliLokasyonCihazAdedi", cihaz.FarkliLokasyonCihazAdedi));
            command.Parameters.Add(new OracleParameter("AyniLokasyonFarklıZamanCihazAdedi", cihaz.AyniLokasyonFarklıZamanCihazAdedi));

            await connection.OpenAsync();
            await command.ExecuteNonQueryAsync();
        }
    }

    public async Task<List<Cihaz>> GetAllAsync()
    {
        var cihazlar = new List<Cihaz>();
        using (var connection = _dbManager.GetConnection())
        {
            var command = new OracleCommand("SELECT ID, CIHAZ_ADI FROM CIHAZ", connection);
            await connection.OpenAsync();

            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    cihazlar.Add(new Cihaz
                    {
                        Id = Convert.ToInt32(reader["ID"]),
            
                        CihazAdi = reader["CIHAZ_ADI"].ToString()
                    });
                }
            }
        }
        return cihazlar;
    }
}