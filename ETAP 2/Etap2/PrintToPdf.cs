using System;
using System.Diagnostics;
using System.Drawing.Printing;
using System.IO;
using Microsoft.Reporting.WinForms;

public static class ReportPrinter
{
    public static void PrintToPdf(ReportViewer viewer, string outputPath)
    {
        var printDoc = new PrintDocument();
        printDoc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
        printDoc.PrinterSettings.PrintToFile = true;
        printDoc.PrinterSettings.PrintFileName = outputPath;

        viewer.PrintDialog();
    }
}
