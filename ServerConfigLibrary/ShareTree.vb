Public Class ShareTree

    Public Sub New()



    End Sub

    Private Sub ScanShares()

        mCompleteShareList = ServerConfigLibrary.ServerDiskInfo.ShareList

    End Sub

    Private mCompleteShareList = Nothing
    Public ReadOnly Property CompleteShareList() As ArrayList
        Get
            If mCompleteShareList Is Nothing Then ScanShares()
            Return mCompleteShareList
        End Get
    End Property

End Class
