using System;
using System.Collections.Generic;
using System.Text;

namespace PGMS_Data
{
    internal static class DbConfig
    {
        // One place to change if the server or database name ever changes.
        public const string ConnectionString =
            "Server=localhost;Port=3306;Database=pgms;User ID=root;Password=;SslMode=None;";
    }
}