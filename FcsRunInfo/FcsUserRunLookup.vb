Imports ServerDataStorageDatabase

Public Class FcsUserRunLookup

    Private mFullRunPath As String
    Public ReadOnly Property FullRunPath() As String
        Get
            Return mFullRunPath
        End Get
    End Property

    Private mFcsRunInfo As FcsRunInfo
    Public Property FcsRunInfo() As FcsRunInfo
        Get
            Return mFcsRunInfo
        End Get
        Set(ByVal value As FcsRunInfo)
            mFcsRunInfo = value
        End Set
    End Property

    Public Sub New(path As String)

        mFullRunPath = path
        FcsRunInfo = New FcsRunInfo(path)

    End Sub

    Private mLocalServerDivaInfoTableAdapter = Nothing
    Public ReadOnly Property LocalServerDivaInfoTableAdapter() As ServerDataStorageDataSetTableAdapters.LocalServerDivaInfoTableAdapter
        Get
            If mLocalServerDivaInfoTableAdapter Is Nothing Then mLocalServerDivaInfoTableAdapter = New ServerDataStorageDataSetTableAdapters.LocalServerDivaInfoTableAdapter
            Return mLocalServerDivaInfoTableAdapter
        End Get
    End Property



End Class
