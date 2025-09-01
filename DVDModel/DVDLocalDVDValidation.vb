Imports DivaExperModel
Imports RemovableExperInfoDatabase.RemovableDataSetTableAdapters
Imports RemovableExperInfoModel

Public Class DVDLocalDVDValidation

    Private mRemovableConfigInfo As RemovableExperInfoModel.RemovableConfigInfo
    Public ReadOnly Property RemovableConfigInfo() As RemovableExperInfoModel.RemovableConfigInfo
        Get
            Return mRemovableConfigInfo
        End Get
    End Property

    Public Sub New(ident As RemovableExperInfoModel.RemovableConfigInfo)

        mRemovableConfigInfo = ident

    End Sub


    Private DivaScanThread As Threading.Thread
    ' dgp rev 8/31/2010 
    Public Sub LaunchValidation()

        DivaScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ValidationThread))
        DivaScanThread.Name = "Diva Scanner"
        DivaScanThread.Start()

    End Sub

    Private mRemovableExperInfoTableAdapter = Nothing
    Public ReadOnly Property RemovableExperInfoTableAdapter() As RemovableExperInfoDatabase.RemovableDataSetTableAdapters.RemovableExperInfoTableAdapter
        Get
            If mRemovableExperInfoTableAdapter Is Nothing Then mRemovableExperInfoTableAdapter = New RemovableExperInfoDatabase.RemovableDataSetTableAdapters.RemovableExperInfoTableAdapter
            Return mRemovableExperInfoTableAdapter
        End Get
    End Property

    Private Sub RetrieveDatabase()

        mRemovableChecksumInfoList = (From row In RemovableExperInfoTableAdapter.GetDataByIdent(RemovableConfigInfo.Ident).GroupBy(
                                              Function(x) x.Checksum).Select(Function(x) x.First)
                                      Select New DivaExperModel.DivaChecksumInfo(row.LocalDivaPath.Trim, row.Checksum)).ToList


    End Sub

    Private mRemovableChecksumInfoList = Nothing
    Public Property RemovableChecksumInfoList() As List(Of DivaExperModel.DivaChecksumInfo)
        Get
            If mRemovableChecksumInfoList Is Nothing Then RetrieveDatabase
            Return mRemovableChecksumInfoList
        End Get
        Set(ByVal value As List(Of DivaExperModel.DivaChecksumInfo))
            mRemovableChecksumInfoList = value
        End Set
    End Property

    Private mLocalAllIndexList = Nothing
    Public ReadOnly Property LocalAllIndexList() As List(Of Integer)
        Get
            If mLocalAllIndexList Is Nothing Then FindLocalMatches()
            Return mLocalAllIndexList
        End Get
    End Property

    Private mLocalDeleteList = Nothing
    Public ReadOnly Property LocalDeleteList() As List(Of String)
        Get
            If mLocalDeleteList Is Nothing Then FindLocalMatches()
            Return mLocalDeleteList
        End Get
    End Property

    Private mLocalDeleteIndexList = Nothing
    Public ReadOnly Property LocalDeleteIndexList() As List(Of Integer)
        Get
            If mLocalDeleteIndexList Is Nothing Then FindLocalMatches()
            Return mLocalDeleteIndexList
        End Get
    End Property

    Private mLocalAllList = Nothing
    Public ReadOnly Property LocalAllList() As List(Of String)
        Get
            If mLocalAllList Is Nothing Then FindLocalMatches()
            Return mLocalAllList
        End Get
    End Property

    Public Sub FindLocalMatches()

        ' xyzzy chk
        mLocalAllIndexList = (From row In DeleteInfoList
                              Select row.Checksum).Select(
            Function(itemA) (From row In LocalExperInfoList
                             Select row.Checksum.Trim).ToList.IndexOf(itemA)).ToList()

        mLocalAllList = (From row In LocalExperInfoList
                         Select row.DivaExperPath.Trim).ToList

        mLocalDeleteList = (From row In LocalAllIndexList Select LocalExperInfoList.Item(row).DivaExperPath).ToList
        mLocalDeleteIndexList = Enumerable.Range(0, mLocalDeleteList.Count).ToList()

    End Sub

    Private mDVDLocalDeleteInfo As DVDLocalDeleteInfo
    Public Property DVDLocalDeleteInfo() As DVDLocalDeleteInfo
        Get
            Return mDVDLocalDeleteInfo
        End Get
        Set(ByVal value As DVDLocalDeleteInfo)
            mDVDLocalDeleteInfo = value
        End Set
    End Property

    Private mDVDLocalDivaTableTableAdapter = Nothing
    Public ReadOnly Property DVDLocalDivaTableTableAdapter() As DVDLocalDataSetTableAdapters.DVDLocalDivaTableTableAdapter
        Get
            If mDVDLocalDivaTableTableAdapter Is Nothing Then mDVDLocalDivaTableTableAdapter = New DVDLocalDataSetTableAdapters.DVDLocalDivaTableTableAdapter
            Return mDVDLocalDivaTableTableAdapter
        End Get
    End Property

    Public Event DVDPathCheckEvent(path As String)
    Public Event DVDPathValidEvent(path As String)
    Public Event DivaScanDoneEvent(flag As Boolean)

    Private mLocalExperInfoList As List(Of DivaChecksumInfo) = Nothing
    Public ReadOnly Property LocalExperInfoList() As List(Of DivaChecksumInfo)
        Get
            If mLocalExperInfoList Is Nothing Then
                Dim rows = DVDLocalDivaTableTableAdapter.GetDataByDVDFlag(DVDLocalController.Computer)
                mLocalExperInfoList = (From row In rows Select New DivaChecksumInfo(row.LocalDivaPath.Trim, row.Checksum)).ToList
            End If
            Return mLocalExperInfoList
        End Get
    End Property

    Private mDeleteInfoList As List(Of DivaChecksumInfo) = Nothing

    Public ReadOnly Property DeleteInfoList() As List(Of DivaChecksumInfo)
        Get
            If mDeleteInfoList Is Nothing Then CompareLocalToRemovable()
            Return mDeleteInfoList
        End Get
    End Property

    Private mRemovableAllIndexList = Nothing
    Public ReadOnly Property RemovableAllIndexList() As List(Of Integer)
        Get
            If mRemovableAllIndexList Is Nothing Then FindRemovableDeleteMatches()
            Return mRemovableAllIndexList
        End Get
    End Property

    Private mRemovableMatchList = Nothing
    Public ReadOnly Property RemovableMatchList() As List(Of String)
        Get
            If mRemovableMatchList Is Nothing Then FindRemovableDeleteMatches()
            Return mRemovableMatchList
        End Get
    End Property

    Private mRemovableMatchIndexList = Nothing
    Public ReadOnly Property RemovableMatchIndexList() As List(Of Integer)
        Get
            If mRemovableMatchIndexList Is Nothing Then FindRemovableDeleteMatches()
            Return mRemovableMatchIndexList
        End Get
    End Property

    Private mRemovableAllList = Nothing
    Public ReadOnly Property RemovableAllList() As List(Of String)
        Get
            If mRemovableAllList Is Nothing Then FindRemovableDeleteMatches()
            Return mRemovableAllList
        End Get
    End Property

    Public Sub FindRemovableDeleteMatches()

        mRemovableAllIndexList = (From row In DeleteInfoList
                                  Select row.Checksum).Select(
            Function(itemA) (From row In RemovableChecksumInfoList
                             Select row.Checksum.Trim).ToList.IndexOf(itemA)).ToList()

        mRemovableAllList = (From row In RemovableChecksumInfoList
                             Select row.DivaExperPath.Trim).ToList

        mRemovableMatchList = (From row In RemovableAllIndexList Select RemovableChecksumInfoList.Item(row).DivaExperPath).ToList

        mRemovableMatchIndexList = Enumerable.Range(0, mRemovableMatchList.Count).ToList()

    End Sub

    Private Sub CompareLocalToRemovable()

        mDeleteInfoList = LocalExperInfoList.Where(
            Function(y) RemovableChecksumInfoList.Any(
            Function(z) z.Checksum = y.Checksum)).ToList

        RaiseEvent DivaScanDoneEvent(True)


    End Sub

    Public Sub ValidationThread()

        ' xyzzy chk
        CompareLocalToRemovable()

    End Sub

End Class
