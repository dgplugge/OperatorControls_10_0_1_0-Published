Imports ValidateArchiveDatabase

Public Class AnalyzeArchive

    Private mArchiveInfo As ValidateArchiveDatabase.ValidateArchiveInfo
    Public ReadOnly Property ArchiveInfo() As ValidateArchiveDatabase.ValidateArchiveInfo
        Get
            Return mArchiveInfo
        End Get
    End Property

    Private mNIHUser = Nothing
    Public ReadOnly Property NIHUser() As String
        Get
            Return mNIHUser
        End Get
    End Property

    Private mRxxxxx = Nothing
    Public ReadOnly Property Rxxxxx() As String
        Get
            Return mRxxxxx
        End Get
    End Property

    Public Sub New(usr As String, run As String)

        mNIHUser = usr
        mRxxxxx = run
        Analyze()

    End Sub

    Private Shared mDivaArchiveLogTableAdapter = Nothing
    Public Shared ReadOnly Property DivaArchiveLogTableAdapter() As ValidateArchiveDataSetTableAdapters.DivaArchiveLogTableAdapter
        Get
            If mDivaArchiveLogTableAdapter Is Nothing Then mDivaArchiveLogTableAdapter = New ValidateArchiveDataSetTableAdapters.DivaArchiveLogTableAdapter
            Return mDivaArchiveLogTableAdapter
        End Get
    End Property

    Private mMissingFlag As Boolean = False
    Public ReadOnly Property MissingFlag() As Boolean
        Get
            Return mMissingFlag
        End Get
    End Property

    Private mSyncFlag As Boolean = False
    Public ReadOnly Property SyncFlag() As Boolean
        Get
            Return mSyncFlag
        End Get
    End Property

    Private mValidFlag As Boolean = False
    Public ReadOnly Property ValidFlag() As Boolean
        Get
            Return mValidFlag
        End Get
    End Property

    Private mServerPathList As List(Of String)
    Public ReadOnly Property ServerPathList() As List(Of String)
        Get
            Return mServerPathList
        End Get
    End Property

    Private mMessage As String = ""
    Public ReadOnly Property Message() As String
        Get
            Return mMessage
        End Get
    End Property

    Private Sub CheckPaths()

        Dim regEx As System.Text.RegularExpressions.Regex = New System.Text.RegularExpressions.Regex(String.Format(".*{0}", "02041777"))
        Dim qry = ServerPathList.Where(Function(item) regEx.IsMatch(item)).ToList

        If qry.Count = 0 Then
            mFlowPath = ""
        Else
            mFlowPath = qry(0).ToString
        End If

        regEx = New System.Text.RegularExpressions.Regex(String.Format(".*{0}", "ncifs-eib-p"))
        qry = ServerPathList.Where(Function(item) regEx.IsMatch(item)).ToList

        If qry.Count = 0 Then
            mIsilonPath = ""
        Else
            mIsilonPath = qry(0).ToString
        End If

    End Sub

    Private mIsilonPath As String
    Public ReadOnly Property IsilonPath() As String
        Get
            Return mIsilonPath
        End Get
    End Property

    Private mFlowPath As String
    Public ReadOnly Property FlowPath() As String
        Get
            Return mFlowPath
        End Get
    End Property

    Private Sub Analyze()

        mServerPathList = (From row In DivaArchiveLogTableAdapter.GetDataByUserRun(NIHUser, Rxxxxx) Select row.ServerPath.Trim).ToList
        Select Case mServerPathList.Count
            Case 0
                mMissingFlag = True
                mMessage = String.Format("{0} {1} Missing", NIHUser, Rxxxxx)
            Case 1
                mSyncFlag = True
                mMessage = String.Format("{0} {1} Synch Required", NIHUser, Rxxxxx)
            Case 2
                mValidFlag = True
                mMessage = String.Format("{0} {1} Valid", NIHUser, Rxxxxx)
        End Select

        CheckPaths()

    End Sub

End Class
