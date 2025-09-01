Public Class RemovableMediaInfo

    Private mRemovableConfigTableAdapter = Nothing
    Public ReadOnly Property RemovableConfigTableAdapter() As RemovableExperInfoDatabase.RemovableDataSetTableAdapters.RemovableConfigInfoTableAdapter
        Get
            If mRemovableConfigTableAdapter Is Nothing Then mRemovableConfigTableAdapter = New RemovableExperInfoDatabase.RemovableDataSetTableAdapters.RemovableConfigInfoTableAdapter
            Return mRemovableConfigTableAdapter
        End Get
    End Property

    Private mMediaIdent As String
    Public ReadOnly Property MediaIdent() As String
        Get
            Return mMediaIdent
        End Get
    End Property

    Public Sub New(ident As String)

        mMediaIdent = ident

    End Sub

    Private mRemovableInfo As RemovableConfigInfo
    Public Property RemovableInfo() As RemovableConfigInfo
        Get
            Return mRemovableInfo
        End Get
        Set(ByVal value As RemovableConfigInfo)
            mRemovableInfo = value
        End Set
    End Property

    Public Sub GetInfo()

        mRemovableInfo = (From row In RemovableConfigTableAdapter.GetDataByIdent(MediaIdent) Select New RemovableConfigInfo(row.RemovableIdent, row.RemovableSerialNumber, row.RemovableLabel, row.LoadPath)).First

    End Sub

End Class
