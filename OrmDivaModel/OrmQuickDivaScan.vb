Public Class OrmQuickDivaScan

    Public Sub New()



    End Sub

    Private mFcsRunScanThread As Threading.Thread
    Public ReadOnly Property FcsRunScanThread As Threading.Thread
        Get
            Return mFcsRunScanThread
        End Get
    End Property

    Private mResultsList As List(Of String)
    Public ReadOnly Property ResultsList() As List(Of String)
        Get
            Return mResultsList
        End Get
    End Property

    Private mCurrentDivaTableItem As DBTableClasses.FullDivaTable
    Public Property CurrentDivaTableItem() As DBTableClasses.FullDivaTable
        Get
            Return mCurrentDivaTableItem
        End Get
        Set(value As DBTableClasses.FullDivaTable)
            mCurrentDivaTableItem = value
        End Set
    End Property

    Private mFullDivaTableList As List(Of DBTableClasses.FullDivaTable)
    Public Property FullDivaTableList() As List(Of DBTableClasses.FullDivaTable)
        Get
            Return mFullDivaTableList
        End Get
        Set(ByVal value As List(Of DBTableClasses.FullDivaTable))
            mFullDivaTableList = value
        End Set
    End Property

    Private mDBFullDivaTable As DBDivaModel.DBFullDivaTable
    Public Property DBFullDivaTable() As DBDivaModel.DBFullDivaTable
        Get
            Return mDBFullDivaTable
        End Get
        Set(ByVal value As DBDivaModel.DBFullDivaTable)
            mDBFullDivaTable = value
        End Set
    End Property

    Private mCurrentYear As String = Format(Now, "yyyy")
    Public ReadOnly Property CurrentYear() As String
        Get
            Return mCurrentYear
        End Get
    End Property


    Public Sub ScanDiva()

        mRunningFlag = True
        mResultsList = New List(Of String)
        mFullDivaTableList = New List(Of DBTableClasses.FullDivaTable)
        DBFullDivaTable = New DBDivaModel.DBFullDivaTable
        DBFullDivaTable.InitialDBConnect()

        For Each root In DivaRootList
            For Each cyto In System.IO.Directory.GetDirectories(root)
                For Each DivaYear In System.IO.Directory.GetDirectories(cyto)
                    If DivaYear = CurrentYear Then
                        For Each DivaDate In System.IO.Directory.GetDirectories(DivaYear)
                            For Each DivaUser In System.IO.Directory.GetDirectories(DivaDate)
                                For Each DivaRun In System.IO.Directory.GetDirectories(DivaUser)
                                    Try
                                        If AbortFlag Then
                                            RaiseEvent DivaFoundEvent("Abort")
                                            mAbortFlag = False
                                            DBFullDivaTable.FinalDBDisconnect()
                                            RaiseEvent DivaScanDoneEvent(mResultsList.Count)
                                            mRunningFlag = False
                                            Exit Sub
                                        End If

                                        CurrentDivaTableItem = New DBTableClasses.FullDivaTable(DivaRun)
                                        If Not System.IO.Directory.GetFiles(DivaRun).Count = 0 Then
                                            RaiseEvent DivaFoundEvent(DivaRun)
                                            mResultsList.Add(DivaRun)
                                            mFullDivaTableList.Add(CurrentDivaTableItem)
                                            If DBInsertFlag Then DBFullDivaTable.InsertUserPath(CurrentDivaTableItem)
                                        End If

                                    Catch ex As Exception

                                    End Try
                                Next
                            Next
                        Next
                    End If
                Next
            Next
        Next

        DBFullDivaTable.FinalDBDisconnect()
        RaiseEvent DivaScanDoneEvent(mResultsList.Count)
        mRunningFlag = False

    End Sub


    ' dgp rev 8/31/2010 
    Public Sub LaunchScanDiva()

        mFcsRunScanThread = New Threading.Thread(New Threading.ThreadStart(AddressOf ScanDiva))
        mFcsRunScanThread.Name = "Reserve Scanner"
        mFcsRunScanThread.Start()

    End Sub


    Private mDBInsertFlag As Boolean = False
    Public Property DBInsertFlag() As Boolean
        Get
            Return mDBInsertFlag
        End Get
        Set(ByVal value As Boolean)
            mDBInsertFlag = value
        End Set
    End Property

    Private mDivaRootList = Nothing
    Public ReadOnly Property DivaRootList() As List(Of String)
        Get
            If mDivaRootList Is Nothing Then mDivaRootList = DBExperPaths.PathList
            Return mDivaRootList
        End Get
    End Property

    Private mDBExperPaths As DBDivaModel.DBExperPaths
    Public Property DBExperPaths() As DBDivaModel.DBExperPaths
        Get
            Return mDBExperPaths
        End Get
        Set(ByVal value As DBDivaModel.DBExperPaths)
            mDBExperPaths = value
        End Set
    End Property

    Private mRunningFlag As Boolean
    Public ReadOnly Property RunningFlag() As Boolean
        Get
            Return mRunningFlag
        End Get
    End Property

    Private mAbortFlag As Boolean = False
    Public Property AbortFlag() As Boolean
        Get
            Return mAbortFlag
        End Get
        Set(ByVal value As Boolean)
            mAbortFlag = value
        End Set
    End Property

    Public Event DivaFoundEvent(path As String)
    Public Event DivaScanDoneEvent(cnt As Integer)

    Public Sub ResetFullRootList()

        mDivaRootList = DBExperPaths.PathList

    End Sub

    Public Function SetSingleRoot(path As String) As Boolean

        SetSingleRoot = False
        If System.IO.Directory.Exists(path) Then
            Try
                SetSingleRoot = True
                mDivaRootList = New List(Of String)
                mDivaRootList.add(path)
            Catch ex As Exception
                SetSingleRoot = False
            End Try
        End If

    End Function

End Class
