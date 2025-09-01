' Name:     Diva Archive
' Author:   Donald G Plugge
' Date:     8/31/2010
' Purpose:  Scan for Diva Experiments
' 
Imports HelperClasses
Imports FCS_Classes
Imports System.Threading
Imports System.IO
Imports DivaLibrary

Public Class DivaScan

    ' use delegates for Repeat
    Delegate Sub PathEventHandler(ByVal PathSpec As String)
    Delegate Sub ScanEventHandler(ByVal PathSpec As String)
    ' use delegates for Repeat
    Delegate Sub ScanDoneHandler(ByVal Count As Int16)
    Delegate Sub RestoreDoneHandler(ByVal Count As Int16)
    ' use delegates for Repeat
    Delegate Sub UnArchivedFilteredExperHandler(ByVal Count As Int16)
    Delegate Sub ArchivedExperHandler(ByVal Count As Int16)
    Delegate Sub ArchiveBeginHandler(ByVal Count As Int16)

    Public Shared Event PathEvent As PathEventHandler
    Public Shared Event ScanDone As ScanDoneHandler
    Public Shared Event RestoreDone As RestoreDoneHandler
    Public Shared Event UnArchivedFilteredExperEvent As UnArchivedFilteredExperHandler
    Public Shared Event ArchivedExperEvent As UnArchivedFilteredExperHandler
    Public Shared Event ArchiveBeginEvent As ArchiveBeginHandler
    Public Shared Event ScanEvent As ScanEventHandler


    Public mPath As String
    Public mFile As String

    ' dgp rev 2/22/2012
    Private Shared mCurArchived As String
    Public Shared Property CurArchive As String
        Get
            Return mCurArchived
        End Get
        Set(ByVal value As String)
            mCurArchived = value
        End Set
    End Property

    ' dgp rev 2/22/2012
    Private Shared mCurExper As DivaExper
    Public Shared Property CurExper As DivaExper
        Get
            Return mCurExper
        End Get
        Set(ByVal value As DivaExper)
            mCurExper = value
        End Set
    End Property

    ' dgp rev 2/22/2012
    Private Shared mArchivedObj As DivaExper
    Public Shared Property CurRestore As DivaExper
        Get
            Return mArchivedObj
        End Get
        Set(ByVal value As DivaExper)
            mArchivedObj = value
        End Set
    End Property

    ' dgp rev 2/22/2012
    Private Shared mExperTally As Integer
    Public Shared ReadOnly Property ExperTally As Integer
        Get
            If CurExper Is Nothing Then Return 0
            Return CurExper.AllFileCount
        End Get
    End Property

    ' dgp rev 2/22/2012
    Private Shared mArchivedList As ArrayList = New ArrayList
    Public Shared ReadOnly Property ArchivedList As ArrayList
        Get
            Return mArchivedList
        End Get
    End Property

    ' dgp rev 10/7/re 
    Public Shared Sub FreeSpaceThread()

        FCS_Classes.NIHNet.CurShare = FlowServer.ShareExperRoot
        Dim objThread As New Thread(New ThreadStart(AddressOf FCS_Classes.NIHNet.ScanShares))
        objThread.Name = "ScanShares"
        objThread.Start()

    End Sub

    Private Shared mValidFCSFileList As ArrayList

    ' dgp rev 11/17/2011 
    Private Shared Sub LogOriginalSize()

        mValidFCSFileList = New ArrayList
        If System.IO.Directory.Exists(DivaScan.CurExper.LocalPath) Then
            Dim info As FileInfo
            Dim fcsfile As FCS_File
            For Each File In System.IO.Directory.GetFiles(DivaScan.CurExper.LocalPath)
                info = New FileInfo(File)
                DivaLibrary.DivaLogger.Log_Info(String.Format("{0} - Size {1}", info.FullName, info.Length))
                If info.Extension.ToLower.Contains("fcs") Then
                    fcsfile = New FCS_File(File)
                    If fcsfile.ValidData Then
                        mValidFCSFileList.Add(info.FullName)
                    Else
                        DivaLibrary.DivaLogger.Log_Info(String.Format("Invalid FCS file: {0}", info.FullName))
                    End If
                End If
            Next
        End If

    End Sub

    ' dgp rev 4/29/2011 Archive the current experiment
    Public Shared Function ArchiveExper() As Boolean

        ArchiveExper = False
        LogOriginalSize()
        If DivaScan.CurExper.TransferExper() Then
            DivaScan.CurExper.RecordExper()
            ArchiveExper = True
            If DivaScan.CurExper.BackupExper() Then
                DivaScan.CurExper.RecordExper()
                ArchiveExper = True
            End If
        End If

    End Function

    Private mExperFound As DivaExper

    Private Shared mCurFilterList As ArrayList = Nothing
    Public Shared ReadOnly Property CurFilterList As ArrayList
        Get
            Return mCurFilterList
        End Get
    End Property

    ' dgp rev 10/24/2011 Filter Experiment
    Private Shared Function FilterExper(ByVal objExper As DivaExper) As Boolean


    End Function


    ' dgp rev 2/22/2012
    Private Shared mExperDateHash As New Hashtable
    Private Shared mCopyCount = 0
    Public Shared ReadOnly Property CopyCount As Integer
        Get
            Return mCopyCount
        End Get
    End Property

    ' dgp rev 2/22/2012
    Private Shared mCopyErrorCount = 0
    Public Shared ReadOnly Property CopyErrorCount As Integer
        Get
            Return mCopyErrorCount
        End Get
    End Property

    ' dgp rev 2/22/2012
    Private Shared Sub ResetCounters()

        mCopyCount = 0
        mCopyErrorCount = 0

    End Sub

    ' dgp rev 2/22/2012
    Public Shared ReadOnly Property DVDSpaceUsed(ByVal disc As String) As Double
        Get
            Dim path = System.IO.Path.Combine(DivaLibrary.DivaDVD.DVDRoot, disc)
            Dim info = New PathSize(path)
            Return info.FolderSize
        End Get
    End Property
    Private Shared mXMLDatabaseFullSpec As String


    ' dgp rev 11/10/2011 
    Public Shared ReadOnly Property DVDSpaceUsed As Double
        Get
            Dim path = System.IO.Path.Combine(DivaLibrary.DivaDVD.DVDRoot, DivaLibrary.DivaExperTracker.DVDDisc)
            Dim info = New PathSize(path)
            Return info.FolderSize
        End Get
    End Property



    ' dgp rev 2/22/2012
    Public Class PathSize

        Private mTally = 0.0
        Public ReadOnly Property FolderSize As Double
            Get
                Return mTally
            End Get
        End Property

        ' dgp rev 2/3/09 Calculate folder size without subfolders included
        Private Sub Calc_Size(ByVal fldr As String)

            Dim item As FileInfo
            Try
                Dim di As New DirectoryInfo(fldr)
                Dim fiArr As FileInfo() = di.GetFiles()

                For Each item In fiArr
                    mTally = mTally + item.Length
                Next
                If di.GetDirectories.Count = 0 Then Exit Sub
                Dim path
                For Each path In System.IO.Directory.GetDirectories(fldr)
                    Calc_Size(path)
                Next

            Catch ex As Exception

            End Try

        End Sub

        Public Sub New(ByVal path As String)

            mTally = 0.0
            If System.IO.Directory.Exists(path) Then
                Calc_Size(path)
            End If

        End Sub

    End Class

    ' dgp rev 2/22/2012
    Private Shared mOverwriteFlag As Boolean = False
    Public Shared Property OverwriteFlag As Boolean
        Get
            Return mOverwriteFlag
        End Get
        Set(ByVal value As Boolean)
            mOverwriteFlag = value
        End Set
    End Property

    Private Shared mArchiveAllSuccessful As Integer

    ' dgp rev 11/17/2011 Archive All Filtered Exper
    Public Shared Function ArchiveFilteredExper() As Boolean

        Dim path As String
        mArchiveAllSuccessful = 0
        For Each path In DivaScan.CurFilterList
            ResetCounters()
            CurExper = AllValidExperList(path)
            If CurExper.UserAssignedFlag Then
                RaiseEvent ArchiveBeginEvent(CurExper.AllFileCount)
                If ArchiveExper() Then
                    CurExper.MoveExper()
                    mArchiveAllSuccessful += 1
                End If
            End If
        Next
        Return mArchiveAllSuccessful > 0

    End Function

    ' dgp rev 2/22/2012
    Private Shared mDaysBack = Nothing
    Public Shared Property DaysBack As Integer
        Get
            If mDaysBack Is Nothing Then
                If LocalConfigDatabase.LocalConfig.KeyExists("DaysBack") Then
                    mDaysBack = LocalConfigDatabase.LocalConfig.GetValue("DaysBack")
                Else
                    mDaysBack = 7
                    LocalConfigDatabase.LocalConfig.SetKey("DaysBack", mDaysBack)
                End If
            End If
            Return mDaysBack
        End Get
        Set(ByVal value As Integer)
            mDaysBack = value
            LocalConfigDatabase.LocalConfig.SetKey("DaysBack", mDaysBack)
        End Set
    End Property

    ' dgp rev 2/22/2012
    Private Shared mCurDate As Date = Now()
    Public Shared Property CurDate As Date
        Get
            Return mCurDate
        End Get
        Set(ByVal value As Date)
            mCurDate = value
        End Set
    End Property

    ' dgp rev 2/22/2012
    Public Shared ReadOnly Property SinceDate As Date
        Get
            Return CurDate.AddDays(-1 * mDaysBack)
        End Get
    End Property

    ' dgp rev 2/22/2012
    Private Shared mAllExperFlag As Boolean = False
    Public Shared Property AllExperFlag As Boolean
        Get
            Return mAllExperFlag
        End Get
        Set(ByVal value As Boolean)
            mAllExperFlag = value
        End Set
    End Property


    ' dgp rev 9/3/2010 Start the Scan
    Private Shared mRoot = Nothing
    Private Shared mRootsList As ArrayList = Nothing
    Public Shared ReadOnly Property RootsList As ArrayList
        Get
            If mRoot Is Nothing Then
                mRoot = HelperClasses.Utility.LocalDrives
                If LocalConfigDatabase.LocalConfig.KeyExists("DivaRoot") Then
                    mDivaRoot = LocalConfigDatabase.LocalConfig.GetValue("DivaRoot")
                    mRoot.add(mDivaRoot)
                End If
            End If
            Return mRoot
        End Get
    End Property

    Public Shared ReadOnly Property DivaRootFlag() As Boolean
        Get
            Return DivaRoot IsNot Nothing
        End Get
    End Property

    ' dgp rev 2/22/2012
    Private Shared mDivaRoot = Nothing
    Public Shared Property DivaRoot As String
        Get
            If mDivaRoot Is Nothing Then
                If LocalConfigDatabase.LocalConfig.KeyExists("DivaRoot") Then mDivaRoot = LocalConfigDatabase.LocalConfig.GetValue("DivaRoot")
            End If
            Return mDivaRoot
        End Get
        Set(ByVal value As String)
            mDivaRoot = value
            LocalConfigDatabase.LocalConfig.SetKey("DivaRoot", value)
        End Set
    End Property

    ' dgp rev 9/3/2010 Start the Scan
    Private Shared Sub StartScan()

        DivaLogger.Log_Info(String.Format("Scanning {0}", DivaRoot))
        DivaScan.ScanSystem(DivaRoot)

    End Sub

    Private Shared mArchivedExperList As ArrayList = Nothing
    Private Shared mUnArchivedExperList As ArrayList = Nothing

    ' dgp rev 2/22/2012
    Public Shared ReadOnly Property ArchivedExperList As ArrayList
        Get
            If mArchivedExperList Is Nothing Then ReScanExperimentList()
            Return mArchivedExperList
        End Get
    End Property

    ' dgp rev 2/22/2012
    Public Shared Sub ReScanExperimentList()

        mCurFilterList = New ArrayList
        mArchivedExperList = New ArrayList
        mUnArchivedExperList = New ArrayList
        RaiseEvent UnArchivedFilteredExperEvent(0)
        RaiseEvent ArchivedExperEvent(0)
        Dim item As DictionaryEntry
        For Each item In AllValidExperList
            CheckIfArchived(item.Value)
        Next

    End Sub

    ' dgp rev 2/22/2012
    Public Shared ReadOnly Property UnArchivedExperList As ArrayList
        Get
            If mUnArchivedExperList Is Nothing Then ReScanExperimentList()
            Return mUnArchivedExperList
        End Get
    End Property

    ' dgp rev 8/31/2010 
    Public Shared Sub ScanThread()

        Dim objThread As New Thread(New ThreadStart(AddressOf StartScan))
        objThread.Name = "Diva Scanner"
        objThread.Start()

    End Sub

    ' dgp rev 4/29/2011 List of all Diva Experiments found
    Private Shared mAllValidExperList As Hashtable
    Public Shared ReadOnly Property AllValidExperList As Hashtable
        Get
            Return mAllValidExperList
        End Get
    End Property

    Private Shared mFileList As ArrayList

    Private Shared Sub VerifyExperiment()

    End Sub

    Public Class ExperimentCheck

        Private mExperPath As String
        Public Sub ValidateExperiment()
            Console.WriteLine("Instance thread procedure. Data={0}", mExperPath)
        End Sub

        Public Sub New(ByVal Path As String)
            mExperPath = Path
        End Sub

    End Class

    ' dgp rev 10/24/2011 Res
    Public Shared Sub ResetFilterList()

        mCurFilterList = Nothing

    End Sub

    ' dgp rev 10/26/2011 Append to filtered list
    Private Shared Sub PassThruFilter(ByVal Exper As DivaExper)

        Dim path = Exper.LocalPath.ToLower
        If Exper IsNot Nothing Then
            ' dgp rev 10/19/2011 filter criteria: Not archived already and within date range
            DivaLibrary.DivaLogger.Log_Info(String.Format("Scanned experiment date: {0}", Exper.XMLExperDate))
            Dim date2 As Date = Exper.NormalExperDate
            DivaLogger.Log_Info(String.Format("Found {0}", DivaScan.SinceDate.Date.CompareTo(date2.Date)))
            If DivaScan.SinceDate.Date.CompareTo(date2.Date) <= 0 And DivaScan.CurDate.Date.CompareTo(date2.Date) >= 0 Then
                mCurFilterList.Add(path)
                RaiseEvent UnArchivedFilteredExperEvent(mCurFilterList.Count)
            End If
        End If

    End Sub

    Private Shared mSortedUploadDivaRunRoot = Nothing
    Public Shared ReadOnly Property SortedUploadDivaRunRoot() As ArrayList
        Get
            If mSortedUploadDivaRunRoot Is Nothing Then ScanForLastDivaUpload()
            Return mSortedUploadDivaRunRoot
        End Get
    End Property

    ' dgp rev 2020/02/11 Last Upload
    Private Shared mLastUploadDivaRunRoot = Nothing
    Public Shared ReadOnly Property LastUploadDivaRunRoot() As String
        Get
            If mLastUploadDivaRunRoot Is Nothing Then ScanForLastDivaUpload()
            Return mLastUploadDivaRunRoot
        End Get
    End Property

    Private Shared mDivaScanLog As ArrayList = New ArrayList
    Public Shared Property DivaScanLog() As ArrayList
        Get
            Return mDivaScanLog
        End Get
        Set(ByVal value As ArrayList)
            mDivaScanLog = value
        End Set
    End Property

    Private Shared Sub ScanForLastDivaUpload()

        mSortedUploadDivaRunRoot = New ArrayList
        mLastUploadDivaRunRoot = ""
        Try
            DivaScanLog.Add("Loop thru Server Roots")
            For Each main In ServerConfigLibrary.ServerPaths.ServerExperimentsList
                DivaScanLog.Add(main)
                Dim tmp As ArrayList = New ArrayList
                For Each subdir In System.IO.Directory.GetDirectories(main)
                    tmp.Add(subdir)
                Next
                If Not tmp.Count = 0 Then
                    Dim lst = New DivaRunList(tmp)
                    mSortedUploadDivaRunRoot.Add(lst.UniqueInfoList(0))
                End If
            Next
            DivaScanLog.Add("Sort List")
            DivaRunList.ListSorter = mSortedUploadDivaRunRoot
            Dim info = DivaRunList.ListSorter
            mSortedUploadDivaRunRoot = New ArrayList
            For Each item As DivaRunList.UniqueInfo In DivaRunList.ListSorter
                mSortedUploadDivaRunRoot.Add(System.IO.Path.GetDirectoryName(item.FullSpec))
            Next
            mLastUploadDivaRunRoot = mSortedUploadDivaRunRoot(0)
            DivaScanLog.Add("Assign Last Diva Upload Path")
            DivaScanLog.Add(mSortedUploadDivaRunRoot(0))
        Catch ex As Exception
            DivaScanLog.Add("Server Scan Error")
            DivaScanLog.Add(ex.Message)
        End Try

    End Sub

    ' dgp rev 10/26/2011 Append to Unarchived List
    Private Shared Sub CheckIfArchived(ByVal Exper As DivaExper)

        Dim path = Exper.LocalPath.ToLower
        If Exper.UserAssignedFlag Then

            For Each root In ServerConfigLibrary.ServerPaths.ServerExperimentsList
                Dim tst = System.IO.Path.Combine(root, Exper.UniquePath)
                If System.IO.Directory.Exists(tst) Then
                    mArchivedExperList.Add(path.ToLower)
                    RaiseEvent ArchivedExperEvent(mArchivedExperList.Count)
                    Exit Sub
                End If
            Next

        End If
        mUnArchivedExperList.Add(path.ToLower)
        PassThruFilter(Exper)


    End Sub

    Private Shared mAllExperDetails As ArrayList
    ' dgp rev 2/23/2012
    Private Shared Sub RecordExperDetails(ByVal exper)

        Dim info As New Hashtable
        info.Add("Date", Exper.DateYYYYMMDD())
        info.Add("Unique", Exper.UniqueName)
        info.Add("Path", Exper.UniquePath)
        info.Add("LocalPath", Exper.LocalPath)
        info.Add("Machine", Exper.SerialNumber)
        info.Add("User", Exper.User)
        Dim sz As DivaScan.PathSize = New DivaScan.PathSize(Exper.LocalPath)
        info.Add("Size", sz.FolderSize)
        mAllExperDetails.Add(info)

    End Sub

    ' dgp rev 10/24/2011 Append currently scanned experiment
    Private Shared Sub ProcessValidExper(ByVal Exper As DivaExper)

        '        RecordExperDetails(Exper)
        Dim Path = Exper.LocalPath
        If (Not mAllValidExperList.Contains(Path.ToLower)) Then
            mAllValidExperList.Add(Path.ToLower, Exper)
            RaiseEvent ScanEvent(Path.ToLower)
            CheckIfArchived(Exper)
        End If

    End Sub


    ' dgp rev 1/17/2012 
    Public Class UniqueClass

        Private mDVDPath2Unique = Nothing
        Public ReadOnly Property DVDPath2Unique As Hashtable
            Get
                Return mDVDPath2Unique
            End Get
        End Property


        Private mDVDDate2Path = Nothing
        ' dgp rev 11/9/2011
        Public ReadOnly Property DVDDate2Path As Hashtable
            Get
                Return mDVDDate2Path
            End Get
        End Property

        Private mDVDPath2Date = Nothing
        ' dgp rev 11/9/2011
        Public ReadOnly Property DVDPath2Date As Hashtable
            Get
                Return mDVDPath2Date
            End Get
        End Property

        Private mInvalidExperList = Nothing
        ' dgp rev 11/9/2011
        Public ReadOnly Property InvalidExperList As ArrayList
            Get
                Return mInvalidExperList
            End Get
        End Property

        Private mDuplicateExperList = Nothing
        ' dgp rev 11/9/2011
        Public ReadOnly Property DuplicateExperList As ArrayList
            Get
                Return mDuplicateExperList
            End Get
        End Property

        ' dgp rev 11/9/2011
        Private mDVDPath2Size = Nothing
        Public ReadOnly Property DVDPath2Size As Hashtable
            Get
                Return mDVDPath2Size
            End Get
        End Property

        Public Sub New(ByVal path As String)

            If System.IO.Directory.Exists(path) Then
                ScanSystem(path)
            End If

        End Sub

        ' dgp rev 1/17/2012
        Private mDVDDateArr = Nothing
        Public ReadOnly Property DVDDateArray As ArrayList
            Get
                Return mDVDDateArr
            End Get
        End Property

        Private mCurrentTree As XElement
        Private Enum ScanMatchHandler
            XMLOut = 1
            XMLIn = 2
            ArrayIn = 3
        End Enum
        Private mScanMatch As ScanMatchHandler = 2

        ' dgp rev 11/17/2011 main routine for assigning dtaa structures
        Private Function ScanTree(ByVal path As String, ByVal subtree As XElement) As XElement

            If path = "" Then Return subtree
            '        lst = New Hashtable
            Dim mCurExper As DivaExper

            Dim mFCSFlag As Boolean = False
            Dim mXMLFlag As Boolean = False

            'dgp rev 8/29/2010 does path exist
            If Not System.IO.Directory.Exists(path) Then Return subtree
            'dgp rev 8/29/2010 does path contain .fcs files

            Try

                For Each item In System.IO.Directory.GetFiles(path)
                    If (System.IO.Path.GetExtension(item).ToLower = ".fcs") Then mFCSFlag = True
                    If (System.IO.Path.GetExtension(item).ToLower = ".xml") Then mXMLFlag = True
                    If (mFCSFlag And mXMLFlag) Then Exit For
                Next

                If (mFCSFlag And mXMLFlag) Then
                    If Not mDVDPath2Size.Contains(path.ToLower) Then
                        mCurExper = New DivaLibrary.DivaExper(path)
                        If mCurExper.Valid_Exper Then
                            Dim info As DivaScan.PathSize = New DivaScan.PathSize(mCurExper.LocalPath)
                            If mDVDDateArr.Contains(mCurExper.XMLExperDate) Then
                                Dim tmp As New ArrayList
                                tmp.Add(mCurExper.LocalPath)
                                tmp.Add(mDVDDate2Path(mCurExper.XMLExperDate))
                                mDuplicateExperList.Add(tmp)
                            Else
                                mDVDDateArr.Add(mCurExper.XMLExperDate)
                                mDVDDate2Path.Add(mCurExper.XMLExperDate, mCurExper.LocalPath)
                                mDVDPath2Size.Add(mCurExper.LocalPath, info.FolderSize)
                                mDVDPath2Date.Add(mCurExper.LocalPath, mCurExper.XMLExperDate)
                                mDVDPath2Unique.Add(mCurExper.LocalPath, mCurExper.UniqueName)
                            End If
                        Else
                            mInvalidExperList.Add(mCurExper.LocalPath)
                        End If
                    End If
                End If

                Dim fld
                For Each fld In System.IO.Directory.GetDirectories(path)
                    Try
                        subtree = ScanTree(fld, subtree)
                    Catch ex As Exception

                    End Try
                Next
            Catch ex As Exception

            End Try

            Return subtree

        End Function

    End Class



    ' dgp rev 4/27/2010 recursive tree delete, replacement for system.io.directory.delete
    ' routine creates scan list, archived list and filtered list
    Public Shared Function ScanTree(ByVal path As String) As Boolean

        If path = "" Then Return False
        'If System.IO.Path.GetFileNameWithoutExtension(path).ToLower.Equals("dvd") Then Return False
        If System.IO.Path.GetFileNameWithoutExtension(path).ToLower.Equals("testexperiments") Then Return False

        Dim mFCSFlag As Boolean = False
        Dim mXMLFlag As Boolean = False

        'dgp rev 8/29/2010 does path exist
        If Not System.IO.Directory.Exists(path) Then Return True
        'dgp rev 8/29/2010 does path contain .fcs files

        Try

            For Each item In System.IO.Directory.GetFiles(path)
                If (System.IO.Path.GetExtension(item).ToLower = ".fcs") Then mFCSFlag = True
                If (System.IO.Path.GetExtension(item).ToLower = ".xml") Then mXMLFlag = True
                If (mFCSFlag And mXMLFlag) Then Exit For
            Next

            If (mFCSFlag And mXMLFlag) Then
                mCurExper = New DivaLibrary.DivaExper(path)
                DivaLogger.Log_Info(String.Format("Found {0}", path))
                If mCurExper.Valid_Exper Then ProcessValidExper(mCurExper)
            End If

            Dim fld
            For Each fld In System.IO.Directory.GetDirectories(path)
                Try
                    ScanTree(fld)
                Catch ex As Exception

                End Try
            Next
        Catch ex As Exception

        End Try

        Return True

    End Function

    Private Shared mDriveList As ArrayList

    ' dgp rev 8/31/2010 
    Private Shared mDrive = Nothing
    Private Shared ReadOnly Property Drive As String
        Get
            If mDrive Is Nothing Then mDrive = HelperClasses.Utility.LargestDrive()
            Return mDrive
        End Get
    End Property

    Private Shared DivaExper As FCSRun
    Private Shared mLocalUploadPath = Nothing
    ' dgp rev 10/19/2010 
    Public Shared ReadOnly Property LocalUploadPath As String
        Get
            If mLocalUploadPath Is Nothing Then mLocalUploadPath = System.IO.Path.Combine(FlowStructure.FlowRoot, "Upload")
            Return mLocalUploadPath
        End Get
    End Property

    ' dgp rev 10/19/2010 
    Private Shared mServerUploadPath = Nothing
    Public Shared ReadOnly Property ServerUploadPath As String
        Get
            If mServerUploadPath Is Nothing Then mServerUploadPath = System.IO.Path.Combine(FlowServer.ShareFlow, "Upload")
            Return mServerUploadPath
        End Get
    End Property

    ' dgp rev 10/19/2010 
    Private Shared mServerUploadCreated = Nothing
    Public Shared ReadOnly Property ServerUploadCreated As Boolean
        Get
            If mServerUploadCreated Is Nothing Then mServerUploadCreated = Utility.Create_Tree(ServerUploadPath)
            Return mServerUploadCreated
        End Get
    End Property


    ' dgp rev 10/19/2010 
    Private Shared mLocalUploadCreated = Nothing
    Public Shared ReadOnly Property LocalUploadExists As Boolean
        Get
            If mLocalUploadCreated Is Nothing Then mLocalUploadCreated = Utility.Create_Tree(LocalUploadPath)
            Return mLocalUploadCreated
        End Get
    End Property

    ' dgp rev 9/7/2010 
    'Private Shared mXMLInfo As Dynamic = Nothing
    'Public Shared ReadOnly Property XMLInfo As Dynamic
    '    Get
    '        If mXMLInfo Is Nothing Then mXMLInfo = New Dynamic("DivaScan")
    '        Return mXMLInfo
    '    End Get
    'End Property

    ' dgp rev 2/22/2012
    Public Shared Function SetRoot(ByVal path As String) As Boolean

        If System.IO.Directory.Exists(path) Then
            LocalConfigDatabase.LocalConfig.SetKey("DivaRoot", path)
            Return True
        End If
        Return False

    End Function

    ' dgp rev 8/29/2010 Scan System for Experiments
    Public Shared Sub ScanSystem()

        ScanSystem(DivaRoot)

    End Sub

    ' dgp rev 9/8/2010 Restore Experiment
    Public Shared Sub RestoreExper()

        Threading.Thread.Sleep(1000)

        RaiseEvent RestoreDone(10)

    End Sub

    Private Shared mArchiveList As ArrayList

    ' dgp rev 2/23/2012
    Private Shared mActiveScanFlag As Boolean = False
    Public Shared ReadOnly Property ActiveScanFlag As Boolean
        Get
            Return mActiveScanFlag
        End Get
    End Property

    ' dgp rev 2/23/2012
    Private Shared Sub Reset()

        mAllValidExperList = New Hashtable
        mCurFilterList = New ArrayList
        mArchivedExperList = New ArrayList
        mUnArchivedExperList = New ArrayList
        mAllExperDetails = New ArrayList

    End Sub

    ' dgp rev 8/29/2010 Scan System for Experiments
    Public Shared Sub ScanSystem(ByVal root As String)

        Reset()
        mActiveScanFlag = True
        Try
            ScanTree(root)
        Catch ex As Exception

        End Try

        Threading.Thread.Sleep(1000)

        RaiseEvent ScanDone(10)
        mActiveScanFlag = False

    End Sub

    ' dgp rev 2/22/2012
    Public Class DivaScanSet

        Private mInvalidPaths As ArrayList
        Private mInvalidExperiments As ArrayList
        Private mUniqueList As Hashtable
        Private mCompletePathHash As Hashtable
        Private mDuplicateExperiments As Hashtable
        Private mShortDates As Hashtable
        Private mAllExperiments As ArrayList
        Private mAllExperHash As Hashtable

        ' dgp rev 10/24/2011 Append currently scanned experiment
        Private Sub RegisterExper(ByVal Exper As DivaExper)

            Dim info As New Hashtable
            info.Add("YYYYMMDD", Exper.DateYYYYMMDD())
            info.Add("Unique", Exper.UniqueName)
            info.Add("Path", Exper.LocalPath)
            info.Add("Machine", Exper.SerialNumber)
            info.Add("User", Exper.User)
            info.Add("Date", Exper.NormalExperDate)
            info.Add("Run", Exper.Run)

            Dim sz As DivaScan.PathSize = New DivaScan.PathSize(Exper.LocalPath)
            info.Add("Size", sz.FolderSize)
            mAllExperiments.Add(info)

        End Sub


        ' dgp rev 11/17/2011 main routine for assigning dtaa structures
        Private Function ScanTreeXML(ByVal path As String) As XElement

            ScanTreeXML = Nothing

            If path = "" Then Return ScanTreeXML
            '        lst = New Hashtable
            Dim mCurExper As DivaExper

            Dim mFCSFlag As Boolean = False
            Dim mXMLFlag As Boolean = False

            'dgp rev 8/29/2010 does path exist
            If Not System.IO.Directory.Exists(path) Then Return ScanTreeXML
            'dgp rev 8/29/2010 does path contain .fcs files

            Try

                For Each item In System.IO.Directory.GetFiles(path)
                    If (System.IO.Path.GetExtension(item).ToLower = ".fcs") Then mFCSFlag = True
                    If (System.IO.Path.GetExtension(item).ToLower = ".xml") Then mXMLFlag = True
                    If (mFCSFlag And mXMLFlag) Then Exit For
                Next

                If (mFCSFlag And mXMLFlag) Then
                    mCurExper = New DivaLibrary.DivaExper(path)
                    If mCurExper.Valid_Exper Then
                        'Dim leaf As New XElement(System.IO.Path.GetDirectoryName(path))
                        Dim leaf As New XElement(String.Format("X{0}", System.IO.Path.GetFileName(path)), System.IO.Path.GetDirectoryName(path))
                        ScanTreeXML = leaf
                        RegisterExper(mCurExper)
                        '                       mAllExperiments.Add(path)
                    End If
                End If

                Dim fld
                Dim root As XElement = New XElement(String.Format("X{0}", System.IO.Path.GetFileName(path)))
                Dim idx = 0
                For Each fld In System.IO.Directory.GetDirectories(path)
                    Try
                        Dim branch As XElement = ScanTreeXML(fld)
                        If branch IsNot Nothing Then
                            If branch.Name.LocalName = String.Format("X{0}", System.IO.Path.GetFileName(fld)) Then
                                root.Add(New XElement(branch))
                            Else
                                root.Add(New XElement(branch.Name.LocalName, branch))
                            End If
                            ScanTreeXML = root
                        End If

                    Catch ex As Exception

                    End Try
                Next
            Catch ex As Exception

            End Try

            Return ScanTreeXML

        End Function

        ' dgp rev 11/17/2011 main routine for assigning dtaa structures
        Private Function ScanTree(ByVal path As String) As Boolean

            ScanTree = False

            If path = "" Then Return ScanTree
            '        lst = New Hashtable
            Dim mCurExper As DivaExper

            Dim mFCSFlag As Boolean = False
            Dim mXMLFlag As Boolean = False

            'dgp rev 8/29/2010 does path exist
            If Not System.IO.Directory.Exists(path) Then Return ScanTree
            'dgp rev 8/29/2010 does path contain .fcs files

            Try

                For Each item In System.IO.Directory.GetFiles(path)
                    If (System.IO.Path.GetExtension(item).ToLower = ".fcs") Then mFCSFlag = True
                    If (System.IO.Path.GetExtension(item).ToLower = ".xml") Then mXMLFlag = True
                    If (mFCSFlag And mXMLFlag) Then Exit For
                Next

                If (mFCSFlag And mXMLFlag) Then
                    mCurExper = New DivaLibrary.DivaExper(path)
                    If mCurExper.Valid_Exper Then RegisterExper(mCurExper)
                    '                       mAllExperiments.Add(path)
                End If

                Dim fld
                For Each fld In System.IO.Directory.GetDirectories(path)
                    ScanTree(fld)
                Next
            Catch ex As Exception

            End Try

            Return AllExperiments.Count > 0

        End Function

        ' dgp rev 2/22/2012
        Private mCurrentTree As XElement
        Public ReadOnly Property CurrentTree As XElement
            Get
                Return mCurrentTree
            End Get
        End Property

        ' dgp rev 8/29/2010 Scan System for Experiments
        Public Sub ScanSystem(ByVal root As String)

            'mCurrentTree = New XElement("Current")

            If ScanTree(root) Then

            End If

        End Sub

        ' dgp rev 1/18/2012
        Public ReadOnly Property InvalidExperiments As ArrayList
            Get
                Return mInvalidExperiments
            End Get
        End Property

        ' dgp rev 1/18/2012
        Public ReadOnly Property AllExperiments As ArrayList
            Get
                Return mAllExperiments
            End Get
        End Property

        ' dgp rev 1/18/2012
        Public ReadOnly Property DuplicateExperiments As Hashtable
            Get
                Return mDuplicateExperiments
            End Get
        End Property

        ' dgp rev 1/18/2012
        Public ReadOnly Property UniqueList As Hashtable
            Get
                Return mUniqueList
            End Get
        End Property

        ' dgp rev 1/18/2012
        Public ReadOnly Property CompletePathHash As Hashtable
            Get
                Return mCompletePathHash
            End Get
        End Property

        Private mDateKeys As ArrayList

        Private mDateSize = New Hashtable
        Public ReadOnly Property DateSize(ByVal datekey) As Double
            Get
                If DateList.Contains(datekey) Then
                    ' dgp rev 2/12/2012 Valid date
                    If Not mDateSize.containskey(datekey) Then
                        Dim tally = 0
                        Dim unique As New ArrayList
                        For Each item In AllExperiments
                            If item("YYYYMMDD") = datekey Then
                                If Not unique.Contains(item("Unique")) Then
                                    unique.Add(item("Unique"))
                                    tally += item("Size")
                                End If
                            End If
                        Next
                        mDateSize.add(datekey, tally)
                    End If
                    Return mDateSize(datekey)
                Else
                    ' dgp rev 2/12/2012 invalid date
                    Return 0
                End If
            End Get
        End Property

        Private mDateList = Nothing
        Public ReadOnly Property DateList As ArrayList
            Get
                If mDateList Is Nothing Then
                    mDateList = New ArrayList
                    For Each item In AllExperiments
                        Dim expdate = item("YYYYMMDD")
                        If Not mDateList.contains(expdate) Then mDateList.add(expdate)
                    Next
                    mDateList.sort()
                End If
                Return mDateList
            End Get
        End Property

        ' dgp rev 1/18/2012 Append a New Path to DivaDVD structure
        Public Function FilterNewPath(ByVal Exper As Hashtable) As Boolean

            FilterNewPath = False

            ' handle the unique naming of the experiment by checking for duplicates
            Dim unique = Exper("Unique")
            Dim path = Exper("Path").tolower
            If mUniqueList.ContainsKey(unique) Then
                mDuplicateExperiments.Add(path, unique)
            Else
                mUniqueList.Add(unique, path)
                ' establish the size of the valid experiment
                mCompletePathHash.Add(path, Exper("Size"))
            End If
            ' log by short date
            Dim expdate = Exper("YYYYMMDD")
            If mShortDates.ContainsKey(expdate) Then
                mShortDates(expdate).add(path)
            Else
                mDateKeys.Add(expdate)
                Dim arr As New ArrayList
                arr.Add(path)
                mShortDates.Add(expdate, arr)
            End If

        End Function

        ' dgp rev 1/19/2012 
        Private Sub Filter1AllPaths()

            Dim dates = DateList
            Dim info = DateSize(dates.Item(0))
            info = DateSize(dates.Item(0))
            '            For Each item In AllExperiments
            'FilterNewPath(item)
            'Next

            'ReorderDVDs()

        End Sub

        ' dgp rev 1/19/2012 
        Public Function GetShortDateSize(ByVal shortdate As String) As Double

            If mShortDates Is Nothing Then Return 0.0

            If Not mShortDates.Contains(shortdate) Then Return 0.0

            For Each item In shortdate
                Dim info = item
            Next
            Return 0.0

        End Function

        Private mShortSize As New Hashtable
        ' dgp rev 1/19/2012 
        Public ReadOnly Property ShortDateSize(ByVal shortdate As String) As Double
            Get
                If Not mShortSize.ContainsKey(shortdate) Then
                    Dim tally = 0.0
                    Dim datelist = ShortDates(shortdate)
                    For Each path In datelist
                        tally += CompletePathHash(path)
                    Next
                    mShortSize.Add(shortdate, tally)
                End If
                Return mShortSize(shortdate)
            End Get
        End Property

        ' dgp rev 1/19/2012 
        Private mMaxDVD As Double = 4.0
        Public Property MaxDVD As Double
            Get
                Return mMaxDVD
            End Get
            Set(ByVal value As Double)
                mMaxDVD = value
            End Set
        End Property

        Private ReadOnly Property mMaxInternal As Double
            Get
                Return (mMaxDVD * ((1000.0 ^ 3.0) / (1024.0 ^ 3.0)))
            End Get
        End Property

        ' dgp rev 1/19/2012 
        Private Function ValueNGBs(ByVal x As Double) As Double
            Return x / (1024.0 ^ 3.0)
        End Function

        Private mDVDSizeList = New ArrayList

        Private mDVDCollection As Hashtable

        ' dgp rev 1/19/2012 
        Public Sub ReorderDVDs()

            Dim tally = 0.0
            mDVDCollection = New Hashtable
            Dim mDateArray As New ArrayList

            For Each item In mDateKeys
                mDateArray.Add(item)
                If (ValueNGBs(tally + ShortDateSize(item)) > mMaxInternal) Then
                    mDVDSizeList.Add(ValueNGBs(tally))
                    mDateArray.Sort()
                    mDVDCollection.Add(String.Format("{0}_{1}", mDateArray(0), mDateArray(mDateArray.Count - 1)), mDateArray)
                    mDateArray = New ArrayList
                    tally = 0.0
                End If
                tally += ShortDateSize(item)
            Next

            mDVDSizeList.Add(ValueNGBs(tally))
            If mDateArray.Count > 0 Then mDVDCollection.Add(String.Format("{0}_{1}", mDateArray(0), mDateArray(mDateArray.Count - 1)), mDateArray)

        End Sub

        ' dgp rev 1/19/2012 
        Public ReadOnly Property ShortDates As Hashtable
            Get
                Return mShortDates
            End Get
        End Property

        Private mFilterTree As XElement

        ' dgp rev 2/9/2012 Filter the DVD Data
        Public Sub FilterAllPaths()

            mInvalidExperiments = New ArrayList
            mInvalidPaths = New ArrayList
            mDuplicateExperiments = New Hashtable
            mCompletePathHash = New Hashtable
            mUniqueList = New Hashtable
            mShortDates = New Hashtable
            mDateKeys = New ArrayList

            Filter1AllPaths()

        End Sub

        Public Function RecordAllExperiments() As Boolean

            RecordAllExperiments = False

        End Function

        ' dgp rev 1/18/2012 Initialize DVDSet
        Public Sub New(ByVal path)

            mAllExperiments = New ArrayList
            Dim info = ScanTree(path)

        End Sub

    End Class

End Class
