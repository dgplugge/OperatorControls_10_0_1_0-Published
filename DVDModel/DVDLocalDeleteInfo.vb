Public Class DVDLocalDeleteInfo

    Private mDeleteLocalInfoList As List(Of DVDLocalExperInfo) = New List(Of DVDLocalExperInfo)
    Public ReadOnly Property DeleteLocalInfoList() As List(Of DVDLocalExperInfo)
        Get
            Return mDeleteLocalInfoList
        End Get
    End Property


    Public Sub New(lst As List(Of DVDLocalExperInfo))

        mDeleteLocalInfoList = lst

    End Sub

    ' xyzzy compare local and removable
    Private mDeleteChecksumList = Nothing
    Public ReadOnly Property DeleteChecksumList() As List(Of String)
        Get
            If mDeleteChecksumList Is Nothing Then mDeleteChecksumList = (From row In DeleteLocalInfoList Select row.Chksum).ToList
            Return mDeleteChecksumList
        End Get
    End Property

    ' xyzzy compare local and removable

    Private mDeleteChecksumInfoList = Nothing
    Public ReadOnly Property DeleteChecksumInfoList() As List(Of DivaExperModel.DivaChecksumInfo)
        Get
            If mDeleteChecksumInfoList Is Nothing Then
                mDeleteChecksumInfoList = (From row In DeleteLocalInfoList Select New DivaExperModel.DivaChecksumInfo(row.FullPath, row.Chksum)).ToList
            End If
            Return mDeleteChecksumInfoList
        End Get
    End Property

    Private mDeleteLocalPathList = Nothing
    Public ReadOnly Property DeleteLocalPathList() As List(Of String)
        Get
            If mDeleteLocalPathList Is Nothing Then
                mDeleteLocalPathList = (From row In DeleteLocalInfoList Select row.FullPath).ToList
            End If
            Return mDeleteLocalPathList
        End Get
    End Property


End Class
