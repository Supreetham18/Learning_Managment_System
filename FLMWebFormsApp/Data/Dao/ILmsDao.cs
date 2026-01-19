using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FLMWebFormsApp.Data.Dao
{
    internal interface ILmsDao
    {
        int SaveUpdateDelete(object model, string operation);
        DataTable GetAllRecords();
        DataTable GetOneRecord(int id);
    }
}
