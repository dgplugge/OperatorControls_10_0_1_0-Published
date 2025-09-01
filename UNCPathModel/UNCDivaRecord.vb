Public Class UNCDivaRecord

    Private mDivaInfoList = Nothing
    Public ReadOnly Property DivaInfoList() As List(Of UNCDivaInfo)
        Get
            Return mDivaInfoList
        End Get
    End Property
    Public Sub New(lst As List(Of UNCDivaInfo))

        mDivaInfoList = lst

    End Sub

    Private mComputer As String = Environment.MachineName
    Public ReadOnly Property Computer() As String
        Get
            Return mComputer
        End Get
    End Property

    Private mMissingRecords = Nothing
    Public ReadOnly Property MissingRecords() As List(Of UNCDivaInfo)
        Get
            If mMissingRecords Is Nothing Then
                Dim info2 = (From row In UNCDivaPathTableTableAdapter.GetData() Select New UNCDivaInfo(row.UNCDivaPath)).ToList
                '        Dim info3 = DivaInfoList.Except(info2).ToList
                mMissingRecords = DivaInfoList.Where(
                    Function(p) Not info2.Any(Function(p2) p2.UNCPath = p.UNCPath)).ToList
            End If
            Return mMissingRecords
        End Get
    End Property

    Public Event PathInsertedEvent(path As String)
    Public Event RecordDoneEvent(cnt As Integer)
    Public Sub RecordDivaInfoList()

        mSuccessList = New List(Of String)
        mErrorList = New List(Of String)
        For Each item In MissingRecords
            RaiseEvent PathInsertedEvent(item.UNCPath)
            Try
                Dim info = UNCDivaPathTableTableAdapter.InsertQuery(item.UNCPath, item.Server, 1)
                mSuccessList.add(item.UNCPath)
            Catch ex As Exception
                mErrorList.add(String.Format("{0} {1}", item.UNCPath, ex.Message))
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

    Private mUNCDivaPathTableTableAdapter = Nothing
    Public ReadOnly Property UNCDivaPathTableTableAdapter() As UNCPathDatabase.UNCPathDataSetTableAdapters.UNCDivaPathTableTableAdapter
        Get
            If mUNCDivaPathTableTableAdapter Is Nothing Then mUNCDivaPathTableTableAdapter = New UNCPathDatabase.UNCPathDataSetTableAdapters.UNCDivaPathTableTableAdapter
            Return mUNCDivaPathTableTableAdapter
        End Get
    End Property

End Class
