Public Class ExcelExportPresenter

    Private mExcelExportView = Nothing
    Public ReadOnly Property ExcelExportView() As ExcelExportView.ExcelExportView
        Get
            If mExcelExportView Is Nothing Then mExcelExportView = New ExcelExportView.ExcelExportView
            Return mExcelExportView
        End Get
    End Property

    Private mYearList As List(Of String)
    Public ReadOnly Property YearList() As List(Of String)
        Get
            If mYearList Is Nothing Then
                mYearList = New List(Of String)
                mYearList.Add("2018")
                mYearList.Add("2019")
                mYearList.Add("2020")
                mYearList.Add("2021")
                mYearList.Add("2022")
            End If
            Return mYearList
        End Get
    End Property

    Public Sub OpenPresenter()

        ExcelExportView.Filename = "Diva Info"

        AddHandler ExcelExportView.LoadEvent, AddressOf ExcelExportViewTriggerLoadEventHandler
        AddHandler ExcelExportView.ExportEvent, AddressOf ExcelExportViewTriggerExportEventHandler
        AddHandler ExcelExportView.SelectYearEvent, AddressOf ExcelExportViewTriggerSelectYearEventHandler

        ExcelExportView.YearList = YearList

        ExcelExportView.OpenForm()

    End Sub

    Private Sub ExcelExportViewTriggerSelectYearEventHandler()

        ExcelExportView.Form.ReflectFilenamme()

        DatabaseExport = New ExcelModel.FullFcsRunsTableExport(ExcelExportView.CurrentYear)
        ExcelExportView.MyDataTable = DatabaseExport.DivaDataTable
        ExcelExportView.Form.ReflectDataTable()

        ExcelExportView.Status = DatabaseExport.Status
        ExcelExportView.Form.ReflectStatus()

    End Sub

    Private Sub ExcelExportViewTriggerExportEventHandler()

        DatabaseExport.Filename = String.Format("{0}.xlsx", ExcelExportView.Filename)
        ExcelExportView.Status.Add(String.Format("Loading {0}...", DatabaseExport.Filename))
        ExcelExportView.Form.ReflectStatus()

        DatabaseExport.Save()

        ExcelExportView.Status = DatabaseExport.Status
        ExcelExportView.Form.ReflectStatus()

    End Sub

    Private mDatabaseExport As ExcelModel.FullFcsRunsTableExport
    Public Property DatabaseExport() As ExcelModel.FullFcsRunsTableExport
        Get
            Return mDatabaseExport
        End Get
        Set(ByVal value As ExcelModel.FullFcsRunsTableExport)
            mDatabaseExport = value
        End Set
    End Property


    'Private mDatabaseExport As ExcelModel.DatabaseExport
    'Public Property DatabaseExport() As ExcelModel.DatabaseExport
    '    Get
    '        Return mDatabaseExport
    '    End Get
    '    Set(ByVal value As ExcelModel.DatabaseExport)
    '        mDatabaseExport = value
    '    End Set
    'End Property

    Private Sub ExcelExportViewTriggerLoadEventHandler()

        ExcelExportView.Form.ReflectYearList()

    End Sub

End Class
