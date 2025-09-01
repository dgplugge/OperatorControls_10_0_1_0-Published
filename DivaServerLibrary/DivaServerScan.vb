Imports System.Threading

Public Class DivaServerScan

    ' dgp rev Sort Years
    Public Sub SortYears()
        '        Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
        ' Sorts the values of the ArrayList using the reverse case-insensitive comparer.
        Dim myComparer = New YearCompare
        Try
            If (mAllYears.Count > 1) Then mAllYears.Sort(myComparer)
        Catch ex As Exception

        End Try

    End Sub

    Private Sub ChangeCurrentMachine(value)

        If Not mCurrentFilterMachine = value Then
            mCurrentFilterMachine = value
            If mCurrentFilterMachine Is Nothing Then
                mFilteredMachinesPaths = AllMachinePaths
            Else
                mFilteredMachinesPaths = New ArrayList
                For Each mach In AllMachinePaths
                    If System.IO.Path.GetFileNameWithoutExtension(mach) = CurrentFilterMachine Then mFilteredMachinesPaths.add(mach)
                Next
            End If
            ChangeCurrentYear(CurrentFilterYear)
            ChangeCurrentYYYYMMDD()

        End If

    End Sub

    Private mCurrentResultsPaths As ArrayList
    Public Property CurrentResultsPaths() As ArrayList
        Get
            Return mCurrentResultsPaths
        End Get
        Set(ByVal value As ArrayList)
            mCurrentResultsPaths = value
        End Set
    End Property

    Private Sub RecursiveExperiments(path As String)

        If Not System.IO.Directory.GetDirectories(path).Count = 0 Then
            For Each item In System.IO.Directory.GetDirectories(path)
                RecursiveExperiments(item)
            Next
        End If
        If Not System.IO.Directory.GetFiles(path, "*.xml").Count = 0 Then
            If Not System.IO.Directory.GetFiles(path, "*.fcs").Count = 0 Then
                mCurrentResultsPaths.Add(path)
            End If
        End If

    End Sub

    Public ReadOnly Property CurrentResults() As String
        Get
            If CurrentResultsPaths.Count = 0 Then Return ""
            Return CurrentResultsPaths(CurrentResultsIndex)
        End Get
    End Property


    Private mCurrentResultsIndex As Integer = -1
    Public Property CurrentResultsIndex() As Integer
        Get
            Return mCurrentResultsIndex
        End Get
        Set(ByVal value As Integer)
            If CurrentResultsPaths.Count > 0 Then
                If value > -1 And value < CurrentResultsPaths.Count Then mCurrentResultsIndex = value
            End If
        End Set
    End Property

    Private Sub ScanResults()

        mCurrentUserList = New ArrayList
        mCurrentRunList = New ArrayList
        For Each item In CurrentResultsPaths
            mCurrentRunList.Add(System.IO.Path.GetFileNameWithoutExtension(item))
            mCurrentUserList.Add(System.IO.Path.GetFileNameWithoutExtension(System.IO.Path.GetDirectoryName(item)))
        Next

    End Sub

    Private mCurrentUserList = Nothing
    Public ReadOnly Property CurrentUserList() As ArrayList
        Get
            If mCurrentUserList Is Nothing Then ScanResults()
            Return mCurrentUserList
        End Get
    End Property

    Private mCurrentRunList = Nothing
    Public ReadOnly Property CurrentRunList() As ArrayList
        Get
            If mCurrentRunList Is Nothing Then ScanResults()
            Return mCurrentRunList
        End Get
    End Property

    Public ReadOnly Property SelectUser() As String
        Get
            If CurrentResultsPaths.Count = 0 Then Return ""
            Return CurrentResultsPaths(CurrentResultsIndex)
        End Get
    End Property

    Private Sub ChangeCurrentUsers(value)

        mCurrentUserList = Nothing
        mCurrentRunList = Nothing
        mCurrentResultsPaths = New ArrayList
        For Each yr In CurrentYYYYMMDDPaths
            Dim name = System.IO.Path.GetFileNameWithoutExtension(yr)
            If name = value Then
                RecursiveExperiments(yr)
            End If
        Next
        '        SortUsers()

    End Sub

    Private Sub ChangeCurrentYYYYMMDD()

        mCurrentYYYYMMDDPaths = New ArrayList
        mCurrentYYYYMMDDList = New ArrayList
        For Each yr In FilteredYearPaths
            For Each item In System.IO.Directory.GetDirectories(yr)
                mCurrentYYYYMMDDPaths.add(item)
                Dim name = System.IO.Path.GetFileNameWithoutExtension(item)
                If Not mCurrentYYYYMMDDList.contains(name) Then mCurrentYYYYMMDDList.add(name)
            Next
        Next
        SortYYYYMMDD()

    End Sub

    Private mCurrentYYYYMMDDList = Nothing
    Public ReadOnly Property CurrentYYYYMMDDList() As ArrayList
        Get
            If mCurrentYYYYMMDDList Is Nothing Then ChangeCurrentYYYYMMDD()
            Return mCurrentYYYYMMDDList
        End Get
    End Property

    Private mCurrentYYYYMMDDPaths = Nothing
    Public ReadOnly Property CurrentYYYYMMDDPaths() As ArrayList
        Get
            If mCurrentYYYYMMDDPaths Is Nothing Then ChangeCurrentYYYYMMDD()
            Return mCurrentYYYYMMDDPaths
        End Get
    End Property


    Private Sub ChangeCurrentYear(value)

        If value Is Nothing Then
            mFilteredYearPaths = New ArrayList
            For Each yr In FilteredMachinePaths
                For Each item In System.IO.Directory.GetDirectories(yr)
                    mFilteredYearPaths.add(item)
                Next
            Next
        Else
            mFilteredYearPaths = New ArrayList
            For Each yr In FilteredMachinePaths
                For Each item In System.IO.Directory.GetDirectories(yr)
                    If System.IO.Path.GetFileNameWithoutExtension(item) = value Then mFilteredYearPaths.add(item)
                Next
            Next
        End If
        mCurrentFilterYear = value
        ChangeCurrentYYYYMMDD()

    End Sub

    Private Sub ScanAllMachines()

        mAllMachines = New ArrayList
        mAllMachinePaths = New ArrayList
        For Each path In ServerExperPathList
            For Each machine In System.IO.Directory.GetDirectories(path)
                Dim name = System.IO.Path.GetFileNameWithoutExtension(machine)
                If Array.IndexOf(MachineArray, name) <> -1 Then
                    mAllMachinePaths.add(machine)
                    If Not mAllMachines.contains(name) Then mAllMachines.add(name)
                End If
            Next
        Next
        SortMachines()

    End Sub

    Private Sub ScanAllYears()

        mAllYears = New ArrayList
        mAllYearPaths = New ArrayList
        For Each path In AllMachinePaths
            For Each Yr In System.IO.Directory.GetDirectories(path)
                mAllYearPaths.add(Yr)
                Dim name = System.IO.Path.GetFileNameWithoutExtension(Yr)
                If Not mAllYears.contains(name) Then mAllYears.add(name)
            Next
        Next
        SortYears()

    End Sub

    Private mAllYears = Nothing
    Public ReadOnly Property AllYears() As ArrayList
        Get
            If mAllYears Is Nothing Then ScanAllYears()
            Return mAllYears
        End Get
    End Property

    Private mAllYearPaths = Nothing
    Public ReadOnly Property AllYearPaths() As ArrayList
        Get
            If mAllYearPaths Is Nothing Then ScanAllYears()
            Return mAllYearPaths
        End Get
    End Property

    Private mCurrentFilterYear As String
    Public Property CurrentFilterYear() As String
        Get
            Return mCurrentFilterYear
        End Get
        Set(ByVal value As String)
            ChangeCurrentYear(value)
        End Set
    End Property

    Private mCurrentFilterYYYYMMDD As String
    Public Property CurrentFilterYYYYMMDD() As String
        Get
            Return mCurrentFilterYYYYMMDD
        End Get
        Set(ByVal value As String)
            ChangeCurrentUsers(value)
        End Set
    End Property

    Private mCurrentFilterRun As String
    Public Property CurrentFilterRun() As String
        Get
            Return mCurrentFilterRun
        End Get
        Set(ByVal value As String)
            mCurrentFilterRun = value
        End Set
    End Property


    Private mCurrentFilterUser As String
    Public Property CurrentFilterUser() As String
        Get
            Return mCurrentFilterUser
        End Get
        Set(ByVal value As String)
            mCurrentFilterUser = value
        End Set
    End Property

    Private mCurrentFilterMachine As String
    Public Property CurrentFilterMachine() As String
        Get
            Return mCurrentFilterMachine
        End Get
        Set(ByVal value As String)
            ChangeCurrentMachine(value)
        End Set
    End Property

    Private mRestorePath As String
    Public Property RestorePath() As String
        Get
            Return mRestorePath
        End Get
        Set(ByVal value As String)
            mRestorePath = value
        End Set
    End Property

    Public Sub LaunchRestore()

        Dim objThread As New Thread(New ThreadStart(AddressOf RestoreThread))
        objThread.Name = "RestoreDiva"
        objThread.Start()

    End Sub

    Public Sub RestoreThread()



    End Sub

    Public Sub PromptRestore()

        If System.IO.Directory.Exists(RestorePath) Then

            If MsgBox(String.Format("Restore {0}", RestorePath), MsgBoxStyle.OkCancel) = MsgBoxResult.Ok Then

                LaunchRestore()

            End If

        End If

    End Sub

    Private mFilteredMachinesPaths = Nothing
    Public ReadOnly Property FilteredMachinePaths() As ArrayList
        Get
            If mFilteredMachinesPaths Is Nothing Then mFilteredMachinesPaths = AllMachinePaths
            Return mFilteredMachinesPaths
        End Get
    End Property

    Private mFilteredYearPaths = Nothing
    Public ReadOnly Property FilteredYearPaths() As ArrayList
        Get
            If mFilteredYearPaths Is Nothing Then mFilteredYearPaths = AllYearPaths
            Return mFilteredYearPaths
        End Get
    End Property

    Private mAllMachines = Nothing
    Public ReadOnly Property AllMachines() As ArrayList
        Get
            If mAllMachines Is Nothing Then ScanAllMachines()
            Return mAllMachines
        End Get
    End Property

    Private mAllMachinePaths = Nothing
    Public ReadOnly Property AllMachinePaths() As ArrayList
        Get
            If mAllMachinePaths Is Nothing Then ScanAllMachines()
            Return mAllMachinePaths
        End Get
    End Property

    '   Private mUploadServer As DivaUploadPriorityList
    '   Public Property UploadServer() As DivaUploadPriorityList
    '       Get
    '           If mUploadServer Is Nothing Then mUploadServer = New DivaUploadPriorityList
    '           Return mUploadServer
    '       End Get
    '       Set(ByVal value As DivaUploadPriorityList)
    '           mUploadServer = value
    '       End Set
    '   End Property

    Private mServerExperPathList = Nothing
    Public ReadOnly Property ServerExperPathList() As ArrayList
        Get
            '            If mServerExperPathList Is Nothing Then mServerExperPathList = UploadServer.RealRemoteExperimentPathsList
            If mServerExperPathList Is Nothing Then mServerExperPathList = ServerConfigLibrary.ServerPaths.ServerExperimentsList
            Return mServerExperPathList
        End Get
    End Property

    Public Class YearCompare

        Implements IComparer

        Public Function Compare(x As Object, y As Object) As Integer Implements System.Collections.IComparer.Compare

            Return String.Compare(y, x)

        End Function

    End Class

    ' dgp rev Sort Years
    Public Sub SortMachines()
        '        Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
        ' Sorts the values of the ArrayList using the reverse case-insensitive comparer.
        Dim myComparer = New YearCompare
        Try
            If (mAllMachines.Count > 1) Then mAllMachines.Sort(myComparer)
        Catch ex As Exception

        End Try

    End Sub

    ' dgp rev Sort Years
    Public Sub SortYYYYMMDD()
        '        Cursor.Current = System.Windows.Forms.Cursors.WaitCursor
        ' Sorts the values of the ArrayList using the reverse case-insensitive comparer.
        Dim myComparer = New YearCompare
        Try
            If (mCurrentYYYYMMDDList.Count > 1) Then mCurrentYYYYMMDDList.Sort(myComparer)
        Catch ex As Exception

        End Try

    End Sub

    Private Enum MachineNames

        H47100178 = 0
        H64779500002 = 1
        P22300031 = 2
        P69500128 = 3
        H656385004 = 4
        R65828200122 = 5

    End Enum

    Private MachineList As MachineNames

    Private MachineArray = {"H47100178", "H64779500002", "P22300031", "P69500128", "H656385004", "R65828200122"}

    Public Sub New()

    End Sub

End Class
