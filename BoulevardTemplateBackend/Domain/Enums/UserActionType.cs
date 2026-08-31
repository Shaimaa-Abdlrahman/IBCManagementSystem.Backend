using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Enums
{
    public enum UserActionType
    {
        Login,
        Logout,
        Open,
        Create,
        CreateBulk,
        Update,
        UpdateBulk,
        Delete,
        DeleteBulk,
        Restore,
        Sort,
        ExportExcel,
        ExportPdf
    }
}
