Imports OrmCytometerInfoModel.ReserveCytometerDataSetTableAdapters

Public Class frmSchedule

    Private mScheduleView = Nothing
    Public ReadOnly Property ScheduleView As ScheduleView
        Get
            If mScheduleView Is Nothing Then mScheduleView = New ScheduleView
            Return mScheduleView
        End Get
    End Property

    Public Sub New(view As ScheduleView)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        mScheduleView = view

    End Sub
    Private Sub cmdClose_Click(sender As Object, e As EventArgs) Handles cmdClose.Click

        Me.Close()

    End Sub

    Private Sub frmSchedule_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'ActiveReservedRunsTableAdapter = New ActiveReservedRunsTableAdapter
        'Dim FcsWatcherLogRows = ActiveReservedRunsTableAdapter.GetDataByReserveJoinCyto
        'Dim FcsWatcherLogPathList = (From row In FcsWatcherLogRows Select row.Table).ToList

        ScheduleView.TriggerLoadEvent()
        dgvActiveReserve.DataSource = Me.TestCytoReserveTableAdapter1.GetData
        dgvActiveReserve.Refresh()

    End Sub

End Class