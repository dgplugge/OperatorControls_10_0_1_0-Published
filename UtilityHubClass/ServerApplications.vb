Public Class ServerApplications

    Private mApplicationRoot As String = "\\NCI-01855598.nih.gov\www\BetaDistribution\Application Files"
    Public ReadOnly Property ApplicationRoot() As String
        Get
            Return mApplicationRoot
        End Get
    End Property

    Private mWildName As String
    Public Property WildName() As String
        Get
            Return mWildName
        End Get
        Set(ByVal value As String)
            mWildResults = Nothing
            mWildName = value
        End Set
    End Property

    Private mWildDates = Nothing
    Public ReadOnly Property WildDates() As ArrayList
        Get
            If mWildDates Is Nothing Then FilterResults()
            Return mWildDates
        End Get
    End Property

    Private Sub FilterResults()

        mWildDates = New ArrayList
        mWildResults = New ArrayList
        For idx = 0 To FullAppList.Count - 1
            Dim fold = FullAppList(idx)
            If fold.ToString.ToLower.Contains(WildName.ToLower) Then
                mWildResults.add(fold)
                mWildDates.add(FullAppDateList(idx))
            End If
        Next

    End Sub

    Private mWildResults = Nothing
    Public ReadOnly Property WildResults() As ArrayList
        Get
            If mWildResults Is Nothing Then FilterResults()
            Return mWildResults
        End Get
    End Property

    Private mFullAppDateList = Nothing
    Public ReadOnly Property FullAppDateList() As ArrayList
        Get
            If mFullAppDateList Is Nothing Then ScanApps()
            Return mFullAppDateList
        End Get
    End Property

    Private Sub ScanApps()

        mFullAppList = New ArrayList
        mFullAppDateList = New ArrayList
        If System.IO.Directory.Exists(ApplicationRoot) Then
            For Each fold In System.IO.Directory.GetDirectories(ApplicationRoot)
                mFullAppList.add(System.IO.Path.GetFileNameWithoutExtension(fold))
                mFullAppDateList.add(System.IO.Directory.GetCreationTime(fold))
            Next
        End If

    End Sub

    Private mFullAppList = Nothing
    Public ReadOnly Property FullAppList() As ArrayList
        Get
            If mFullAppList Is Nothing Then ScanApps()
            Return mFullAppList
        End Get
    End Property

End Class
