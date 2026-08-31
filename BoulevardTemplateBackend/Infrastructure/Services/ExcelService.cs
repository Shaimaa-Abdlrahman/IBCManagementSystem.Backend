using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Extensions;
using Application.Common.Interfaces.Identity;
using Application.Common.Interfaces.IRepositories;
using Application.Common.Interfaces.Services;
using Domain.Enums;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using static Application.Utilities.NotificationConsistent;

namespace Infrastructure.Services
{
    public class ExcelService : IExcelService
    {
        /*
        public async Task<byte[]> ExportWarehouses()
        {
            var warehouses = await _warehouseRepository.GetAll()
                .Select(w => new
                {
                    Code = w.Code,
                    Name = w.Name
                })
                .ToListAsync();
            //string rootPath = _webHostEnvironment.WebRootPath;
            //var file = new FileInfo(Path.Combine(rootPath,"Warehouses.xlsx"));
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add(Name: "Warehouses Report");
            var range = worksheet.Cells["A1"].LoadFromCollection(warehouses, true);
            range.AutoFitColumns();

            //await package.SaveAsync();
            using var memoryStream = new MemoryStream();
            package.SaveAs(memoryStream);
            package.Dispose();
            return memoryStream.ToArray();
        }

        public async Task<byte[]> ExportStateOfProducts()
        {
            var stateOfProducts = await _stateOfProductRepository.GetAll()
            .Include(sop => sop.Warehouses)
            .Select(sop => new
            {
                //Id = sop.Id,
                Name = sop.Name,
                Code = sop.Code,
                Raw_Material = sop.IsRawMaterial ? "Yes" : "No",
                Fixed_Formula_Quantity = sop.IsFixedFormulaQuantity ? "Yes" : "No",
                Warehouses_Names = string.Join(",", sop.Warehouses.Select(w => w.Name).ToList())// flatten list
            })
            .ToListAsync();
            //string rootPath = _webHostEnvironment.WebRootPath;
            //var file = new FileInfo(Path.Combine(rootPath, "StateOfProducts.xlsx"));
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add(Name: "StateOfProducts Report");
            var range = worksheet.Cells["A1"].LoadFromCollection(stateOfProducts, true);
            range.AutoFitColumns();

            //await package.SaveAsync();
            using var memoryStream = new MemoryStream();
            package.SaveAs(memoryStream);
            package.Dispose();
            return memoryStream.ToArray();
        }
        */
    }
}
