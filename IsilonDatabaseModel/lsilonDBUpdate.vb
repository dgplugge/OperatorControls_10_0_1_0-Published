Public Class lsilonDBUpdate

    Private mMissingPathList As List(Of String)
    Public Property MissingPathList() As List(Of String)
        Get
            Return mMissingPathList
        End Get
        Set(ByVal value As List(Of String))
            mMissingPathList = value
        End Set
    End Property
    Public Sub New(missing As List(Of String))

        MissingPathList = missing

    End Sub

    Public Event DBUpdateFoundEvent(path As String)
    Public Event DBUpdateDoneEvent(cnt As Integer)

    Private mDivaScanThread As Threading.Thread
    Public ReadOnly Property DivaScanThread As Threading.Thread
        Get
            Return mDivaScanThread
        End Get
    End Property


    ' dgp rev 8/31/2010 
    Public Sub LaunchScanThread()

        mDivaScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanThread))
        mDivaScanThread.Name = "Diva Scanner"
        mDivaScanThread.Start()

    End Sub

    Private mCurrentDivaExper As IsilonModel.DivaExper
    Public Property CurrentDivaExper() As IsilonModel.DivaExper
        Get
            Return mCurrentDivaExper
        End Get
        Set(ByVal value As IsilonModel.DivaExper)
            mCurrentDivaExper = value
        End Set
    End Property

    Private mDBConnection As IsilonDBConnection
    Public Property DBConnection() As IsilonDBConnection
        Get
            Return mDBConnection
        End Get
        Set(ByVal value As IsilonDBConnection)
            mDBConnection = value
        End Set
    End Property

    Private Sub ScanThread()

        DBConnection = New IsilonDBConnection()

        For Each path In MissingPathList
            If System.IO.Directory.Exists(path) Then
                CurrentDivaExper = New IsilonModel.DivaExper(path)
                DBConnection.UpdateRunInfo(CurrentDivaExper)
                RaiseEvent DBUpdateFoundEvent(path)
            End If
        Next
        RaiseEvent DBUpdateDoneEvent(MissingPathList.Count)

    End Sub

End Class
