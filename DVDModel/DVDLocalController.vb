Imports RemovableExperInfoModel

Public Class DVDLocalController

    Private Shared mComputer As String = Environment.MachineName
    Public Shared ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    'Private mDVDLocalScanAnalysis = Nothing
    'Public Property DVDLocalScanAnalysis() As DVDLocalScanAnalysis
    '    Get
    '        '            If mDVDLocalScanAnalysis Is Nothing Then mDVDLocalScanAnalysis = New DVDLocalScanAnalysis
    '        Return mDVDLocalScanAnalysis
    '    End Get
    '    Set(value As DVDLocalScanAnalysis)
    '        mDVDLocalScanAnalysis = value
    '    End Set

    'End Property

    Private mDVDLocalDVDValidation = Nothing
    Public Property DVDLocalDVDValidation() As DVDLocalDVDValidation
        Get
            '            If mDVDLocalDVDValidation Is Nothing Then mDVDLocalDVDValidation = New DVDLocalDVDValidation
            Return mDVDLocalDVDValidation
        End Get
        Set(value As DVDLocalDVDValidation)
            mDVDLocalDVDValidation = value
        End Set
    End Property


    Private mDVDLocalDivaToFull = Nothing
    Public ReadOnly Property DVDLocalDivaToFull() As DVDLocalDivaToFull
        Get
            If mDVDLocalDivaToFull Is Nothing Then mDVDLocalDivaToFull = New DVDLocalDivaToFull
            Return mDVDLocalDivaToFull
        End Get
    End Property

    Private mDVDLocalPrune = Nothing
    Public ReadOnly Property DVDLocalPrune() As DVDLocalPrune
        Get
            If mDVDLocalPrune Is Nothing Then mDVDLocalPrune = New DVDLocalPrune
            Return mDVDLocalPrune
        End Get
    End Property

    Private mDVDLocalTargets = Nothing
    Public ReadOnly Property DVDLocalTargets() As DVDLocalTargets
        Get
            If mDVDLocalTargets Is Nothing Then mDVDLocalTargets = New DVDLocalTargets
            Return mDVDLocalTargets
        End Get
    End Property

    Private mDVDLocalValidate = Nothing
    Public ReadOnly Property DVDLocalValidate() As DVDLocalValidate
        Get
            If mDVDLocalValidate Is Nothing Then mDVDLocalValidate = New DVDLocalValidate
            Return mDVDLocalValidate
        End Get
    End Property


    Private mDVDLocalRefresh = Nothing
    Public ReadOnly Property DVDLocalRefresh() As DVDLocalRefresh
        Get
            If mDVDLocalRefresh Is Nothing Then mDVDLocalRefresh = New DVDLocalRefresh
            Return mDVDLocalRefresh
        End Get
    End Property

    Private mDVDLocalRename = Nothing
    Public ReadOnly Property DVDLocalRename() As DVDLocalRename
        Get
            If mDVDLocalRename Is Nothing Then mDVDLocalRename = New DVDLocalRename
            Return mDVDLocalRename
        End Get
    End Property



    Private mDVDLocalLists = Nothing
    Public Property DVDLocalLists() As DVDLocalLists
        Get
            Return mDVDLocalLists
        End Get
        Set(value As DVDLocalLists)
            mDVDLocalLists = value
        End Set
    End Property

    Public Sub ResetLocalLists()

        'If DVDModel.DVDLocalScanAnalysis.ScanFlag Then
        '    mDVDLocalLists = New DVDLocalLists(DVDLocalScanAnalysis.DVDScanList)
        'End If

    End Sub

    Private mDVDLocalDiva = Nothing
    Public Property DVDLocalDiva() As DVDLocalDiva
        Get
            If mDVDLocalDiva Is Nothing Then mDVDLocalDiva = New DVDLocalDiva
            Return mDVDLocalDiva
        End Get
        Set(value As DVDLocalDiva)
            mDVDLocalDiva = value
        End Set
    End Property

    Private mDVDLocalDVD = Nothing
    Public Property DVDLocalDVD() As DVDLocalDVD
        Get
            If mDVDLocalDVD Is Nothing Then mDVDLocalDVD = New DVDLocalDVD
            Return mDVDLocalDVD
        End Get
        Set(value As DVDLocalDVD)
            mDVDLocalDVD = value
        End Set
    End Property

    Private mDVDLocalUploadCheck = Nothing
    Public Property DVDLocalUploadCheck() As DVDLocalUploadCheck
        Get
            Return mDVDLocalUploadCheck
        End Get
        Set(value As DVDLocalUploadCheck)
            mDVDLocalUploadCheck = value
        End Set
    End Property

    Private mDVDLocalDatabase = Nothing
    Public ReadOnly Property DVDLocalDatabase() As DVDLocalDatabase
        Get
            If mDVDLocalDatabase Is Nothing Then mDVDLocalDatabase = New DVDLocalDatabase
            Return mDVDLocalDatabase
        End Get
    End Property


    Private mDVDLocalScan = Nothing
    Public Property DVDLocalScan() As DVDLocalScan
        Get
            Return mDVDLocalScan
        End Get
        Set(value As DVDLocalScan)
            mDVDLocalScan = value
        End Set
    End Property

    Private mDVDLocalDelete As DVDLocalDelete
    Public Property DVDLocalDelete() As DVDLocalDelete
        Get
            Return mDVDLocalDelete
        End Get
        Set(ByVal value As DVDLocalDelete)
            mDVDLocalDelete = value
        End Set
    End Property



    Private mRemovableRecordData As RemovableRecordData
    Public Property RemovableRecordData() As RemovableRecordData
        Get
            Return mRemovableRecordData
        End Get
        Set(ByVal value As RemovableRecordData)
            mRemovableRecordData = value
        End Set
    End Property

    Private mRemovableDataList As RemovableDataList
    Public Property RemovableDataList() As RemovableDataList
        Get
            Return mRemovableDataList
        End Get
        Set(ByVal value As RemovableDataList)
            mRemovableDataList = value
        End Set
    End Property


    ' xyzzy compare local and removable



    Public Sub StartupClean()

        '        Dim missing = DVDLocalDiva.RealtimeDBList.Where(Function(p) RealtimeDVDFlagList.Any(Function(p2) p2 = p)).ToList
        ' check for missing and delete
        For Each item In DVDLocalDiva.RealtimeDBList
            If Not System.IO.Directory.Exists(item) Then
                DVDLocalDiva.DVDLocalScanTableTableAdapter.DeleteSingleRecordQuery(DVDLocalController.Computer, item)
            End If
        Next

        For Each item In DVDLocalDVD.RealtimeDBList
            If Not System.IO.Directory.Exists(item) Then
                DVDLocalDVD.DVDLocalDivaTableTableAdapter.DeleteRecordQuery(DVDLocalController.Computer, item)
            End If
        Next

        Dim missing = DVDLocalDiva.DVDLocalScanTableTableAdapter.GetDataByDateOrder(Computer).Where(
            Function(p) Not DVDLocalDVD.DVDLocalDivaTableTableAdapter.GetDataByDateOrder(Computer).Any(Function(p2) p2.Checksum = p.Checksum))
        Dim info = missing.Count
        For Each item In missing
            If item.UploadedFlag Then
                DVDLocalDVD.DVDLocalDivaTableTableAdapter.Insert(item.FcsUser, item.Rxxxxx, item.RunNumber, item.Cytometer,
                                        item.Computer, item.DivaYear, item.DivaYYYYMMDD, item.ExperDate,
                                        item.LocalDivaPath, item.DVDPath, item.Checksum, item.ExperSize,
                                        item.UploadedFlag, item.DVDFlag, item.AssignedUserFlag)
            End If
        Next

    End Sub

End Class
