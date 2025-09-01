Imports System.IO
Imports OfficeOpenXml

Public Class EPPlusExcel

    Private mExcelPackage As ExcelPackage
    Public Property ExcelPackage() As ExcelPackage
        Get
            Return mExcelPackage
        End Get
        Set(ByVal value As ExcelPackage)
            mExcelPackage = value
        End Set
    End Property

    Private mFilePath = Nothing
    Public ReadOnly Property FilePath() As String
        Get
            If mFilePath Is Nothing Then mFilePath = System.IO.Path.GetDirectoryName(FileSpec)
            Return mFilePath
        End Get
    End Property


    Private mFileSpec As String = "D:\AppointmentSchedule\Cytometer Schedule 2022-09-25 - 2022-10-16.xlsx"
    Public ReadOnly Property FileSpec() As String
        Get
            Return mFileSpec
        End Get
    End Property

    Public Sub New()

    End Sub

    Public Sub New(fil As String)

        mFileSpec = fil

    End Sub

    Private Sub SaveExcel(ByVal fileName As String, ByVal excel As Byte())
        Try
            Dim outputPath As String = fileName
            File.WriteAllBytes(outputPath, excel)
            Console.WriteLine("Saved {0}", fileName)
        Catch ex As Exception
            Console.WriteLine("Failed to save {0}. {1}", fileName, ex.Message)
        End Try
    End Sub

    Public Sub OpenFile()

        ExcelPackage = New ExcelPackage(New FileInfo(FileSpec))
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial
        Dim wb = ExcelPackage.Workbook
        Dim wsc = wb.Worksheets
        Dim nf = System.IO.Path.Combine(FilePath, "George.xlsx")
        Dim ep As ExcelPackage = New ExcelPackage(New FileInfo(nf))
        For Each item In wsc
            Dim info = item.Name
            Dim col = item.Dimension.End.Column
            Dim row = item.Dimension.End.Row
            Dim info5 = item.Cells(1, 1, row, col)
            info5.AutoFilter = True
            ep.Workbook.Worksheets.Add("George")
        Next
        Dim ba = ExcelPackage.GetAsByteArray()
        SaveExcel(nf, ba)

    End Sub

End Class
