Imports ServerDataStorageDatabase.ServerDataStorageDataSetTableAdapters

Public Class ServerDivaRecordDivaInfo

    Private mDivaInfoList = Nothing
    Public ReadOnly Property DivaInfoList() As List(Of DivaXmlModel.DivaInfo)
        Get
            Return mDivaInfoList
        End Get
    End Property
    Public Sub New(lst As List(Of DivaXmlModel.DivaInfo))

        mDivaInfoList = lst

    End Sub

    Private mComputer As String = Environment.MachineName
    Public ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    'Private mMissingList = Nothing
    'Public ReadOnly Property MissingList() As List(Of DivaXmlModel.DivaInfo)
    '    Get
    '        If mMissingList Is Nothing Then
    '            mMissingList = DivaInfoList.Where(
    '                Function(p) Not GetDBDivaList.Any(
    '                Function(p2) (p2(0).Trim = p.LocalPath.Trim) And (p2(1) Is Nothing))).ToList
    '        End If
    '        Return mMissingList
    '    End Get
    'End Property

    Public Event PathInsertedEvent(path As String)
    Public Event RecordDoneEvent(cnt As Integer)
    Public Sub RecordDivaInfoList()

        mSuccessList = New List(Of String)
        mErrorList = New List(Of String)
        For Each item In DivaInfoList
            RaiseEvent PathInsertedEvent(item.UniquePath)
            Try
                Dim info = LocalServerDivaInfoTableAdapter.UpdateQueryDivaInfo(Computer, item.LocalPath, item.Valid,
                    item.NciUser, item.UserAssignedFlag, item.Rxxxxx, item.RunNumber,
                    1, item.SerialNumber, item.DivaDate, item.Year, item.DateYYYYMMDD)
                mSuccessList.add(item.LocalPath)
            Catch ex As Exception
                mErrorList.add(String.Format("{0} {1}", item.LocalPath, ex.Message))
            End Try
        Next
        RaiseEvent RecordDoneEvent(SuccessList.Count)

    End Sub

    Private DivaScanThread As Threading.Thread
    ' dgp rev 8/31/2010 
    Public Sub LaunchRecordDivaInfoList()

        DivaScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf RecordDivaInfoList))
        DivaScanThread.Name = "Diva Scanner"
        DivaScanThread.Start()

    End Sub

    Private mSuccessList = Nothing
    Public ReadOnly Property SuccessList() As List(Of String)
        Get
            Return mSuccessList
        End Get
    End Property

    Private mErrorList = Nothing
    Public ReadOnly Property ErrorList() As List(Of String)
        Get
            Return mErrorList
        End Get
    End Property

    Private mLocalServerDivaInfoTableAdapter = Nothing
    Public ReadOnly Property LocalServerDivaInfoTableAdapter() As LocalServerDivaInfoTableAdapter
        Get
            If mLocalServerDivaInfoTableAdapter Is Nothing Then mLocalServerDivaInfoTableAdapter = New LocalServerDivaInfoTableAdapter
            Return mLocalServerDivaInfoTableAdapter
        End Get
    End Property


End Class

Public Class List(Of T1, T2)
    Friend Function Any(value As Func(Of Object, Object)) As Boolean
        Throw New NotImplementedException()
    End Function
End Class
