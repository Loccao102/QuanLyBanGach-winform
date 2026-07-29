using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Cell = DocumentFormat.OpenXml.Spreadsheet.Cell;

namespace BanGachApp.Services;

public static class ExcelExportService
{
    public static void ExportDataGridView(DataGridView dgv, string filePath)
    {
        using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook))
        {
            WorkbookPart workbookpart = spreadsheetDocument.AddWorkbookPart();
            workbookpart.Workbook = new Workbook();

            WorksheetPart worksheetPart = workbookpart.AddNewPart<WorksheetPart>();
            var sheetData = new SheetData();
            worksheetPart.Worksheet = new Worksheet(sheetData);

            Sheets sheets = spreadsheetDocument.WorkbookPart.Workbook.AppendChild(new Sheets());
            Sheet sheet = new Sheet()
            {
                Id = spreadsheetDocument.WorkbookPart.GetIdOfPart(worksheetPart),
                SheetId = 1,
                Name = "ExportedData"
            };
            sheets.Append(sheet);

            // Add Header Row
            Row headerRow = new Row();
            foreach (DataGridViewColumn column in dgv.Columns)
            {
                if (column.Visible)
                {
                    Cell cell = new Cell
                    {
                        DataType = CellValues.String,
                        CellValue = new CellValue(column.HeaderText)
                    };
                    headerRow.AppendChild(cell);
                }
            }
            sheetData.AppendChild(headerRow);

            // Add Data Rows
            foreach (DataGridViewRow dgvRow in dgv.Rows)
            {
                if (dgvRow.IsNewRow) continue;

                Row row = new Row();
                foreach (DataGridViewCell dgvCell in dgvRow.Cells)
                {
                    if (dgv.Columns[dgvCell.ColumnIndex].Visible)
                    {
                        string cellValue = dgvCell.Value?.ToString() ?? "";
                        Cell cell = new Cell
                        {
                            DataType = CellValues.String,
                            CellValue = new CellValue(cellValue)
                        };
                        row.AppendChild(cell);
                    }
                }
                sheetData.AppendChild(row);
            }
            
            workbookpart.Workbook.Save();
        }
    }
}
