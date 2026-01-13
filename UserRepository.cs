using Microsoft.Data.SqlClient;
using System.Data;

namespace SafeVault;

public class UserRepository
{
    public SqlCommand GetUserByUsernameCommand(string? username)
    {
        var cmd = new SqlCommand("SELECT UserID, Username, Email FROM Users WHERE Username = @username");
        var param = new SqlParameter("@username", SqlDbType.NVarChar, 100)
        {
            Value = username ?? (object)DBNull.Value
        };
        cmd.Parameters.Add(param);
        return cmd;
    }
}
