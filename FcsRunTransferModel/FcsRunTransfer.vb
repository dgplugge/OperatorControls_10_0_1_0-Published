Public Class FcsRunTransfer

    Private mFcsRunSourcePath As String
    Public ReadOnly Property FcsRunSourcePath() As String
        Get
            Return mFcsRunSourcePath
        End Get
    End Property

    Private Sub GetUploadList()


    End Sub

    Public Sub New(path As String)

        mFcsRunSourcePath = path

    End Sub

End Class
