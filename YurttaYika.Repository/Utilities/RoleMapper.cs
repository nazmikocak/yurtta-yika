using YurttaYika.Entity.Models;
using Microsoft.Data.SqlClient;

namespace YurttaYika.Repository.Utilities
{
    public static class RoleMapper
    {
        public static Role MapToRole(SqlDataReader reader)
        {
            return new Role
            {
                RoleId = Convert.ToInt32(reader["RoleId"]),
                RoleName = reader["RoleName"].ToString()!
            };
        }
    }
}