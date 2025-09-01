Public Class FcsRunCompareLists

    Private mScannedRunList As List(Of String)
    Public Property ScannedRunList() As List(Of String)
        Get
            Return mScannedRunList
        End Get
        Set(ByVal value As List(Of String))
            mScannedRunList = value
        End Set
    End Property

    Private mStoredList As List(Of String)
    Public Property StoredList() As List(Of String)
        Get
            Return mStoredList
        End Get
        Set(ByVal value As List(Of String))
            mStoredList = value
        End Set
    End Property

    Public Sub New()



    End Sub

    Private Sub CompareLists()

        mMissingRunList = New List(Of String)
        For Each item In ScannedRunList
            If Not StoredList.Contains(item) Then mMissingRunList.add(item)
        Next

    End Sub

    Private mMissingRunList = Nothing
    Public ReadOnly Property MissingRunList() As List(Of String)
        Get
            If mMissingRunList Is Nothing Then CompareLists()
            Return mMissingRunList
        End Get
    End Property

End Class
