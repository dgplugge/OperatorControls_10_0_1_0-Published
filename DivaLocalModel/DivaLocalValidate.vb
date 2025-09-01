Public Class DivaLocalValidate

    Private mFcsXmlList = Nothing
    Public ReadOnly Property FcsXmlList() As List(Of String)
        Get
            Return mFcsXmlList
        End Get
    End Property

    Public Sub New(lst As List(Of String))

        mFcsXmlList = lst

    End Sub

    Private mFullDivaList = Nothing
    Public ReadOnly Property FullDivaList() As List(Of String)
        Get
            If mFullDivaList Is Nothing Then CheckValidDivaList()
            Return mFullDivaList
        End Get
    End Property

    Private Sub CheckValidDivaList()

        mFullDivaList = New List(Of String)

    End Sub

    Private Sub CheckDivaUploadedList()

        mArchivedList = New List(Of String)
        mUnArchivedList = New List(Of String)

    End Sub

    Private mArchivedList = Nothing
    Public ReadOnly Property ArchivedList() As List(Of String)
        Get
            If mArchivedList Is Nothing Then CheckDivaUploadedList()
            Return mArchivedList
        End Get
    End Property

    Private mUnArchivedList = Nothing
    Public ReadOnly Property UnArchivedList() As List(Of String)
        Get
            If mUnArchivedList Is Nothing Then CheckDivaUploadedList()
            Return mUnArchivedList
        End Get
    End Property

    Public Event ArchivedServerPathFound(path As String)

    Private mServerPathList = Nothing
    Public ReadOnly Property ServerPathList() As List(Of String)
        Get
            If mServerPathList Is Nothing Then CheckDivaUploadedList()
            Return mServerPathList
        End Get
    End Property


End Class
