Public Class ManifestInfoCollection

    Public Sub New(lst As List(Of String))

        mAvailableClickOnceUNCs = lst

    End Sub

    Private mAvailableClickOnceUNCs As List(Of String)
    Public ReadOnly Property AvailableClickOnceUNCs() As List(Of String)
        Get
            Return mAvailableClickOnceUNCs
        End Get
    End Property

    Private mManifestInfoList = Nothing
    Public ReadOnly Property ManifestInfoList() As List(Of ManifestInfo)
        Get
            If mManifestInfoList Is Nothing Then ScanAvailableClickOnce()
            Return mManifestInfoList
        End Get
    End Property

    Private Sub ScanAvailableClickOnce()

        mManifestInfoList = New List(Of ManifestInfo)
        For Each item In AvailableClickOnceUNCs
            Dim maninfo = New ManifestInfo(item)
            If maninfo.Valid Then
                mManifestInfoList.add(maninfo)
            End If
        Next

    End Sub


End Class
