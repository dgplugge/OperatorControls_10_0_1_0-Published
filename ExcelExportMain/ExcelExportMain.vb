Module ExcelExportMain

    Private mExcelExportPresenter = Nothing
    Public ReadOnly Property ExcelExportPresenter() As ExcelExportPresenter.ExcelExportPresenter
        Get
            If mExcelExportPresenter Is Nothing Then mExcelExportPresenter = New ExcelExportPresenter.ExcelExportPresenter
            Return mExcelExportPresenter
        End Get
    End Property

    Public Sub Main()

        ExcelExportPresenter.OpenPresenter

    End Sub

End Module
