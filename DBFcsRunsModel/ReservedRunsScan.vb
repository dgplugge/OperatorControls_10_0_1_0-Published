Public Class ReservedRunsScan

    Private mReservedPathList As List(Of String)
    Public ReadOnly Property ReservedPathList() As List(Of String)
        Get
            Return mReservedPathList
        End Get
    End Property

    Private mFcsRunRootPaths As DBAccessModel.DBFcsRunPaths
    Public Property FcsRunRootPaths() As DBAccessModel.DBFcsRunPaths
        Get
            Return mFcsRunRootPaths
        End Get
        Set(ByVal value As DBAccessModel.DBFcsRunPaths)
            mFcsRunRootPaths = value
        End Set
    End Property

    Public Sub New()



    End Sub

    Private mFcsRunReserved As DBTableClasses.FullFcsRunReserved
    Public Property FcsRunReserved() As DBTableClasses.FullFcsRunReserved
        Get
            Return mFcsRunReserved
        End Get
        Set(ByVal value As DBTableClasses.FullFcsRunReserved)
            mFcsRunReserved = value
        End Set
    End Property

    Private mDBFcsRunReserved As DBAccessModel.DBFcsRunReserved
    Public Property DBFcsRunReserved() As DBAccessModel.DBFcsRunReserved
        Get
            Return mDBFcsRunReserved
        End Get
        Set(ByVal value As DBAccessModel.DBFcsRunReserved)
            mDBFcsRunReserved = value
        End Set
    End Property

    Private mFcsRunRootList = Nothing
    Public ReadOnly Property FcsRunRootList() As List(Of String)
        Get
            If mFcsRunRootList Is Nothing Then mFcsRunRootList = FcsRunRootPaths.PathList
            Return mFcsRunRootList
        End Get
    End Property

    Public Sub ResetFullRootList()

        mFcsRunRootList = FcsRunRootPaths.PathList

    End Sub

    Public Function SetSingleRoot(path As String) As Boolean

        SetSingleRoot = False
        If System.IO.Directory.Exists(path) Then
            Try
                SetSingleRoot = True
                mFcsRunRootList = New List(Of String)
                mFcsRunRootList.add(path)
            Catch ex As Exception
                SetSingleRoot = False
            End Try
        End If

    End Function

    Private mDBInsertFlag As Boolean = False
    Public Property DBInsertFlag() As Boolean
        Get
            Return mDBInsertFlag
        End Get
        Set(ByVal value As Boolean)
            mDBInsertFlag = value
        End Set
    End Property

    Public Event ReserveFoundEvent(path As String)
    Public Event ReserveScanDoneEvent(cnt As Integer)

    Private mResultsList As List(Of String)
    Public ReadOnly Property ResultsList() As List(Of String)
        Get
            Return mResultsList
        End Get
    End Property

    Private mDivaScanThread As Threading.Thread
    Public ReadOnly Property DivaScanThread As Threading.Thread
        Get
            Return mDivaScanThread
        End Get
    End Property


    ' dgp rev 8/31/2010 
    Public Sub LaunchScanReservedRuns()

        mDivaScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanReservedRuns))
        mDivaScanThread.Name = "Reserve Scanner"
        mDivaScanThread.Start()

    End Sub

    Public Sub ScanReservedRuns()

        mResultsList = New List(Of String)
        mReservedPathList = New List(Of String)
        FcsRunRootPaths = New DBAccessModel.DBFcsRunPaths
        DBFcsRunReserved = New DBAccessModel.DBFcsRunReserved
        DBFcsRunReserved.InitialDBConnect()

        For Each root In FcsRunRootList
            For Each user In System.IO.Directory.GetDirectories(root)
                For Each run In System.IO.Directory.GetDirectories(user)
                    Try
                        FcsRunReserved = New DBTableClasses.FullFcsRunReserved(run)
                        If FcsRunReserved.ReservedFlag Then
                            RaiseEvent ReserveFoundEvent(run)
                            mResultsList.Add(run)
                            If DBInsertFlag Then DBFcsRunReserved.InsertReserve(FcsRunReserved)
                        End If

                    Catch ex As Exception

                    End Try
                Next
            Next
        Next

        DBFcsRunReserved.FinalDBDisconnect()
        RaiseEvent ReserveScanDoneEvent(mResultsList.Count)

    End Sub

End Class
