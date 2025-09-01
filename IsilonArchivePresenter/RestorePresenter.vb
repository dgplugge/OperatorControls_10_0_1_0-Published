Public Class RestorePresenter

    Private mRestoreView = Nothing
    Public ReadOnly Property RestoreView() As IsilonArchiveView.RestoreView
        Get
            If mRestoreView Is Nothing Then mRestoreView = New IsilonArchiveView.RestoreView
            Return mRestoreView
        End Get
    End Property

    ' dgp rev 5/13/2011 
    Private mRemoteLocation As String
    Public Property RemoteLocation() As String
        Get
            Return mRemoteLocation
        End Get
        Set(ByVal value As String)
            mRemoteLocation = value
        End Set
    End Property

    Private mCurRoot
    Private mCurMachine As String
    Private mRestoreMachine = Nothing
    Private mCurUser As String
    Private mCurYear = Nothing
    Private mCurMMDD = Nothing

    ' dgp rev 11/9/2011 Establish the remote location of experiment
    Private Function EstablishRemoteLocation() As Boolean

        EstablishRemoteLocation = False
        If DivaLibrary.DivaExperArchive.CurElement Is Nothing Then Exit Function
        If Not DivaLibrary.DivaExperArchive.RetrieveValue("Relative") = "" Then
            mRemoteLocation = DivaLibrary.DivaExperArchive.RetrieveValue("Relative")
            EstablishRemoteLocation = System.IO.Directory.Exists(mRemoteLocation)
            If Not EstablishRemoteLocation Then
                Dim Server2 = "\\nci-01855598\Diva Experiments"
                mRemoteLocation = mRemoteLocation.Replace(System.IO.Directory.GetDirectoryRoot(mRemoteLocation), Server2)
                EstablishRemoteLocation = System.IO.Directory.Exists(mRemoteLocation)
            End If
        End If
        If EstablishRemoteLocation Then Exit Function
        Dim machine = DivaLibrary.DivaExperArchive.CurElement.<Machine>.Value
        Dim user = DivaLibrary.DivaExperArchive.CurElement.<User>.Value
        Dim run = DivaLibrary.DivaExperArchive.CurElement.<Run>.Value
        Dim experdate = DivaLibrary.DivaExperArchive.CurElement.<Date>.Value
        Dim yyyymmdd = Format(Convert.ToDateTime(experdate), "yyyyMMdd")
        Dim year = Format(Convert.ToDateTime(experdate), "yyyy")
        Dim root = ""
        mRemoteLocation = String.Format("{0}\{1}\{2}\{3}\{4}\{5}", DivaLibrary.DivaExperTracker.RemoteFixedRoot, machine, year, yyyymmdd, user, run)
        EstablishRemoteLocation = System.IO.Directory.Exists(mRemoteLocation)

    End Function

    ' dgp rev 9/8/2010 
    Private Sub RestoreLauncher()

        'dgp        spinScan.Visible = True

        Dim objThread As New Threading.Thread(New Threading.ThreadStart(AddressOf RestoreThread))
        objThread.Name = "Diva Restore"
        objThread.Start()

    End Sub

    ' dgp rev 9/3/2010 Start the Scan
    Private Sub RestoreThread()

        HelperClasses.Utility.DirectoryCopy(RemoteLocation, DivaLibrary.DivaExperArchive.RestorePath)
        DivaLibrary.DivaScan.RestoreExper()

    End Sub

    Public Sub OpenRestoreForm()

        AddHandler RestoreView.LoadEvent, AddressOf RestoreViewLoadEventHandler
        AddHandler RestoreView.RestoreEvent, AddressOf RestoreViewRestoreEventHandler
        AddHandler RestoreView.ResetEvent, AddressOf RestoreViewResetEventHandler
        AddHandler RestoreView.SelectUserEvent, AddressOf RestoreViewSelectUserEventHandler
        AddHandler RestoreView.SelectRunEvent, AddressOf RestoreViewSelectRunEventHandler
        AddHandler RestoreView.SelectSelectDateEvent, AddressOf RestoreViewSelectDateEventHandler
        AddHandler RestoreView.SelectMachineEvent, AddressOf RestoreViewSelectMachineEventHandler
        RestoreView.OpenForm()

    End Sub

    ' dgp rev 11/8/2011
    Private Sub ScanDatabase()

        RestoreView.TriggerScanDatabaseEvent()


        If DivaLibrary.DivaExperTracker.UniqueUserList IsNot Nothing Then

            RestoreView.LocalMachineList = DivaLibrary.DivaExperTracker.LocalMachineList
            RestoreView.EachRunList = DivaLibrary.DivaExperTracker.EachRunList
            RestoreView.CurrentMachine = DivaLibrary.DivaExperTracker.CurMachine
            RestoreView.UniqueDateList = DivaLibrary.DivaExperTracker.UniqueDateList
            RestoreView.UniqueUserList = DivaLibrary.DivaExperTracker.UniqueUserList
            RestoreView.EachDateList = DivaLibrary.DivaExperTracker.EachDateList
            RestoreView.ElementList = DivaLibrary.DivaExperTracker.ElementList

            RestoreView.Form.ReflectMachines()
            RestoreView.Form.ReflectUsers()
            RestoreView.Form.ReflectDates()
            RestoreView.Form.ReflectRuns()
            RestoreView.Form.ReflectUniqueName()

        Else

            MsgBox("Database Error", MsgBoxStyle.Information)

        End If

    End Sub

    Private Sub RestoreViewLoadEventHandler()

        AddHandler DivaLibrary.DivaScan.RestoreDone, AddressOf RestoreDone
        DivaLibrary.DivaExperTracker.FilterHash = New Hashtable
        ScanDatabase()

    End Sub

    Private Sub RestoreViewSelectMachineEventHandler()

        ScanDatabase()
        mRestoreMachine = ""
        'dgp       If lstMachine.SelectedIndex = 0 Then Exit Sub
        'dgp       cmdRestore.Enabled = True
        'dgp       mRestoreMachine = RestoreView.CurrentMachine

        RestoreView.Form.ReflectMachine()

    End Sub

    ' dgp rev 11/8/2011
    Private Sub RestoreExperiment()

        If EstablishRemoteLocation() Then
            If HelperClasses.Utility.Create_Tree(DivaLibrary.DivaExperArchive.RestorePath) Then
                If System.IO.Directory.GetFiles(DivaLibrary.DivaExperArchive.RestorePath).Count = 0 Then
                    RestoreLauncher()
                Else
                    MsgBox("Data already exists", MsgBoxStyle.Information)
                End If
            End If
        Else
            MsgBox("Archived data not found", MsgBoxStyle.Information)
        End If

    End Sub

    Private Sub RestoreViewRestoreEventHandler()

        RestoreExperiment()

    End Sub

    Private Sub RestoreViewResetEventHandler()

        DivaLibrary.DivaExperTracker.FilterHash = New Hashtable
        ScanDatabase()

    End Sub

    Private Sub RestoreViewSelectUserEventHandler()
        If DivaLibrary.DivaExperTracker.FilterHash.Contains("User") Then
            DivaLibrary.DivaExperTracker.FilterHash.Item("User") = RestoreView.CurrentUser
        Else
            DivaLibrary.DivaExperTracker.FilterHash.Add("User", RestoreView.CurrentUser)
        End If
        DivaLibrary.DivaExperTracker.FilterDatabase()
        RestoreView.Form.ReflectUsers()
        RestoreView.Form.ReflectDates()
        RestoreView.Form.ReflectRuns()
        RestoreView.Form.ReflectUniqueName()

    End Sub

    Private Sub RestoreViewSelectRunEventHandler()

        If DivaLibrary.DivaExperTracker.FilterHash.Contains("Run") Then
            DivaLibrary.DivaExperTracker.FilterHash.Item("Run") = RestoreView.CurrentRun
        Else
            DivaLibrary.DivaExperTracker.FilterHash.Add("Run", RestoreView.CurrentRun)
        End If
        DivaLibrary.DivaExperTracker.FilterDatabase()
        RestoreView.Form.ReflectUsers()
        RestoreView.Form.ReflectDates()
        RestoreView.Form.ReflectRuns()
        RestoreView.Form.ReflectUniqueName()

    End Sub

    Private Sub RestoreViewSelectDateEventHandler()

        If DivaLibrary.DivaExperTracker.FilterHash.Contains("Date") Then
            DivaLibrary.DivaExperTracker.FilterHash.Item("Date") = RestoreView.CurrentDate
        Else
            DivaLibrary.DivaExperTracker.FilterHash.Add("Date", RestoreView.CurrentDate)
        End If
        DivaLibrary.DivaExperTracker.FilterDatabase()
        RestoreView.Form.ReflectUsers()
        RestoreView.Form.ReflectDates()
        RestoreView.Form.ReflectRuns()
        RestoreView.Form.ReflectUniqueName()

    End Sub

    Private Sub RestoreDone(Count As Short)

        RestoreView.Form.ReflectRestoreDone(Count)

    End Sub

End Class
