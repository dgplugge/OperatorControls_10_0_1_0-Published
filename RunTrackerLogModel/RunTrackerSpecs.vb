Public Class RunTrackerSpecs

    Private Shared mRemoteDatabase = Nothing
    Public Shared ReadOnly Property RemoteDatabase() As String
        Get
            If mRemoteDatabase Is Nothing Then mRemoteDatabase = "\\Nci-01855598\Upload\Reserve\Database\ReserveRuns.xml"
            Return mRemoteDatabase
        End Get
    End Property

End Class
