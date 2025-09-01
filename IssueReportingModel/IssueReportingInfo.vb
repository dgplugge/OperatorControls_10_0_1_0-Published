Public Class IssueReportingInfo

    Private mIssueReportingDatabase = Nothing
    Public ReadOnly Property IssueReportingDatabase() As IssueReportingDatabase.IssueReportingDatabase
        Get
            If mIssueReportingDatabase Is Nothing Then mIssueReportingDatabase = New IssueReportingDatabase.IssueReportingDatabase
            Return mIssueReportingDatabase
        End Get
    End Property

    Private mTicketInfo As IssueReportingDatabase.IssueReportingDataSet.IssueReportingLogDataTable
    Public Property TicketInfo() As IssueReportingDatabase.IssueReportingDataSet.IssueReportingLogDataTable
        Get
            Return mTicketInfo
        End Get
        Set(ByVal value As IssueReportingDatabase.IssueReportingDataSet.IssueReportingLogDataTable)
            mTicketInfo = value
        End Set
    End Property

    Private mOriginalInitiator As String
    Public ReadOnly Property OriginalInitiator() As String
        Get
            Return mOriginalInitiator
        End Get
    End Property

    Private mOriginalTitle As String
    Public ReadOnly Property OriginalTitle() As String
        Get
            Return mOriginalTitle
        End Get
    End Property

    Private mFullDescription As String
    Public ReadOnly Property FullDescription() As String
        Get
            Return mFullDescription
        End Get
    End Property

    Private mOriginalDescription As String
    Public ReadOnly Property OriginalDescription() As String
        Get
            Return mOriginalDescription
        End Get
    End Property

    Private mTicketNumber As Integer
    Public ReadOnly Property TicketNumber() As Integer
        Get
            Return mTicketNumber
        End Get
    End Property

    Private mOriginalDateTime As DateTime
    Public ReadOnly Property OriginalDateTime() As DateTime
        Get
            Return mOriginalDateTime
        End Get
    End Property

    Public Sub New(ticket As Integer)

        mTicketNumber = ticket
        TicketInfo = IssueReportingDatabase.IssueReportingTableAdapter.GetDataByTicketNumber(ticket)
        Dim info = TicketInfo.Rows(0)
        mOriginalInitiator = DirectCast(TicketInfo.Rows(0), IssueReportingDatabase.IssueReportingDataSet.IssueReportingLogRow).Initiator.Trim
        mOriginalTitle = DirectCast(TicketInfo.Rows(0), IssueReportingDatabase.IssueReportingDataSet.IssueReportingLogRow).IssueTitle.Trim
        mOriginalDateTime = DirectCast(TicketInfo.Rows(0), IssueReportingDatabase.IssueReportingDataSet.IssueReportingLogRow).InitialDateTime
        mOriginalDescription = DirectCast(TicketInfo.Rows(0), IssueReportingDatabase.IssueReportingDataSet.IssueReportingLogRow).IssueDescription.Trim

        mFullDescription = DirectCast(TicketInfo.Rows(0), IssueReportingDatabase.IssueReportingDataSet.IssueReportingLogRow).Initiator
        mFullDescription += vbNewLine
        mFullDescription += DirectCast(TicketInfo.Rows(0), IssueReportingDatabase.IssueReportingDataSet.IssueReportingLogRow).IssueDescription
        mFullDescription += vbNewLine
        For idx = 1 To TicketInfo.Rows.Count - 1
            Try
                Dim user = DirectCast(TicketInfo.Rows(idx), IssueReportingDatabase.IssueReportingDataSet.IssueReportingLogRow).Commenter
                mFullDescription += String.Format("{0}:", user)
                mFullDescription += vbNewLine
            Catch ex As Exception

            End Try
            mFullDescription += DirectCast(TicketInfo.Rows(idx), IssueReportingDatabase.IssueReportingDataSet.IssueReportingLogRow).NewComment.Trim
            mFullDescription += vbNewLine
        Next

    End Sub

End Class
