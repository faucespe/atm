# command to run: .\atm_api\DbScaffol.ps1

Scaffold-DbContext "Name=AtmDb" Microsoft.EntityFrameworkCore.SqlServer -Context AtmDb -ContextDir Data -OutPutDir Data\Models -Force -NoPluralize