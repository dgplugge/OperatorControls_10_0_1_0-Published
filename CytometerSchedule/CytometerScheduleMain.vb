Module CytometerScheduleMain

    Private mCytometerSchedulePresenter = Nothing
    Public ReadOnly Property CytometerSchedulePresenter() As CytometerSchedulePresenter.CytometerSchedulePresenter
        Get
            If mCytometerSchedulePresenter Is Nothing Then mCytometerSchedulePresenter = New CytometerSchedulePresenter.CytometerSchedulePresenter
            Return mCytometerSchedulePresenter
        End Get
    End Property

    Private mExcelTable As AppointmentScheduleOffice.ExcelTable
    Public Property ExcelTable() As AppointmentScheduleOffice.ExcelTable
        Get
            Return mExcelTable
        End Get
        Set(ByVal value As AppointmentScheduleOffice.ExcelTable)
            mExcelTable = value
        End Set
    End Property

    Private mCytoScheduleExcel As CytometerScheduleSwiftExcel.CytometerScheduleExcel
    Public Property CytoScheduleExcel() As CytometerScheduleSwiftExcel.CytometerScheduleExcel
        Get
            Return mCytoScheduleExcel
        End Get
        Set(ByVal value As CytometerScheduleSwiftExcel.CytometerScheduleExcel)
            mCytoScheduleExcel = value
        End Set
    End Property

    Private mBeginningOfWeek = Nothing
    Public ReadOnly Property BeginningofWeek() As Date
        Get
            If mBeginningOfWeek Is Nothing Then
                mBeginningOfWeek = DateTime.Today.AddDays(-1 * CInt(DateTime.Today.DayOfWeek))
            End If
            Return mBeginningOfWeek
        End Get
    End Property

    Private mEPPlusExcel As CytometerScheduleEPPlus.CytometerScheduleExcel
    Public Property EPPlusExcel() As CytometerScheduleEPPlus.CytometerScheduleExcel
        Get
            Return mEPPlusExcel
        End Get
        Set(ByVal value As CytometerScheduleEPPlus.CytometerScheduleExcel)
            mEPPlusExcel = value
        End Set
    End Property

    Private mNotifyPresenter = Nothing
    Public ReadOnly Property NotifyPresenter() As CytometerSchedulePresenter.NotifyPresenter
        Get
            If mNotifyPresenter Is Nothing Then mNotifyPresenter = New CytometerSchedulePresenter.NotifyPresenter
            Return mNotifyPresenter
        End Get
    End Property

    Public Sub Main()

        '        NotifyPresenter.OpenPresenter()

        CytometerSchedulePresenter.OpenPresenter()
        EPPlusExcel = New CytometerScheduleEPPlus.CytometerScheduleExcel(BeginningofWeek, BeginningofWeek.AddDays(21))

        EPPlusExcel.AppointmentSchedulePath = CytometerScheduleModel.AppointmentSettings.LocalPath

        EPPlusExcel.Save()
        Dim info = EPPlusExcel.Status
        Dim info2 = info

    End Sub

End Module
