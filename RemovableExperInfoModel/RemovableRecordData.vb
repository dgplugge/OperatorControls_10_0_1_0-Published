' take the newly scanned list and compare it to the database entries.
' record all missing Experiment data

Public Class RemovableRecordData

    Private mActualRemovablePathList As List(Of String)
    Public ReadOnly Property ActualRemovablePathList() As List(Of String)
        Get
            Return mActualRemovablePathList
        End Get
    End Property

    Private mRemovableConfigInfo As RemovableExperInfoModel.RemovableConfigInfo
    Public ReadOnly Property RemovableConfigInfo() As RemovableExperInfoModel.RemovableConfigInfo
        Get
            Return mRemovableConfigInfo
        End Get
    End Property

    Public Sub New(ident As RemovableExperInfoModel.RemovableConfigInfo, lst As List(Of String))

        mActualRemovablePathList = lst
        mRemovableConfigInfo = ident

    End Sub

    Private mDivaExperInfo As DivaExperModel.DivaExperInfo
    Public Property DivaExperInfo() As DivaExperModel.DivaExperInfo
        Get
            Return mDivaExperInfo
        End Get
        Set(ByVal value As DivaExperModel.DivaExperInfo)
            mDivaExperInfo = value
        End Set
    End Property

    Private mMachineName As String = Environment.MachineName
    Public ReadOnly Property MachineName() As String
        Get
            Return mMachineName
        End Get
    End Property


    Private mRemovableChecksumInfoList = Nothing
    Public ReadOnly Property RemovableChecksumInfoList() As List(Of DivaExperModel.DivaChecksumInfo)
        Get
            If mRemovableChecksumInfoList Is Nothing Then RetrieveExperListFromDB()
            Return mRemovableChecksumInfoList
        End Get
    End Property

    Public Function RetrieveExperListFromDB() As Integer

        mRemovableChecksumInfoList = New List(Of DivaExperModel.DivaChecksumInfo)

        RetrieveExperListFromDB = 0
        Try
            mRemovableChecksumInfoList = (From row In RemovableExperInfoTableAdapter.GetDataByIdent(RemovableConfigInfo.Ident).GroupBy(
                                              Function(x) x.Checksum).Select(Function(x) x.First)
                                          Select New DivaExperModel.DivaChecksumInfo(row.LocalDivaPath.Trim, row.Checksum)).ToList

            RetrieveExperListFromDB = mRemovableChecksumInfoList.Count
        Catch ex As Exception
            RetrieveExperListFromDB = -1
        End Try

    End Function

    Private mMissingPathList = Nothing
    Public ReadOnly Property MissingPathList() As List(Of String)
        Get
            If mMissingPathList Is Nothing Then
                mMissingPathList = ActualRemovablePathList.Except((From row In RemovableChecksumInfoList Select row.DivaExperPath.Trim).ToList).ToList
            End If
            Return mMissingPathList
        End Get
    End Property

    Public Event RecordRemovablePathEvent(path As String)
    Public Event RecordRemovablePathListDoneEvent(all As Integer, valid As Integer)
    Public Event RecordRemovablePathListBeginEvent(all As Integer)

    Public Function RecordRemovablePathList() As Integer

        Dim successful = 0
        Dim attempts = MissingPathList.Count
        RaiseEvent RecordRemovablePathListBeginEvent(attempts)
        RecordRemovablePathList = 0
        For Each item In MissingPathList
            RaiseEvent RecordRemovablePathEvent(item)
            DivaExperInfo = New DivaExperModel.DivaExperInfo(item)
            Try

                RemovableExperInfoTableAdapter.Insert(RemovableConfigInfo.Ident, MachineName, RemovableConfigInfo.MediaLabel, DivaExperInfo.NciUser,
                                                      DivaExperInfo.Rxxxxx, DivaExperInfo.RunNum, DivaExperInfo.SerialNumber, MachineName,
                                                      DivaExperInfo.Year, DivaExperInfo.DateYYYYMMDD, DivaExperInfo.ExperDate,
                                                      item, DivaExperInfo.Checksum, DivaExperInfo.ExperDiskSpace)
                successful += 1
            Catch ex As Exception

            End Try
        Next
        mMissingPathList = Nothing
        RetrieveExperListFromDB()
        RaiseEvent RecordRemovablePathListDoneEvent(attempts, successful)

    End Function

    Private mRemovableExperInfoTableAdapter = Nothing
    Public ReadOnly Property RemovableExperInfoTableAdapter() As RemovableExperInfoDatabase.RemovableDataSetTableAdapters.RemovableExperInfoTableAdapter
        Get
            If mRemovableExperInfoTableAdapter Is Nothing Then mRemovableExperInfoTableAdapter = New RemovableExperInfoDatabase.RemovableDataSetTableAdapters.RemovableExperInfoTableAdapter
            Return mRemovableExperInfoTableAdapter
        End Get
    End Property

End Class
