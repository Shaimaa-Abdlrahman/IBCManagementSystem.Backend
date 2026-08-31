
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Extensions;
using Application.Common.Interfaces.Identity;
using Application.Common.Interfaces.IRepositories;
using Application.Common.Interfaces.Services;
using Domain.Enums;
using Infrastructure.Repositories;
using iText.Kernel.Colors;
using iText.Kernel.Geom;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using static Application.Utilities.NotificationConsistent;




namespace Infrastructure.Services
{
    public class PDFService : IPDFService
    {

        /*
        public async Task<byte[]> ExportBranches(string? sorts = null, Guid? parentBranchId = null, string? searchText = null)
        {
            var branches = _branchRepository.GetAllWithParentAsQueryable();

            if (parentBranchId != null)
                branches = branches.Where(b => b.ParentBranchId == parentBranchId || b.Id == parentBranchId);

            if (!string.IsNullOrWhiteSpace(searchText))
                branches = branches.Where(x => x.Name.ToLower().Contains(searchText.ToLower()) || x.Code.ToLower().Contains(searchText.ToLower()));

            var data = await branches
                .Include(b => b.ParentBranch)
                .Select(t => new
                {
                    Name = t.Name,
                    Code = t.Code,
                    Parent_Branch_Name = t.ParentBranch.Name,
                    Parent_Branch_Code = t.ParentBranch.Code
                })
                .OrderBy(sorts)
                .ToListAsync();

            try
            {
                using (MemoryStream stream = new MemoryStream())
                {
                    PdfWriter writer = new PdfWriter(stream);
                    PdfDocument pdfDoc = new PdfDocument(writer);
                    Document document = new Document(pdfDoc, PageSize.A4);

                    Table table = new Table(4, false);

                    Cell cell11 = new Cell(1, 1)
                      .SetBackgroundColor(ColorConstants.GRAY)
                      .SetTextAlignment(TextAlignment.CENTER)
                      .Add(new Paragraph("Code"));

                    Cell cell12 = new Cell(1, 1)
                      .SetBackgroundColor(ColorConstants.GRAY)
                      .SetTextAlignment(TextAlignment.CENTER)
                      .Add(new Paragraph("Name"));

                    Cell cell13 = new Cell(1, 1)
                      .SetBackgroundColor(ColorConstants.GRAY)
                      .SetTextAlignment(TextAlignment.CENTER)
                      .Add(new Paragraph("Parent Branch Name"));

                    Cell cell14 = new Cell(1, 1)
                      .SetBackgroundColor(ColorConstants.GRAY)
                      .SetTextAlignment(TextAlignment.CENTER)
                      .Add(new Paragraph("Parent Branch Code"));

                    table.AddCell(cell11);
                    table.AddCell(cell12);
                    table.AddCell(cell13);
                    table.AddCell(cell14);

                    foreach (var item in data)
                    {
                        Cell codeCell = new Cell(1, 1).
                        SetBackgroundColor(ColorConstants.WHITE).
                        SetTextAlignment(TextAlignment.CENTER).
                        Add(new Paragraph(item.Code));

                        Cell nameCell = new Cell(1, 1).
                            SetBackgroundColor(ColorConstants.WHITE).
                            SetTextAlignment(TextAlignment.CENTER).
                            Add(new Paragraph(item.Name));

                        Cell parentNameCell = new Cell(1, 1).
                            SetBackgroundColor(ColorConstants.WHITE).
                            SetTextAlignment(TextAlignment.CENTER).
                            Add(new Paragraph(item.Parent_Branch_Name != null ? item.Parent_Branch_Name : ""));

                        Cell parentCodeCell = new Cell(1, 1).
                            SetBackgroundColor(ColorConstants.WHITE).
                            SetTextAlignment(TextAlignment.CENTER).
                            Add(new Paragraph(item.Parent_Branch_Code != null ? item.Parent_Branch_Code : ""));

                        table.AddCell(codeCell);
                        table.AddCell(nameCell);
                        table.AddCell(parentNameCell);
                        table.AddCell(parentCodeCell);
                    }

                    // Add the table to the document
                    document.Add(table);

                    // Close the Document
                    document.Close();
                    // Convert stream to byte array return it
                    return stream.ToArray();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public async Task<byte[]> ExportColorLabels(ReferenceType referenceType)
        {
            var colorLabels = await _colorLabelRepository.GetAll().Where(c => c.ReferenceType == (int)referenceType)
            .Select(t => new
            {
                Name = t.Name,
                Description = t.Description,
                Reference_Type = ((ReferenceType)t.ReferenceType).ToString()
            })
            .ToListAsync();
            try
            {
                using (MemoryStream stream = new MemoryStream())
                {
                    PdfWriter writer = new PdfWriter(stream);
                    PdfDocument pdfDoc = new PdfDocument(writer);
                    Document document = new Document(pdfDoc, PageSize.A4);

                    Table table = new Table(3, false);
                    Cell cell11 = new Cell(1, 1)
                      .SetBackgroundColor(ColorConstants.GRAY)
                      .SetTextAlignment(TextAlignment.CENTER)
                      .Add(new Paragraph("Name"));
                    Cell cell12 = new Cell(1, 1)
                      .SetBackgroundColor(ColorConstants.GRAY)
                      .SetTextAlignment(TextAlignment.CENTER)
                      .Add(new Paragraph("Description"));
                    Cell cell13 = new Cell(1, 1)
                      .SetBackgroundColor(ColorConstants.GRAY)
                      .SetTextAlignment(TextAlignment.CENTER)
                      .Add(new Paragraph("Reference Type"));
                    table.AddCell(cell11);
                    table.AddCell(cell12);
                    table.AddCell(cell13);
                    foreach (var item in colorLabels)
                    {
                        Cell nameCell = new Cell(1, 1).
                            SetBackgroundColor(ColorConstants.WHITE).
                            SetTextAlignment(TextAlignment.CENTER).
                            Add(new Paragraph(item.Name));
                        Cell descriptionCell = new Cell(1, 1).
                            SetBackgroundColor(ColorConstants.WHITE).
                            SetTextAlignment(TextAlignment.CENTER).
                            Add(new Paragraph(item.Description));
                        Cell referenceTypeCell = new Cell(1, 1).
                            SetBackgroundColor(ColorConstants.WHITE).
                            SetTextAlignment(TextAlignment.CENTER).
                            Add(new Paragraph(item.Reference_Type));
                        table.AddCell(nameCell);
                        table.AddCell(descriptionCell);
                        table.AddCell(referenceTypeCell);
                    }

                    // Add the table to the document
                    document.Add(table);

                    // Close the Document
                    document.Close();
                    // Convert stream to byte array return it
                    return stream.ToArray();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
        */

    }
}
