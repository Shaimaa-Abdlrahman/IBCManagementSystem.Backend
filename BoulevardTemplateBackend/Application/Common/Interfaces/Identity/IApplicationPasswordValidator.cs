using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Models;
using Application.Common.Models.Identity;

namespace Application.Common.Interfaces.Identity
{
    public interface IApplicationPasswordValidator
    {
        public Task<Result> ValidatePassword(string userId, string password);
    }
}
