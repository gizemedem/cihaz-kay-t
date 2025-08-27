using Oracle.ManagedDataAccess.Client;
using CihazKayit.Managers;
using System.Collections.Generic;
using System.Threading.Tasks;
using CihazKayit.Web.Models.Domain;
using CihazKayit.Web.Repositories;

public class HastaneRepository : IHastaneRepository
{
    private readonly OracleDbManager _dbManager;

    public HastaneRepository(OracleDbManager dbManager)
    {
        _dbManager = dbManager;
    }

    public async Task<List<Hastane>> GetAllAsync()
    {
        var hastaneler = new List<Hastane>();
        using (var connection = _dbManager.GetConnection())
        {
            var command = new OracleCommand("SELECT ID, HASTANEADI FROM HASTANE", connection);
            await connection.OpenAsync();

            using (var reader = await command.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                {
                    hastaneler.Add(new Hastane
                    {
                        Id = Convert.ToInt32(reader["ID"]),
                        HastaneAdi = reader["HASTANEADI"].ToString()
                    });
                }
            }
        }
        return hastaneler;
    }
}