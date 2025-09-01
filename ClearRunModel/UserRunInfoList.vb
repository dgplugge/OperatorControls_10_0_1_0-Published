Imports ClearRunDatabase

Public Class UserRunInfoList

    Public Sub New(user As String, run As String)

        mNihUser = user
        mRxxxxx = run

    End Sub

    Private mNihUser = Nothing
    Public ReadOnly Property NihUser() As String
        Get
            Return mNihUser
        End Get
    End Property

    Private mRxxxxx = Nothing
    Public ReadOnly Property Rxxxxx() As String
        Get
            Return mRxxxxx
        End Get
    End Property

    Private mFcsUploadLogTableAdapter = Nothing
    Public ReadOnly Property FcsUploadLogTableAdapter() As ClearRunDataSetTableAdapters.FcsUploadLogTableAdapter
        Get
            If mFcsUploadLogTableAdapter Is Nothing Then mFcsUploadLogTableAdapter = New ClearRunDataSetTableAdapters.FcsUploadLogTableAdapter
            Return mFcsUploadLogTableAdapter
        End Get
    End Property

    Private Sub RetrieveList()

        mInfoList = (From row In FcsUploadLogTableAdapter.GetDataByUserRun(NihUser, Rxxxxx)
                     Select New UserRunInfo(NihUser, Rxxxxx, row.CheckSum, row.ServerPath)).ToList

    End Sub

    Private mInfoList = Nothing
    Public ReadOnly Property InfoList() As List(Of UserRunInfo)
        Get
            If mInfoList Is Nothing Then RetrieveList()
            Return mInfoList
        End Get
    End Property


End Class
