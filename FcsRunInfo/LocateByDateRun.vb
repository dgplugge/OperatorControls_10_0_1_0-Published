Imports ServerDataStorageDatabase

Public Class LocateByDateRun

    Private mRunDateTime As DateTime
    Public ReadOnly Property RunDateTime() As DateTime
        Get
            Return mRunDateTime
        End Get
    End Property

    Private mCytometer As String
    Public ReadOnly Property Cytometer() As String
        Get
            Return mCytometer
        End Get
    End Property

    Private mYYYYMMDD = Nothing
    Public ReadOnly Property YYYYMMDD() As String
        Get
            If mYYYYMMDD Is Nothing Then mYYYYMMDD = Format(RunDateTime, "yyyyMMdd")
            Return mYYYYMMDD

        End Get
    End Property

    Private mRxxxxx As String
    Public ReadOnly Property Rxxxxx() As String
        Get
            Return mRxxxxx
        End Get
    End Property

    Public Sub New(dattim As DateTime, Run As String)

        mRunDateTime = dattim
        mRxxxxx = Run

    End Sub

    Public Sub New(dattim As DateTime, Run As String, machine As String)

        mRunDateTime = dattim
        mRxxxxx = Run
        mCytometer = machine

    End Sub

    Private Shared mNihUserList = Nothing
    Public Shared ReadOnly Property NihUserList() As List(Of String)
        Get
            If mNihUserList Is Nothing Then mNihUserList = FlowLabGroupDatabase.FlowLabGroup.UserList
            Return mNihUserList
        End Get
    End Property

    Private mLocalServerDivaInfoTableAdapter = Nothing
    Public ReadOnly Property LocalServerDivaInfoTableAdapter() As ServerDataStorageDataSetTableAdapters.LocalServerDivaInfoTableAdapter
        Get
            If mLocalServerDivaInfoTableAdapter Is Nothing Then mLocalServerDivaInfoTableAdapter = New ServerDataStorageDataSetTableAdapters.LocalServerDivaInfoTableAdapter
            Return mLocalServerDivaInfoTableAdapter
        End Get
    End Property

    Private mNINUser As String = ""
    Public ReadOnly Property NINUser() As String
        Get
            Return mNINUser
        End Get
    End Property

    Private mNINUserFound As Boolean = False
    Public ReadOnly Property NINUserFound() As Boolean
        Get
            Return mNINUserFound
        End Get
    End Property

    Public Function FindDateRun() As Integer

        ' make sure username is in NIH list
        FindDateRun = -1
        Try
            Dim info = (From row In LocalServerDivaInfoTableAdapter.GetDataByYYYYMMDDRxxxxx(YYYYMMDD, Rxxxxx) Select row.AssignedUserFlag, row.AssignedUser, row.Cytometer Distinct).ToList
            FindDateRun = info.Count
            If info.Count = 1 Then
                If NihUserList.Contains(info(0).AssignedUser) Then
                    mNINUserFound = True
                    mNINUser = info(0).AssignedUser
                End If
            End If
        Catch ex As Exception
            FindDateRun = -1
        End Try

    End Function

End Class
