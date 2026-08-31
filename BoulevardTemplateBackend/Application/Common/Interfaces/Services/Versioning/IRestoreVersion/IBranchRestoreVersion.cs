using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models.MongoModels;

namespace Application.Common.Interfaces.Services.Versioning.IRestoreVersion
{
    public interface IBranchRestoreVersion
    {
        public Task RestoreVersionAsync(VersionModel version);

    }
}
