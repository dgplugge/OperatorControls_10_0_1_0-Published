Public Class IssueReportingDatabase

    Private mIssueReportingTableAdapter As IssueReportingDataSetTableAdapters.IssueReportingLogTableAdapter
    Public ReadOnly Property IssueReportingTableAdapter() As IssueReportingDataSetTableAdapters.IssueReportingLogTableAdapter
        Get
            If mIssueReportingTableAdapter Is Nothing Then mIssueReportingTableAdapter = New IssueReportingDataSetTableAdapters.IssueReportingLogTableAdapter
            Return mIssueReportingTableAdapter
        End Get
    End Property

    Public Class TicketInfo

        Public IssueTitle As String
        Public IssueDesc As String
        Public TicketNumber As Integer

        Public Sub New(tck As Integer, title As String, desc As String)

            IssueTitle = title
            IssueDesc = desc
            TicketNumber = tck

        End Sub

    End Class


    Private Sub TitleScan()

        'Dim all = IssueReportingTableAdapter.GetData

        'mUniqueTitleList = (From p In all
        '                    Group p By p.IssueTitle, p.IssueDescription Into Group
        '                    New IssueInfo(IssueTitle, IssueDescription, Group.Count())Select ).ToList

        'Dim results = IssueReportingTableAdapter.GetData.OrderBy(
        '    Function(l) l.TicketNumber).GroupBy(
        '    Function(l) l.TicketNumber).[Select](
        '    Function(r) r.First).ToList
        mUniqueTitleList = (From row In
                        IssueReportingTableAdapter.GetData.OrderBy(
                            Function(l) l.TicketNumber).GroupBy(
                            Function(l) l.TicketNumber).[Select](
                            Function(r) r.First).ToList
                            Select New TicketInfo(row.TicketNumber, row.IssueDescription, row.IssueTitle)).ToList
        mTicketCount = mUniqueTitleList.Count

    End Sub



    Public Class IssueInfo

        Public IssueTitle As String
        Public IssueDesc As String
        Public IssueCount As Integer

        Public Sub New(title As String, desc As String, cnt As Integer)

            IssueTitle = title
            IssueDesc = desc
            IssueCount = cnt

        End Sub

    End Class

    Private mAllDesc = Nothing
    Public ReadOnly Property AllDesc() As List(Of String)
        Get
            If mAllDesc Is Nothing Then ExtractInfo()
            Return mAllDesc
        End Get
    End Property

    Private mTicketCount = Nothing
    Public ReadOnly Property TicketCount() As Integer
        Get
            If mTicketCount Is Nothing Then TitleScan()
            Return mTicketCount
        End Get
    End Property

    Private Sub ExtractInfo()

        mAllDesc = New List(Of String)
        mAllTitles = New List(Of String)
        For Each item In UniqueTitleList
            mAllDesc.add(item.IssueDesc.Trim)
            mAllTitles.add(item.IssueTitle.Trim)
        Next

    End Sub

    Private mAllTitles = Nothing
    Public ReadOnly Property AllTitles() As List(Of String)
        Get
            If mAllTitles Is Nothing Then ExtractInfo()
            Return mAllTitles
        End Get
    End Property

    Private mUniqueTitleList = Nothing
    Public ReadOnly Property UniqueTitleList() As List(Of TicketInfo)
        Get
            If mUniqueTitleList Is Nothing Then TitleScan()
            Return mUniqueTitleList
        End Get
    End Property

    Public Sub RefreshTitles()

        TitleScan()
        ExtractInfo()

    End Sub

End Class
