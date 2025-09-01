Imports HelperClasses
Imports FCS_Classes
Imports System.Threading
Imports System.Globalization

Public Class DivaExperTrackerII

    Private Shared mCurExperObj As DivaExperII
    Private Shared mCurArchiveObj As DivaExperII

    ' dgp rev 9/7/2010 
    Private Shared mXMLInfo As Dynamic = Nothing
    Public Shared ReadOnly Property XMLInfo As Dynamic
        Get
            If mXMLInfo Is Nothing Then mXMLInfo = New Dynamic("DivaExperTracker")
            Return mXMLInfo
        End Get
    End Property

    Private Shared mDefaultMachineFlag As Boolean = False

    Private Shared mCytName = Nothing

    ' dgp rev 9/6/2011 DVD Root
    Public Shared Property CytName As String
        Get
            If mCytName Is Nothing Then
                If XMLInfo.Exists("CytName") Then
                    mCytName = XMLInfo.GetSetting("CytName")
                Else
                    mCytName = Environment.GetEnvironmentVariable("ComputerName")
                End If
            End If
            Return mCytName
        End Get
        Set(ByVal value As String)
            XMLInfo.PutSetting("CytName", value)
            mCytName = value
        End Set
    End Property

    Private Shared mFirstDVDDate = Nothing
    ' dgp rev 9/6/2011 DVD Root
    Public Shared Property FirstDVDDate As String
        Get
            If mFirstDVDDate Is Nothing Then
                If XMLInfo.Exists("FirstDVDDate") Then
                    mFirstDVDDate = XMLInfo.GetSetting("FirstDVDDate")
                Else
                    mFirstDVDDate = Format(Convert.ToDateTime(DivaScanII.CurExper.XMLExperDate), "yyyyMMdd")
                    XMLInfo.PutSetting("FirstDVDDate", mFirstDVDDate)
                End If
            End If
            Return mFirstDVDDate
        End Get
        Set(ByVal value As String)
            XMLInfo.PutSetting("FirstDVDDate", value)
            mFirstDVDDate = value
        End Set
    End Property

    Private Shared mLastDVDDate = Nothing
    ' dgp rev 9/6/2011 DVD Root
    Public Shared Property LastDVDDate As String
        Get
            If mLastDVDDate Is Nothing Then
                If XMLInfo.Exists("LastDVDDate") Then
                    mLastDVDDate = XMLInfo.GetSetting("LastDVDDate")
                Else
                    mLastDVDDate = Format(Convert.ToDateTime(DivaScanII.CurExper.XMLExperDate), "yyyyMMdd")
                    XMLInfo.PutSetting("LastDVDDate", mLastDVDDate)
                End If
            End If
            Return mLastDVDDate
        End Get
        Set(ByVal value As String)
            XMLInfo.PutSetting("LastDVDDate", value)
            mLastDVDDate = value
        End Set
    End Property

    Public Shared ReadOnly Property DVDActive As String
        Get
            Return System.IO.Path.Combine(DivaDVD.DVDRoot, "Active")
        End Get
    End Property


    Public Shared ReadOnly Property DVDPath As String
        Get
            Return System.IO.Path.Combine(DivaDVD.DVDRoot, DivaExperTrackerII.DVDDisc)
        End Get
    End Property

    Public Shared ReadOnly Property DVDMax As Double
        Get
            Return 4.0
        End Get
    End Property

    ' dgp rev 11/4/2011 Calculate the Disc Name for a given path
    Public Shared Function CalcDiscName(ByVal dvdpath) As String

        Dim datearr As New ArrayList
        CalcDiscName = "Disc"
        If System.IO.Directory.Exists(dvdpath) Then
            If System.IO.Directory.GetDirectories(dvdpath).Count > 0 Then
                Dim experpath
                Dim objexper As DivaExperII
                For Each experpath In System.IO.Directory.GetDirectories(dvdpath)
                    objexper = New DivaExperII(experpath)
                    datearr.Add(Format(Convert.ToDateTime(objexper.XMLExperDate), "yyyyMMdd"))
                Next
                datearr.Sort()
                CalcDiscName = String.Format("{0}_{1}_{2}", CytName, datearr.Item(0), datearr.Item(datearr.Count - 1))
            End If
        End If

    End Function

    Private Shared mDVDDisc = Nothing
    ' dgp rev 11/4/2011 
    Public Shared ReadOnly Property DiscExists As Boolean
        Get
            DiscExists = False
            If System.IO.Directory.Exists(DivaDVD.DVDRoot) Then
                Dim path = System.IO.Path.Combine(DivaDVD.DVDRoot, DVDDisc)
                Return System.IO.Directory.Exists(path)
            End If
        End Get
    End Property

    Public Shared Property DVDDisc As String = "Active"

    ' dgp rev 9/6/2011 DVD Root
    Public Shared Property DVDDiscx As String
        Get
            If mDVDDisc Is Nothing Then
                If XMLInfo.Exists("DVDDisc") Then
                    mDVDDisc = XMLInfo.GetSetting("DVDDisc")
                Else
                    mDVDDisc = "Active"
                End If
            End If
            Return mDVDDisc
        End Get
        Set(ByVal value As String)
            XMLInfo.PutSetting("DVDDisc", value)
            mDVDDisc = value
        End Set
    End Property

    Private Shared mCurMachine = Nothing
    ' dgp rev 10/31/2011 Current Machine
    Public Shared Property CurMachine As String
        Get
            If mCurMachine Is Nothing Then
                If XMLInfo.Exists("CurMachine") Then
                    mCurMachine = XMLInfo.GetSetting("CurMachine")
                Else
                    mCurMachine = LocalMachineList(0)
                End If
            End If
            Return mCurMachine
        End Get
        Set(ByVal value As String)
            If mDefaultMachineFlag Then XMLInfo.PutSetting("CurMachine", value)
            If Not mCurMachine = value Then mXMLDatabaseDoc = Nothing
            mCurMachine = value
        End Set
    End Property

    ' dgp rev 10/31/2011 Scan Databases
    Private Shared Sub ScanDatabases()

        mLocalMachineList = New ArrayList
        Dim file = ""
        Dim machine = ""
        For Each file In System.IO.Directory.GetFiles(DivaExperTrackerII.LocalDatabasePath, "*.xml")
            machine = System.IO.Path.GetFileNameWithoutExtension(file)
            mLocalMachineList.Add(machine)
            If Not machine = "1" Then mCurMachine = machine
        Next

    End Sub

    Private Shared mLocalMachineList = Nothing
    ' dgp rev 10/31/2011 Local Machine List
    Public Shared ReadOnly Property LocalMachineList As ArrayList
        Get
            If mLocalMachineList Is Nothing Then ScanDatabases()
            Return mLocalMachineList
        End Get
    End Property

    ' dgp rev 6/1/2011
    Public Shared Function CheckLocalDatabase() As Boolean

        Return LocalMachineList.Count > 0

    End Function

    Private Shared mUniqueUserList = Nothing
    Private Shared mUniqueDateList = Nothing
    Private Shared mUniqueRunList = Nothing
    Private Shared mEachUserList = Nothing
    Private Shared mEachDateList = Nothing
    Private Shared mEachRunList = Nothing
    Private Shared mElementList = Nothing

    ' dgp rev 6/1/2011 List of users in currently selected database
    Public Shared ReadOnly Property UniqueUserList As ArrayList
        Get
            If mUniqueUserList Is Nothing Then ScanDatabase()
            Return mUniqueUserList
        End Get
    End Property

    ' dgp rev 10/31/2011 Each User List
    Public Shared ReadOnly Property EachDateList As ArrayList
        Get
            If mEachDateList Is Nothing Then ScanDatabase()
            Return mEachDateList
        End Get
    End Property

    ' dgp rev 10/31/2011 Each User List
    Public Shared ReadOnly Property EachUserList As ArrayList
        Get
            If mEachUserList Is Nothing Then ScanDatabase()
            Return mEachUserList
        End Get
    End Property

    ' dgp rev 6/1/2011 List of users in currently selected database
    Public Shared ReadOnly Property UniqueRunList As ArrayList
        Get
            If mUniqueRunList Is Nothing Then ScanDatabase()
            Return mUniqueRunList
        End Get
    End Property

    ' dgp rev 10/31/2011 Each User List
    Public Shared ReadOnly Property EachRunList As ArrayList
        Get
            If mEachRunList Is Nothing Then ScanDatabase()
            Return mEachRunList
        End Get
    End Property

    ' dgp rev 6/1/2011 List of dates in currently selected database
    Public Shared ReadOnly Property UniqueDateList As ArrayList
        Get
            If mUniqueDateList Is Nothing Then ScanDatabase()
            Return mUniqueDateList
        End Get
    End Property

    Public Shared Function GetUserList(ByVal user As String) As ArrayList

        GetUserList = New ArrayList
        If XMLDatabaseDoc IsNot Nothing Then
            Dim found = From info In XMLDatabaseDoc.Descendants("Experiment")
                        Where info.Element("User").Value.Equals(user.ToString())
                        Select info
            GetUserList.Add(found)
        End If

    End Function

    Public Delegate Sub InfoEventHandler(ByVal Message As String)
    Public Shared Event InfoEvent As InfoEventHandler

    Private Shared mXMLDatabaseDoc = Nothing

    Private Shared mXMLDatabaseEle = Nothing
    Private Shared ReadOnly Property XMLDatabaseEle As XElement
        Get
            mXMLDatabaseEle = New XElement("Experiments", From info In XMLDatabaseDoc.Descendants("Experiment")
                                                          Select info)
            Return mXMLDatabaseEle
        End Get
    End Property

    ' dgp rev 11/8/2011
    Private Shared ReadOnly Property XMLDatabaseDoc As XDocument
        Get
            If mXMLDatabaseDoc Is Nothing Then
                If System.IO.File.Exists(GetLocalDatabase()) Then
                    mXMLDatabaseDoc = XDocument.Load(GetLocalDatabase())
                End If
            End If
            Return mXMLDatabaseDoc
        End Get
    End Property

    Private Shared mScanFilteredInfo

    ' dgp rev 11/7/2011
    Private Shared mFilterHash As Hashtable
    Public Shared Property FilterHash As Hashtable
        Get
            Return mFilterHash
        End Get
        Set(ByVal value As Hashtable)
            mFilterHash = value
        End Set
    End Property

    ' dgp rev 11/8/2011 Filter the database entries
    Public Shared Sub FilterDatabase()

        ClearLists()

        If XMLDatabaseDoc Is Nothing Then Exit Sub
        If XMLDatabaseDoc.Elements.Count = 0 Then Exit Sub
        If FilterHash.Count > 0 Then
            Dim item As DictionaryEntry
            Dim tmp = XMLDatabaseEle.Elements
            Dim results
            For Each item In FilterHash
                results = New XElement("Experiments", From info In tmp
                                                      Where CStr(info.Element(XName.Get(item.Key))) = item.Value
                                                      Select info)
                tmp = results.elements
            Next
            mScanFilteredInfo = tmp
            Dim match
            For Each match In mScanFilteredInfo
                AppendElement(match)
            Next
        Else
            XMLDatabaseEle.Elements.Count()
        End If

    End Sub

    Public Shared Function FindExperiment(ByVal ele As XElement)

        FindExperiment = False
        Dim expdate = ele.<Date>.Value

    End Function
    ' dgp rev 11/8/2011 
    Public Shared ReadOnly Property ElementList
        Get
            If mElementList Is Nothing Then ScanDatabase()
            Return mElementList
        End Get
    End Property

    ' dgp rev 11/8/2011 Append Element to filtered list of experiments
    Private Shared Sub AppendElement(ByVal x As XElement)

        Dim CurUser
        Dim CurDate
        Dim CurRun

        mElementList.Add(x)
        If x.<User>.Value IsNot Nothing Then
            CurUser = x.<User>.Value
            If Not mUniqueUserList.Contains(CurUser) Then mUniqueUserList.Add(CurUser)
            mEachUserList.Add(CurUser)
        Else
            mEachUserList.Add("")
        End If
        If x.<Run>.Value IsNot Nothing Then
            CurRun = x.<Run>.Value
            If Not mUniqueRunList.Contains(CurRun) Then mUniqueRunList.Add(CurRun)
            mEachRunList.Add(CurRun)
        Else
            mEachRunList.Add("")
        End If
        If x.<Date>.Value IsNot Nothing Then
            CurDate = x.<Date>.Value
            '            CurDate = String.Format("{0}", Format(Convert.ToDateTime(CurDate), "yyyy-MMM-dd"))
            If Not mUniqueDateList.Contains(CurDate) Then mUniqueDateList.Add(CurDate)
            mEachDateList.Add(CurDate)
        Else
            mEachDateList.Add("")
        End If

    End Sub


    ' dgp rev 11/8/2011
    Private Shared Sub ClearLists()

        mUniqueUserList = New ArrayList
        mUniqueDateList = New ArrayList
        mUniqueRunList = New ArrayList
        mEachUserList = New ArrayList
        mEachDateList = New ArrayList
        mEachRunList = New ArrayList
        mElementList = New ArrayList

    End Sub

    ' dgp rev 10/19/2010
    Private Shared Function ScanDatabase() As Boolean

        ScanDatabase = False

        ClearLists()
        RaiseEvent InfoEvent(String.Format("Scan database: {0}", GetLocalDatabase()))
        If XMLDatabaseDoc IsNot Nothing Then
            Dim x As XElement
            For Each x In XMLDatabaseDoc.Elements("Experiments").Elements("Experiment")
                AppendElement(x)
            Next
        End If

        Return mUniqueUserList.Count > 0

    End Function

    ' dgp rev 6/1/2011
    Public Shared Function GetLocalDatabase() As String

        If LocalMachineList.Count = 0 Then Return ""
        If LocalMachineList.Contains(CurMachine) Then Return System.IO.Path.Combine(DivaExperTrackerII.LocalDatabasePath, CurMachine + ".xml")
        Return System.IO.Path.Combine(DivaExperTrackerII.LocalDatabasePath, LocalMachineList(0) + ".xml")

    End Function

    Private Shared mWildUsers = ""
    Public Shared Property WildUsers As String
        Get
            Return mWildUsers
        End Get
        Set(value As String)
            mWildUsers = value
        End Set
    End Property

    Private Shared mWildRuns = ""
    Public Shared Property WildRuns As String
        Get
            Return mWildRuns
        End Get
        Set(value As String)
            mWildRuns = value
        End Set
    End Property

    Public Shared Sub ScanFilteredRuns(path As String)
        For Each item In System.IO.Directory.GetDirectories(path)
            If System.IO.Path.GetFileName(item).ToLower.Contains(mWildRuns.ToString.ToLower) Then
                mFullScanFilteredResults.add(item)
                mFullScanFilteredTog.add(True)
            End If
        Next
    End Sub

    Private Shared mWildDates = ""
    Public Shared Property WildDates As String
        Get
            Return mWildDates
        End Get
        Set(value As String)
            mWildDates = value
        End Set
    End Property


    Public Shared Sub ScanFilteredUsers(path As String)
        For Each item In System.IO.Directory.GetDirectories(path)
            If System.IO.Path.GetFileName(item).ToLower.Contains(mWildUsers.ToString.ToLower) Then
                ScanFilteredRuns(item)
            End If
        Next
    End Sub

    Private Shared mWildYear = ""
    Public Shared Sub ScanFilteredDates(path As String)
        For Each item In System.IO.Directory.GetDirectories(path)
            If System.IO.Path.GetFileName(item).ToLower.Contains(mWildDates.ToString.ToLower) Then
                ScanFilteredUsers(item)
            End If
        Next
    End Sub

    Private Shared mWildSerialNumbers = ""
    Public Shared Sub ScanFilteredYears(path As String)
        For Each item In System.IO.Directory.GetDirectories(path)
            If System.IO.Path.GetFileName(item).ToLower.Contains(mWildYear.ToString.ToLower) Then
                ScanFilteredDates(item)
            End If
        Next
    End Sub

    Public ReadOnly Property UniquePath As String
        Get
            '            Return String.Format("{0}\{1}\{2}\{3}\{4}", SerialNumber, Year, DateYYYYMMDD, AssignedNCIUser, Run)
            Return ""
        End Get
    End Property

    Private Shared provider As CultureInfo = CultureInfo.InvariantCulture
    Public Shared ReadOnly Property CurrentUniqueDates As ArrayList
        Get
            CurrentUniqueDates = New ArrayList
            For Each item In FullScanFilteredSearch
                '                Dim run = item.ToString.Split(System.IO.Path.DirectorySeparatorChar)
                Dim info = item.ToString.Split("\")
                Dim run = info(info.Length - 3)
                run = Date.ParseExact(run, "yyyyMMdd", provider).ToString("yyyy-MMM-dd")
                If Not CurrentUniqueDates.Contains(run) Then CurrentUniqueDates.Add(run)
            Next
        End Get
    End Property

    Public Shared ReadOnly Property CurrentDates As ArrayList
        Get
            CurrentDates = New ArrayList
            For Each item In FullScanFilteredSearch
                '                Dim run = item.ToString.Split(System.IO.Path.DirectorySeparatorChar)
                Dim info = item.ToString.Split("\")
                Dim run = info(info.Length - 3)
                run = Date.ParseExact(run, "yyyyMMdd", provider).ToString("yyyy-MMM-dd")
                CurrentDates.Add(run)
                '                If Not CurrentDates.Contains(run) Then CurrentDates.Add(run)
            Next
        End Get
    End Property

    Public Shared ReadOnly Property CurrentUniqueMachine As ArrayList
        Get
            CurrentUniqueMachine = New ArrayList
            For Each item In FullScanFilteredSearch
                '                Dim run = item.ToString.Split(System.IO.Path.DirectorySeparatorChar)
                Dim info = item.ToString.Split("\")
                Dim run = info(info.Length - 5)
                If Not CurrentUniqueMachine.Contains(run) Then CurrentUniqueMachine.Add(run)
            Next
        End Get
    End Property

    Public Shared ReadOnly Property CurrentUniqueUsers As ArrayList
        Get
            CurrentUniqueUsers = New ArrayList
            For Each item In FullScanFilteredSearch
                '                Dim run = item.ToString.Split(System.IO.Path.DirectorySeparatorChar)
                Dim info = item.ToString.Split("\")
                Dim run = info(info.Length - 2)
                If Not CurrentUniqueUsers.Contains(run) Then CurrentUniqueUsers.Add(run)
            Next
        End Get
    End Property

    Public Shared ReadOnly Property CurrentUsers As ArrayList
        Get
            CurrentUsers = New ArrayList
            For Each item In FullScanFilteredSearch
                '                Dim run = item.ToString.Split(System.IO.Path.DirectorySeparatorChar)
                Dim info = item.ToString.Split("\")
                Dim run = info(info.Length - 2)
                CurrentUsers.Add(run)
                '                If Not CurrentUsers.Contains(run) Then CurrentUsers.Add(run)
            Next
        End Get
    End Property

    Public Shared ReadOnly Property CurrentUniqueRuns As ArrayList
        Get
            CurrentUniqueRuns = New ArrayList
            For Each item In FullScanFilteredSearch
                Dim info = item.ToString.Split("\")
                Dim run = info(info.Length - 1)
                If Not CurrentUniqueRuns.Contains(run) Then CurrentUniqueRuns.Add(run)
            Next
        End Get
    End Property

    Public Shared ReadOnly Property CurrentRuns As ArrayList
        Get
            CurrentRuns = New ArrayList
            For Each item In FullScanFilteredSearch
                Dim info = item.ToString.Split("\")
                Dim run = info(info.Length - 1)
                '                If Not CurrentRuns.Contains(run) Then CurrentRuns.Add(run)
                CurrentRuns.Add(run)
            Next
        End Get
    End Property

    Private Shared Sub FullScan()

        mFullScanFilteredResults = New ArrayList
        mFullScanFilteredTog = New ArrayList
        If System.IO.Directory.Exists(DivaExperTrackerII.RemoteFixedRoot) Then
            For Each item In System.IO.Directory.GetDirectories(DivaExperTrackerII.RemoteFixedRoot)
                Try
                    If System.IO.Path.GetFileName(item).ToLower.Contains(mWildSerialNumbers.ToString.ToLower) Then
                        ScanFilteredYears(item)
                    End If
                Catch ex As Exception

                End Try
            Next
        End If

    End Sub

    Public Shared Sub DisplayFilterRuns(wild As String)

        Dim idx = 0
        For Each item In FullScanFilteredSearch
            Dim info = item.ToString.Split("\")
            Dim run = info(info.Length - 1)
            mFullScanFilteredTog(idx) = run.ToLower.Contains(wild.ToLower)
            idx += 1
        Next

    End Sub

    Public Shared Sub DisplayFilterMachines(wild As String)

        Dim idx = 0
        For Each item In FullScanFilteredSearch
            Dim info = item.ToString.Split("\")
            Dim run = info(info.Length - 5)
            mFullScanFilteredTog(idx) = run.ToLower.Contains(wild.ToLower)
            idx += 1
        Next

    End Sub

    Public Shared Sub DisplayFilterDates(wild As String)

        Dim idx = 0
        For Each item In FullScanFilteredSearch
            Dim info = item.ToString.Split("\")
            Dim run = info(info.Length - 3)
            run = Date.ParseExact(run, "yyyyMMdd", provider).ToString("yyyy-MMM-dd")
            mFullScanFilteredTog(idx) = run.ToLower.Contains(wild.ToLower)
            idx += 1
        Next

    End Sub

    Public Shared Sub DisplayFilterUsers(wild As String)

        Dim idx = 0
        For Each item In FullScanFilteredSearch
            Dim info = item.ToString.Split("\")
            Dim user = info(info.Length - 2)
            mFullScanFilteredTog(idx) = user.ToLower.Contains(wild.ToLower)
            idx += 1
        Next

    End Sub

    Private Shared mFullScanFilteredResults = Nothing
    Private Shared mFullScanFilteredTog = Nothing
    Public Shared ReadOnly Property FullScanFilteredTog As ArrayList
        Get
            If mFullScanFilteredTog Is Nothing Then FullScan()
            Return mFullScanFilteredTog
        End Get
    End Property

    Public Delegate Sub ScanEventHandler()
    Public Shared Event ScanEvent As ScanEventHandler

    Public Shared Sub FullScanThread()

        FullScan()
        RaiseEvent ScanEvent()

    End Sub

    Public Shared Sub ForceScan()

        Dim objThread As New Thread(New ThreadStart(AddressOf FullScanThread))
        objThread.Name = "Scan Server"
        objThread.Start()

    End Sub

    Public Shared ReadOnly Property FullScanFilteredSearch As ArrayList
        Get
            If mFullScanFilteredResults Is Nothing Then FullScan()
            Return mFullScanFilteredResults
        End Get
    End Property

    Public Shared ReadOnly Property RemoteFixedRoot As String
        Get
            Return String.Format("\\{0}\{1}\{2}", FlowServerII.FlowServer, FlowServerII.ShareExperRoot, DivaExperTrackerII.ShareExperBase)

        End Get
    End Property

    Public Shared ReadOnly Property RemoteBackupRoot As String
        Get
            Return String.Format("\\{0}\{1}\{2}", FlowServerII.NewServer, FlowServerII.ShareExperRoot, DivaExperTrackerII.ShareExperBase)
        End Get
    End Property

    ' dgp rev 5/13/2011 
    Private Shared mShareExperBase = Nothing
    Public Shared ReadOnly Property ShareExperBase As String
        Get
            If mShareExperBase Is Nothing Then
                If Debugger.IsAttached Then
                    mShareExperBase = "Experiments"
                    '                    mShareExperBase = "MyTest"
                Else
                    mShareExperBase = "Experiments"
                End If
            End If
            Return mShareExperBase
        End Get
    End Property


    Private Shared mShareRoot As String = ""
    ' dgp rev 5/13/2011 Return experiment serial number
    Public Shared ReadOnly Property ShareRoot As String
        Get
            If mShareRoot = "" Then mShareRoot = FCS_Classes.NIHNet.GetSharePath(FlowServerII.ShareExperRoot)
            Return mShareRoot
        End Get
    End Property

    ' dgp rev 11/8/2011
    Public Shared Property CurExperObj As DivaExperII
        Get
            Return mCurExperObj
        End Get
        Set(ByVal value As DivaExperII)
            mCurExperObj = value
        End Set
    End Property

    ' dgp rev 11/8/2011
    Public Shared Property CurArchiveObj As DivaExperII
        Get
            Return mCurArchiveObj
        End Get
        Set(ByVal value As DivaExperII)
            mCurArchiveObj = value
        End Set
    End Property

    Private mMessage As String
    ' dgp rev 6/1/2011 
    Public Shared ReadOnly Property LocalChecksumPath As String
        Get
            Return System.IO.Path.Combine(DivaScanII.LocalUploadPath, "Checksum")
        End Get
    End Property



    ' dgp rev 11/8/2011
    Public Shared ReadOnly Property ExperimentArchived(ByVal name) As Boolean
        Get
            Try
                Return System.IO.File.Exists(System.IO.Path.Combine(LocalLogPath, name + ".xml"))
            Catch ex As Exception
                Return False
            End Try
        End Get
    End Property

    ' dgp rev 9/14/2011 retrieve the original path of the data
    Public Shared Function ServerArchivedPath(ByVal mCurArchived As String) As String

        Dim XMLDoc As XDocument
        ServerArchivedPath = ""
        Dim LogSpec = System.IO.Path.Combine(LocalLogPath, mCurArchived + ".xml")

        If System.IO.File.Exists(LogSpec) Then
            Try
                XMLDoc = XDocument.Load(LogSpec)
                Dim found = From cytometer In XMLDoc.Descendants("Relative")
                If found Is Nothing Then Exit Function
                If found.Count = 0 Then Exit Function
                ServerArchivedPath = found.First.Value
            Catch ex As Exception

            End Try
        End If

    End Function

    Public Delegate Sub RestoreEventHandler(ByVal File As String)
    Public Shared Event RestoreEvent As RestoreEventHandler

    Public Delegate Sub RestoreDoneHandler(ByVal status As Boolean)
    Public Shared Event RestoreDone As RestoreDoneHandler

    Public Delegate Sub RestoreErrorEventHandler(ByVal File As String)
    Public Shared Event RestoreErrorEvent As RestoreErrorEventHandler

    Private Shared mCurArchived As String
    ' dgp rev 11/8/2011
    Public Shared Sub RestoreLauncher(ByVal Name As String)

        mCurArchived = Name
        Dim objThread As New Thread(New ThreadStart(AddressOf RestoreLocally))
        objThread.Name = "Diva Restore"
        objThread.Start()

    End Sub

    ' dgp rev 9/26/2011 Restore Thread
    Public Shared Function RestoreLocally() As Boolean

        Dim flag = RestoreFiles()
        RaiseEvent RestoreDone(flag)
        Return flag

    End Function

    ' dgp rev 9/26/2011 Restore Thread
    Private Shared Function RestoreFiles() As Boolean

        Dim orig = OriginalArchivedPath(mCurArchived)
        Dim serv = ServerArchivedPath(mCurArchived)

        If System.IO.Directory.Exists(orig) Then Return True

        If Not System.IO.Directory.Exists(serv) Then Return False
        If Utility.Create_Tree(orig) Then
            Dim item
            For Each item In System.IO.Directory.GetFiles(serv)
                Dim Filename = System.IO.Path.GetFileName(item)
                Dim TargetPath = System.IO.Path.Combine(orig, Filename)
                Try
                    System.IO.File.Copy(item, TargetPath)
                    RaiseEvent RestoreEvent(Filename)
                Catch ex As Exception
                    RaiseEvent RestoreErrorEvent(Filename)
                End Try
            Next
            Return True
        End If
        Return False
    End Function

    ' dgp rev 9/14/2011 retrieve the original path of the data
    Public Shared Function OriginalArchivedPath(ByVal mCurArchived As String) As String

        Dim XMLDoc As XDocument
        OriginalArchivedPath = ""
        Dim LogSpec = System.IO.Path.Combine(LocalLogPath, mCurArchived + ".xml")

        If System.IO.File.Exists(LogSpec) Then
            Try
                XMLDoc = XDocument.Load(LogSpec)
                Dim found = From cytometer In XMLDoc.Descendants("AbsoluteLocal")
                If found Is Nothing Then Exit Function
                If found.Count = 0 Then Exit Function
                OriginalArchivedPath = found.First.Value
            Catch ex As Exception

            End Try
        End If

    End Function

    ' dgp rev 6/1/2011 
    Public Shared ReadOnly Property LocalLogPath As String
        Get
            Return System.IO.Path.Combine(DivaScanII.LocalUploadPath, "Log")
        End Get
    End Property

    ' dgp rev 6/1/2011 
    Public Shared ReadOnly Property LocalDatabasePath As String
        Get
            Return System.IO.Path.Combine(DivaScanII.LocalUploadPath, "Machine")
        End Get
    End Property


End Class
