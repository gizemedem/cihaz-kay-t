using System.Data;
using CihazKayit.Managers;
using CihazKayit.Web.Models.Domain;
using Oracle.ManagedDataAccess.Client;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CihazKayit.Web.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly OracleDbManager _dbManager;

        public UserRepository(OracleDbManager dbManager)
        {
            _dbManager = dbManager;
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            var query = @"
                SELECT ID, USERNAME, PASSWORD, ISACTIVE, CREATEDDATE, LASTLOGINDATE 
                FROM CIHAZKAYITUSERS 
                WHERE UPPER(USERNAME) = UPPER(:username) AND ISACTIVE = 1";

            using (var connection = _dbManager.GetConnection())
            {
                await connection.OpenAsync();
                using (var command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add(new OracleParameter("username", OracleDbType.Varchar2) { Value = username });

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new User
                            {
                                Id = Convert.ToInt32(reader["ID"]),
                                Username = reader["USERNAME"].ToString(),
                                Password = reader["PASSWORD"].ToString(),
                                IsActive = Convert.ToInt32(reader["ISACTIVE"]) == 1,
                                CreatedDate = Convert.ToDateTime(reader["CREATEDDATE"]),
                                LastLoginDate = reader.IsDBNull("LASTLOGINDATE") ? (DateTime?)null : Convert.ToDateTime(reader["LASTLOGINDATE"])
                            };
                        }
                    }
                }
            }
            return null;
        }

        public async Task<User> GetUserByIdAsync(int id)
        {
            var query = @"
                SELECT ID, USERNAME, PASSWORD, ISACTIVE, CREATEDDATE, LASTLOGINDATE 
                FROM CIHAZKAYITUSERS 
                WHERE ID = :id AND ISACTIVE = 1";

            using (var connection = _dbManager.GetConnection())
            {
                await connection.OpenAsync();
                using (var command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add(new OracleParameter("id", OracleDbType.Int32) { Value = id });
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            return new User
                            {
                                Id = Convert.ToInt32(reader["ID"]),
                                Username = reader["USERNAME"].ToString(),
                                Password = reader["PASSWORD"].ToString(),
                                IsActive = Convert.ToInt32(reader["ISACTIVE"]) == 1,
                                CreatedDate = Convert.ToDateTime(reader["CREATEDDATE"]),
                                LastLoginDate = reader.IsDBNull("LASTLOGINDATE") ? (DateTime?)null : Convert.ToDateTime(reader["LASTLOGINDATE"])
                            };
                        }
                    }
                }
            }
            return null;
        }

        public async Task<bool> ValidateUserAsync(string username, string password)
        {
            var query = @"
                SELECT COUNT(*) 
                FROM CIHAZKAYITUSERS 
                WHERE UPPER(USERNAME) = UPPER(:username) 
                AND PASSWORD = :password 
                AND ISACTIVE = 1";

            using (var connection = _dbManager.GetConnection())
            {
                await connection.OpenAsync();
                using (var command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add(new OracleParameter("username", OracleDbType.Varchar2) { Value = username });
                    command.Parameters.Add(new OracleParameter("password", OracleDbType.Varchar2) { Value = password });
                    var result = await command.ExecuteScalarAsync();
                    return Convert.ToInt32(result) > 0;
                }
            }
        }

        public async Task UpdateLastLoginAsync(int userId)
        {
            var query = "UPDATE CIHAZKAYITUSERS SET LASTLOGINDATE = SYSDATE WHERE ID = :userId";

            using (var connection = _dbManager.GetConnection())
            {
                await connection.OpenAsync();
                using (var command = new OracleCommand(query, connection))
                {
                    command.Parameters.Add(new OracleParameter("userId", OracleDbType.Int32) { Value = userId });
                    await command.ExecuteNonQueryAsync();
                }
            }
        }
    }
}