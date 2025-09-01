Public Class LocalDivaConfig

    Private Shared mDVDRoot = Nothing
    Public Shared Property DVDRoot As String
        Get
            If mDVDRoot Is Nothing Then
                If LocalConfigDatabase.LocalConfig.KeyExists("DVDRoot") Then
                    mDVDRoot = LocalConfigDatabase.LocalConfig.GetValue("DVDRoot")
                Else
                    mDVDRoot = "D:\DVDRoot"
                End If
                LocalConfigDatabase.LocalConfig.SetKey("DVDRoot", mDVDRoot)
            End If
            Return mDVDRoot
        End Get
        Set(ByVal value As String)
            mDVDRoot = value
            LocalConfigDatabase.LocalConfig.SetKey("DVDRoot", value)
        End Set
    End Property

End Class
