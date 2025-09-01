Imports RemovableExperInfoDatabase.RemovableDataSetTableAdapters

Public Class RemovableDataList

    Private mRemovableConfigInfo As RemovableExperInfoModel.RemovableConfigInfo
    Public ReadOnly Property RemovableConfigInfo() As RemovableExperInfoModel.RemovableConfigInfo
        Get
            Return mRemovableConfigInfo
        End Get
    End Property

    Private mCurrentIdent As String
    Public ReadOnly Property CurrentIdent() As String
        Get
            Return mCurrentIdent
        End Get
    End Property

    Public Sub New(ident As String)

        mCurrentIdent = ident

    End Sub

    Public Sub New(ident As RemovableExperInfoModel.RemovableConfigInfo)

        mRemovableConfigInfo = ident
        mCurrentIdent = mRemovableConfigInfo.Ident

    End Sub

    Private mRemovablePathDBList = Nothing
    Public ReadOnly Property RemovablePathDBList() As List(Of String)
        Get
            If mRemovablePathDBList Is Nothing Then
                mRemovablePathDBList = (From row In RemovableChecksumInfoList Select row.DivaExperPath.Trim).ToList
            End If
            Return mRemovablePathDBList
        End Get
    End Property


    Private mRemovableExperInfoTableAdapter = Nothing
    Public ReadOnly Property RemovableExperInfoTableAdapter() As RemovableExperInfoDatabase.RemovableDataSetTableAdapters.RemovableExperInfoTableAdapter
        Get
            If mRemovableExperInfoTableAdapter Is Nothing Then mRemovableExperInfoTableAdapter = New RemovableExperInfoDatabase.RemovableDataSetTableAdapters.RemovableExperInfoTableAdapter
            Return mRemovableExperInfoTableAdapter
        End Get
    End Property

    Private mRemovableChecksumInfoList = Nothing
    Public ReadOnly Property RemovableChecksumInfoList() As List(Of DivaExperModel.DivaChecksumInfo)
        Get
            If mRemovableChecksumInfoList Is Nothing Then RetrieveExperListFromDB()
            Return mRemovableChecksumInfoList
        End Get
    End Property

    Public Sub RetrieveExperListFromDB()

        Try
            mRemovableChecksumInfoList = (From row In RemovableExperInfoTableAdapter.GetDataByIdent(CurrentIdent).GroupBy(
                                              Function(x) x.Checksum).Select(Function(x) x.First)
                                          Select New DivaExperModel.DivaChecksumInfo(row.LocalDivaPath.Trim, row.Checksum)).ToList

        Catch ex As Exception

        End Try

    End Sub


End Class
