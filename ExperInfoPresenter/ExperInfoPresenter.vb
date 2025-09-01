Imports DivaArchiveModel

Public Class ExperInfoPresenter

    Private mMainExperInfoView = Nothing
    Public ReadOnly Property MainExperInfoView() As ExperInfoView.MainExperInfoView
        Get
            If mMainExperInfoView Is Nothing Then mMainExperInfoView = New ExperInfoView.MainExperInfoView
            Return mMainExperInfoView
        End Get
    End Property

    Public Sub OpenPresenter()

        AddHandler MainExperInfoView.LoadEvent, AddressOf ExperInfoViewLoadEventHandler
        AddHandler MainExperInfoView.SelectDivaPathEvent, AddressOf ExperInfoViewSelectDivaPathEventHandler
        MainExperInfoView.OpenForm()

    End Sub

    Private mExperInfo As ExperInfoModel.ExperInfo
    Public Property ExperInfo() As ExperInfoModel.ExperInfo
        Get
            Return mExperInfo
        End Get
        Set(ByVal value As ExperInfoModel.ExperInfo)
            mExperInfo = value
        End Set
    End Property


    Private mScanThread As Threading.Thread
    Public ReadOnly Property ScanThread() As Threading.Thread
        Get
            Return mScanThread
        End Get
    End Property

    Public Event DisplayEvent()

    Public Sub LaunchExperInfoThread()

        mScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ExperInfoThread))
        mScanThread.Name = "StartBackup"

        mScanThread.Start()

    End Sub

    Private Sub ExperInfoThread()

        MainExperInfoView.Form.ReflectCurrentDivaPath()

        ExperInfo = New ExperInfoModel.ExperInfo(MainExperInfoView.CurrentDivaPath)


        Dim ExperInfoDataTable = New DataTable("Exper Info")

        Dim mycol As DataColumn
        mycol = New DataColumn("Name")
        ExperInfoDataTable.Columns.Add(mycol)
        mycol = New DataColumn("Value")
        ExperInfoDataTable.Columns.Add(mycol)

        Dim myRow As DataRow

        myRow = ExperInfoDataTable.NewRow()
        myRow.Item(0) = "DateYYYYMMDD"
        myRow.Item(1) = ExperInfo.DivaTime.YYYYMMDD
        ExperInfoDataTable.Rows.Add(myRow)
        myRow = ExperInfoDataTable.NewRow()
        myRow.Item(0) = "SerialNumber"
        myRow.Item(1) = ExperInfo.DivaTime.SerialNumber
        ExperInfoDataTable.Rows.Add(myRow)
        myRow = ExperInfoDataTable.NewRow()
        myRow.Item(0) = "ExperChecksumString"
        myRow.Item(1) = ExperInfo.DivaExper.Checksum
        ExperInfoDataTable.Rows.Add(myRow)
        myRow = ExperInfoDataTable.NewRow()
        myRow.Item(0) = "StartTime"
        myRow.Item(1) = ExperInfo.DivaTime.StartTime
        ExperInfoDataTable.Rows.Add(myRow)
        myRow = ExperInfoDataTable.NewRow()
        myRow.Item(0) = "EndTime"
        myRow.Item(1) = ExperInfo.DivaTime.EndTime
        ExperInfoDataTable.Rows.Add(myRow)
        myRow = ExperInfoDataTable.NewRow()
        myRow.Item(0) = "DivaDate"
        myRow.Item(1) = ExperInfo.DivaTime.DivaDate
        ExperInfoDataTable.Rows.Add(myRow)

        MainExperInfoView.ExperInfoDataTable = ExperInfoDataTable

        Dim info2 = ExperInfo.DivaTime.YYYYMMDD
        Dim info3 = ExperInfo.DivaTime.SerialNumber

        Dim info5 = ExperInfo.DivaTime.DurationSeconds

        Dim info7 = ExperInfo.DivaTime.HHMMFormat

        Dim info8 = ExperInfo.DivaTime.DivaDate

        Dim info10 = ExperInfo.DivaExper.Checksum
        Dim info11 = ExperInfo.DivaExper.ChecksumByteArray
        Dim info12 = ExperInfo.DivaExper.ExperDiskSpace

        Dim info14 = ExperInfo.DivaTime.StartTime
        Dim info15 = ExperInfo.DivaTime.EndTime

        RaiseEvent DisplayEvent()

    End Sub

    Private Sub ExperInfoViewSelectDivaPathEventHandler()

        MainExperInfoView.Form.ReflectCurrentDivaPath()

        AddHandler DisplayEvent, AddressOf DisplayEventHandler

        LaunchExperInfoThread()

    End Sub

    Private Sub DisplayEventHandler()

        MainExperInfoView.Form.ReflectExperInfoDataTable()

    End Sub

    Private Sub ExperInfoViewLoadEventHandler()



    End Sub

End Class
