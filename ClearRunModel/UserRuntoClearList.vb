Imports ClearRunDatabase

Public Class UserRuntoClearList

    Private mUsername As String
    Public ReadOnly Property Username() As String
        Get
            Return mUsername
        End Get
    End Property

    Public Sub New(user As String)

        mUsername = user

    End Sub

    Private mFcsUploadLogTableAdapter = Nothing
    Public ReadOnly Property FcsUploadLogTableAdapter() As ClearRunDataSetTableAdapters.FcsUploadLogTableAdapter
        Get
            If mFcsUploadLogTableAdapter Is Nothing Then mFcsUploadLogTableAdapter = New ClearRunDataSetTableAdapters.FcsUploadLogTableAdapter
            Return mFcsUploadLogTableAdapter
        End Get
    End Property

    Private mUserRunList = Nothing
    Public ReadOnly Property UserRunList() As List(Of String)
        Get
            If mUserRunList Is Nothing Then RetrieveRunList()
            Return mUserRunList
        End Get
    End Property

    Private Sub RetrieveRunList()

        mUserRunList = (From row In FcsUploadLogTableAdapter.GetDataByUser(Username) Select row.Rxxxxx Distinct Order By Rxxxxx Descending).ToList

    End Sub

End Class
