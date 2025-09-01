Imports System.Xml
Imports FCS_Classes
Imports HelperClasses

Public Class DivaExper

    Public Delegate Sub InfoEventHandler(ByVal Message As String)
    Public Shared Event InfoEvent As InfoEventHandler

    Public Delegate Sub CopyEventHandler(ByVal File As String)
    Public Shared Event CopyEvent As CopyEventHandler

    Public Delegate Sub CopyErrorEventHandler(ByVal File As String)
    Public Shared Event CopyErrorEvent As CopyErrorEventHandler


    ' dgp rev 2/22/2012
    Private mDivaXMLFiles = Nothing
    Public ReadOnly Property DivaXMLFiles As ArrayList
        Get
            If mDivaXMLFiles Is Nothing Then Extract_XMLFiles()
            Return mDivaXMLFiles
        End Get
    End Property

    ' dgp rev 5/13/2011 
    Private mDivaXMLDoc As System.Xml.XmlDocument
    Public ReadOnly Property DivaXMLDoc() As System.Xml.XmlDocument
        Get
            Return mDivaXMLDoc
        End Get
    End Property

    ' dgp rev 6/20/07 Is this a valid experiment
    Private mValid_Exper = Nothing
    Public ReadOnly Property Valid_Exper() As Boolean
        Get
            If mValid_Exper Is Nothing Then mValid_Exper = Validate_Exp()
            Return mValid_Exper
        End Get
    End Property

    ' dgp rev 6/20/07 is the XML file a BDFacs
    Private Function Chk_BDFacs(ByVal spec As String) As Boolean

        Chk_BDFacs = False

        Try
            Dim test = New System.Xml.XmlDocument
            Dim node As System.Xml.XmlNodeList
            test.Load(spec)
            node = test.SelectNodes("bdfacs")
            If (node.Count > 0) Then
                Chk_BDFacs = True
                mBDFACS_Node = node.Item(0)
                mDivaXMLDoc = test
            End If
        Catch ex As Exception
            Chk_BDFacs = False
        End Try

    End Function

    ' dgp rev 2/22/2012
    Private mDivaXMLFile = Nothing
    Public ReadOnly Property DivaXMLFile As String
        Get
            If mDivaXMLFile Is Nothing Then Scan_Path()
            Return mDivaXMLFile
        End Get
    End Property

    ' dgp rev 2/22/2012
    Private mRealFiles = Nothing
    Public ReadOnly Property RealFiles As ArrayList
        Get
            If mRealFiles Is Nothing Then Scan_Path()
            Return mRealFiles
        End Get
    End Property

    ' dgp rev 2/22/2012
    Public ReadOnly Property ValidExtensions As Boolean
        Get
            If Not DivaXMLExists Then Return False
            Return (RealFiles.Count > 0 And System.IO.File.Exists(DivaXMLFile))
        End Get
    End Property

    ' dgp rev 2/22/2012
    Public ReadOnly Property DivaXMLExists As Boolean
        Get
            Return (DivaXMLFile IsNot "")
        End Get
    End Property

    Public ReadOnly Property BDFacsNode As XmlNode
        Get
            If mBDFACS_Node Is Nothing Then Scan_Path()
            Return mBDFACS_Node
        End Get
    End Property

    ' dgp rev 6/20/07 scan the path for XML and FCS files
    Private Sub Scan_Path()

        mRealFiles = New ArrayList
        mDivaXMLFile = ""

        Dim mCurExpFile As String = ""
        Dim item
        Dim doc = New XmlDocument
        mBDFACS_Node = doc.CreateElement("Nothing")

        For Each item In System.IO.Directory.GetFiles(LocalPath)
            If (System.IO.Path.GetExtension(item).ToLower = ".xml") Then
                If (Chk_BDFacs(item)) Then mDivaXMLFile = item
            End If
            If (System.IO.Path.GetExtension(item).ToLower = ".fcs") Then mRealFiles.Add(System.IO.Path.GetFileName(item).ToUpper)
        Next

    End Sub

    '  dgp rev 6/20/07   Private Function File_Names() As Collection
    Private Sub Extract_XMLFiles()

        Dim tmp_node As XmlNode

        mDivaXMLFiles = New ArrayList
        For Each tmp_node In BDFacsNode.SelectNodes("experiment/specimen/tube/data_filename")
            mDivaXMLFiles.Add(tmp_node.FirstChild.Value.ToUpper)
        Next

    End Sub

    Private mBDFACS_Node As XmlNode = Nothing
    Private mStatus As String

    ' dgp rev 5/13/2011 
    Public ReadOnly Property Status As String
        Get
            Return mStatus
        End Get
    End Property


    ' Earliest Begin Time
    Private mBTim = Nothing
    Public ReadOnly Property BTim() As Date
        Get
            If mBTim Is Nothing Then mBTim = ExtractBTim()
            Return mBTim
        End Get
    End Property

    ' dgp rev 6/20/07 Run Number
    Private mRun = Nothing
    Private mRunNum = Nothing

    ' dgp rev 2/22/2012 
    Public ReadOnly Property RunNum() As Integer
        Get
            If mRunNum Is Nothing Then mValidRun = ValidRunScan()
            Return mRunNum
        End Get
    End Property


    ' dgp rev 2/22/2012 
    Private mValidRun = Nothing
    Public ReadOnly Property Run() As String
        Get
            If mRun Is Nothing Then mValidRun = ValidRunScan()
            Return mRun
        End Get
    End Property

    ' dgp rev 2/22/2012 
    Public ReadOnly Property ValidRun() As Boolean
        Get
            If mValidRun Is Nothing Then mValidRun = ValidRunScan()
            Return mValidRun
        End Get
    End Property

    ' dgp rev 2/22/2012 
    Private Function ValidRunScan() As Boolean

        ValidRunScan = False
        Dim spc_node As XmlNode
        Dim run As String

        Dim RunNum As Integer

        Dim file_list As New Collection

        Dim run_flag As Boolean = False

        For Each spc_node In BDFacsNode.SelectNodes("experiment/specimen")
            run = spc_node.Attributes.Item(0).Value
            Try
                RunNum = CInt(run.Substring(1))
            Catch ex As Exception
                RunNum = 0
            End Try
            If (run.ToLower.StartsWith("r") And RunNum > 0) Then
                ValidRunScan = True
                mRunNum = RunNum
                mRun = run
                Exit Function
            End If
        Next

    End Function

    Private m_fcsfiles As ArrayList
    Private mBTimOrder As ArrayList
    Private mFirstBTim
    Private mMultipleDates
    Private mDate

    ' sort by BTim
    Private Sub ScanValidFCSFiles()

        Dim item
        Dim objFCS As FCS_Classes.FCS_File

        m_fcsfiles = New ArrayList
        Dim unsorted As New Hashtable
        Dim dup As New ArrayList

        Dim DateTracker As New ArrayList
        RaiseEvent InfoEvent(String.Format("Scan files in {0}", LocalPath))
        For Each item In System.IO.Directory.GetFiles(LocalPath)
            RaiseEvent InfoEvent(String.Format("...{0}", item))
            objFCS = New FCS_Classes.FCS_File(item)
            If (objFCS.Valid) Then
                m_fcsfiles.Add(item)
            End If
        Next

    End Sub

    ' dgp rev 8/15/2011
    Public ReadOnly Property FileCount
        Get
            If m_fcsfiles Is Nothing Then Return 0
            Return m_fcsfiles.Count
        End Get
    End Property

    ' sort by BTim
    Private Function BTimSort() As Boolean

        BTimSort = False

        Dim item
        Dim objFCS As FCS_Classes.FCS_File

        Dim BTim As New Hashtable
        Dim SRT As New ArrayList

        m_fcsfiles = New ArrayList
        Dim unsorted As New Hashtable
        Dim dup As New ArrayList

        Dim DateTracker As New ArrayList
        For Each item In System.IO.Directory.GetFiles(LocalPath)
            objFCS = New FCS_Classes.FCS_File(item)
            If (objFCS.Valid) Then
                If (objFCS.Header.ContainsKey("$BTIM")) Then
                    If (unsorted.ContainsKey(objFCS.Header("$BTIM"))) Then
                        dup.Add(objFCS.FullSpec)
                    Else
                        unsorted.Add(objFCS.Header("$BTIM"), objFCS)
                        BTim.Add(objFCS.Header("$BTIM"), System.IO.Path.GetFileName(item))
                        SRT.Add(objFCS.Header("$BTIM"))
                    End If
                End If
                If (objFCS.Header.ContainsKey("$DATE") And Not DateTracker.Contains(objFCS.Header("$DATE"))) _
                Then DateTracker.Add(objFCS.Header("$DATE"))
            End If
        Next

        SRT.Sort()
        mBTimOrder = New ArrayList
        For Each item In SRT
            mBTimOrder.Add(BTim(item))
            m_fcsfiles.Add(unsorted(item))
        Next

        unsorted = Nothing
        ' dgp rev 7/1/09 flag the run for multiple dates
        mMultipleDates = (DateTracker.Count > 1)
        BTimSort = (mBTimOrder.Count > 0)
        If (BTimSort) Then
            mFirstBTim = SRT(0)
            mDate = DateTracker.Item(0)
        End If

    End Function

    '  dgp rev 6/20/07   Private Function File_Names() As Collection
    Private Function ExtractBTim() As Date

        Dim spc_node, tub_node As XmlNode
        Dim chktime As Date
        Dim node As XmlNodeList
        Dim idx As Integer = -1

        mBTim = Now()
        Dim run_flag As Boolean = False
        For Each spc_node In BDFacsNode.SelectNodes("experiment/specimen")
            If spc_node.Attributes.Item(0).Value = Run Then
                For Each tub_node In spc_node.SelectNodes("tube")
                    If tub_node.SelectNodes("date").Count > 0 Then
                        node = tub_node.SelectNodes("date")
                        If node.Count > 0 Then
                            If Date.TryParse(node.Item(0).InnerText, chktime) Then
                                ' dgp rev 6/22/07 the earliest date with the run
                                If chktime < mBTim Then mBTim = chktime
                            End If
                        End If
                    End If
                Next
            End If
        Next
        Return mBTim

    End Function

    Private mSerialNumber = Nothing
    Private mXMLExperDate = Nothing
    Private mNormExperDate = Nothing
    Private mExperName = Nothing

    Private mXMLRead As Boolean = False
    Private mXMLError As Boolean = False

    ' dgp rev 5/13/2011 Return experiment serial number
    Public ReadOnly Property MonthDay As String
        Get
            Return Format(NormalExperDate, "MMM-dd")
        End Get
    End Property

    ' dgp rev 5/13/2011 Return experiment serial number
    Public ReadOnly Property Year As String
        Get
            Return Format(NormalExperDate, "yyyy")
        End Get
    End Property

    ' dgp rev 5/13/2011 Return experiment serial number
    Public ReadOnly Property XMLExperDate As String
        Get
            If mXMLExperDate Is Nothing Then ExtraInfo()
            Return mXMLExperDate
        End Get
    End Property

    ' dgp rev 5/13/2011 Return experiment collection date
    Public ReadOnly Property DateYYYYMMDD As String
        Get
            Return Format(NormalExperDate, "yyyyMMdd")
        End Get
    End Property

    Public ReadOnly Property DateddMMyyyy As String
        Get
            Return Format(NormalExperDate, "dd-MMM-yyyy")
        End Get
    End Property
    Public ReadOnly Property Timehhmm As String
        Get
            Return Format(NormalExperDate, "hh!mm")
        End Get
    End Property

    ' dgp rev 5/13/2011 Return experiment serial number
    Public ReadOnly Property User As String
        Get
            If mExperName Is Nothing Then ExtraInfo()
            Return mExperName
        End Get
    End Property

    ' dgp rev 5/13/2011 Return experiment serial number
    Public ReadOnly Property SerialNumber As String
        Get
            If mSerialNumber Is Nothing Then ExtraInfo()
            Return mSerialNumber
        End Get
    End Property

    ' dgp rev 5/13/2011 Exper checksums
    Private mExperInfo As ChecksumRun = Nothing
    Public ReadOnly Property ExperInfo As ChecksumRun
        Get
            If mExperInfo Is Nothing Then mExperInfo = New ChecksumRun(New FCSRun(LocalPath))
            Return mExperInfo
        End Get
    End Property

    Private mCheckSumDoc As XDocument
    Private mExperElement As XElement = Nothing

    Private ReadOnly Property ExperElement As XElement
        Get
            Try
                mExperElement =
                    New XElement("Experiment",
                                      New XElement("Timestamp", New XAttribute("modified", DateTime.Now)),
                                      New XElement("Date", XMLExperDate),
                                      New XElement("Unique", UniqueName),
                                      New XElement("ShareName", DivaLibrary.DivaScan.LastUploadDivaRunRoot),
                                      New XElement("Relative", CurrentFullServerUploadTarget),
                                      New XElement("AbsoluteLocal", LocalPath),
                                      New XElement("User", User),
                                      New XElement("Run", Run),
                                      New XElement("Machine", SerialNumber),
                                      New XElement("Checksums",
                                        From sc In CheckSumList
                                        Select
                                            ne = New XElement("File", sc.Key.ToString, New XAttribute("id", sc.Value.ToString))
                                    )
                                )

            Catch ex As Exception
                mMessage = ex.Message
                mExperElement =
                    New XElement("Experiment",
                                      New XElement("Timestamp", New XAttribute("modified", DateTime.Now)),
                                      New XElement("Error", ex.Message),
                                      New XElement("Date", XMLExperDate))
            End Try

            Return mExperElement
        End Get
    End Property

    Private Shared mUniqueName = "UNK"
    Public ReadOnly Property UniqueName
        Get
            Dim dat = Format(NormalExperDate, "yyyy-MMM-dd")
            Dim tim = Format(NormalExperDate, "HH-mm")
            mUniqueName = String.Format("{0}_{1}_{2}_{3}_{4}", SerialNumber, dat, tim, AssignedNCIUser, Run).Replace(" ", "_")
            Return mUniqueName
        End Get
    End Property


    ' dgp rev 10/19/2010
    Private Function CreateChksumXML(ByVal path As String, ByVal ChkSumLst As Hashtable) As Boolean

        CreateChksumXML = False

        Dim arr = ChkSumLst.Keys

        RaiseEvent InfoEvent(String.Format("Create checksum: {0}", path))
        Try

            Dim ChkSumDict As New Dictionary(Of String, String)
            For Each item In ChkSumLst
                ChkSumDict.Add(item.key, item.value)
            Next

            mCheckSumDoc =
                New XDocument(
                    New XDeclaration("1.0", "utf-8", "yes"), ExperElement)

            Console.WriteLine(mCheckSumDoc)
            mCheckSumDoc.Save(path)
            CreateChksumXML = True
            RaiseEvent InfoEvent(String.Format("Success: {0}", path))

        Catch ex As Exception
            RaiseEvent InfoEvent(String.Format("Failure: {0}", path))
            CreateChksumXML = False
            mMessage = ex.Message
        End Try

    End Function

    Private mMainTree As XElement
    Private mNewBranch As XElement

    Private Function ScanUsers(ByVal user) As ArrayList

        ScanUsers = New ArrayList
        If System.IO.File.Exists(LocalDivaDatabase) Then
            mMainTree = XElement.Load(LocalDivaDatabase)
        End If

    End Function

    ' dgp rev 5/31/2011 Remote machine path
    Private mRemoteChecksumPath = Nothing
    Public ReadOnly Property RemoteChecksumPath As String
        Get
            If mRemoteChecksumPath Is Nothing Then
                mRemoteChecksumPath = ""
                For Each item In ServerConfigLibrary.ServerPaths.ServerDatabaseList
                    Dim tst = System.IO.Path.Combine(item, "Checksum")
                    If System.IO.Directory.Exists(tst) Then
                        mRemoteChecksumPath = tst
                        Exit For
                    End If
                Next
            End If
            Return mRemoteChecksumPath
        End Get
    End Property

    ' dgp rev 5/31/2011 Remote machine path
    Private mRemoteMachinePath = Nothing
    Public ReadOnly Property RemoteMachinePath As String
        Get
            If mRemoteMachinePath Is Nothing Then
                mRemoteMachinePath = ""
                For Each item In ServerConfigLibrary.ServerPaths.ServerDatabaseList
                    Dim tst = System.IO.Path.Combine(item, "Machine")
                    If System.IO.Directory.Exists(tst) Then
                        mRemoteMachinePath = tst
                        Exit For
                    End If
                Next
            End If
            Return mRemoteMachinePath
        End Get
    End Property

    ' dgp rev 5/31/2011 Remote machine file
    Public ReadOnly Property RemoteMachineFile As String
        Get
            Return System.IO.Path.Combine(RemoteMachinePath, SerialNumber + ".xml")
        End Get
    End Property

    ' dgp rev 10/19/2010
    Public Function UpdateDatabaseXML() As Boolean

        UpdateDatabaseXML = False

        RaiseEvent InfoEvent(String.Format("Update database: {0}", LocalDivaDatabase))
        If System.IO.File.Exists(LocalDivaDatabase) Then
            Dim XMLDoc = XDocument.Load(LocalDivaDatabase)
            Dim found = From info In XMLDoc.Descendants("Experiment")
                        Where info.Elements("Date").Value = XMLExperDate AndAlso _
                        info.Elements("Machine").Value = SerialNumber
            If found.Count = 0 Then
                mMainTree = XElement.Load(LocalDivaDatabase)
                Dim firstExper As XElement = mMainTree.Element("Experiment")
                firstExper.AddBeforeSelf(ExperElement)
                UpdateDatabaseXML = True
            Else
                UpdateDatabaseXML = mOverWrite
            End If
        Else
            mMainTree = New XElement("Experiments", ExperElement)
            UpdateDatabaseXML = True
        End If
        If UpdateDatabaseXML Then
            If Not mOverWrite Then mMainTree.Save(LocalDivaDatabase)
            If Utility.Create_Tree(RemoteMachinePath) Then
                Dim TargetPath = System.IO.Path.Combine(RemoteMachinePath, System.IO.Path.GetFileName(LocalDivaDatabase))
                Try
                    System.IO.File.Copy(LocalDivaDatabase, TargetPath, True)
                Catch ex As Exception

                End Try
            End If
        End If

    End Function

    ' dgp rev 5/13/2011 Local Checksum file
    Private mLocalChecksum = Nothing
    Public ReadOnly Property LocalChecksumFile As String
        Get
            Return System.IO.Path.Combine(DivaExperTracker.LocalChecksumPath, ExperInfo.FirstChecksum + ".xml")
        End Get
    End Property

    Public ReadOnly Property RemoteChecksumFile As String
        Get
            Return System.IO.Path.Combine(RemoteChecksumPath, ExperInfo.FirstChecksum + ".xml")
        End Get
    End Property

    ' dgp rev 5/24/2011 Local database
    Public ReadOnly Property LocalDivaDatabase As String
        Get
            Return System.IO.Path.Combine(DivaExperTracker.LocalDatabasePath, SerialNumber + ".xml")
        End Get
    End Property

    ' dgp rev 5/24/2011 Local database
    Public ReadOnly Property LocalLogFile As String
        Get
            Return System.IO.Path.Combine(DivaExperTracker.LocalLogPath, UniqueName + ".xml")
        End Get
    End Property

    ' dgp rev 5/24/2011 Local database
    Public ReadOnly Property LocalDivaExper As String
        Get
            Return System.IO.Path.Combine(DivaExperTracker.LocalDatabasePath, "experiments.xml")
        End Get
    End Property

    ' dgp rev 5/13/2011
    Private mProtocolFlag As Boolean = False
    Public Property ProtocolFlag As Boolean
        Get
            Return mProtocolFlag
        End Get
        Set(ByVal value As Boolean)
            mProtocolFlag = value
        End Set
    End Property

    ' dgp rev 5/13/2011
    Private mCheckSumList As Hashtable
    Public ReadOnly Property CheckSumList As Hashtable
        Get
            Return ExperInfo.BaseRun.ChkSum_List
        End Get
    End Property

    ' dgp rev 5/13/2011 
    Private mArchiveStatus As Boolean = False
    Public Property ArchiveStatus As Boolean
        Get
            Return mArchiveStatus
        End Get
        Set(ByVal value As Boolean)
            mArchiveStatus = value
        End Set
    End Property

    ' dgp rev 5/13/2011 
    Private mProtocol As FCSTable
    Public Property Protocol As FCSTable
        Get
            Return mProtocol
        End Get
        Set(ByVal value As FCSTable)
            mProtocol = value
        End Set
    End Property

    Public ReadOnly Property NewUniquePath As String
        Get
            Return String.Format("{3}\{0}_{1}_{2}_{3}_{4}", SerialNumber, DateddMMyyyy, Timehhmm, AssignedNCIUser, Run)
        End Get
    End Property

    Public ReadOnly Property UniquePath As String
        Get
            Return String.Format("{0}\{1}\{2}\{3}\{4}", SerialNumber, Year, DateYYYYMMDD, AssignedNCIUser, Run)
        End Get
    End Property

    ' dgp rev 2020/02/11 Upload Location
    Private mCurrentServerUploadRoot As String = DivaScan.LastUploadDivaRunRoot
    Public Property CurrentServerUploadRoot() As String
        Get
            Return mCurrentServerUploadRoot
        End Get
        Set(ByVal value As String)
            mCurrentServerUploadRoot = value
        End Set
    End Property

    ' dgp rev 2020/02/11 Upload path
    Public ReadOnly Property CurrentFullServerUploadTarget As String
        Get
            '            Return System.IO.Path.Combine(CurrentServerUploadRoot, UniquePath)
            Return System.IO.Path.Combine(DivaScan.LastUploadDivaRunRoot, UniquePath)
        End Get
    End Property
    ' dgp rev 5/13/2011 
    Private mBackupTargetPath = Nothing
    Public ReadOnly Property RemoteBackupPath As String
        Get
            If mBackupTargetPath Is Nothing Then mBackupTargetPath = String.Format("{0}\{1}", DivaExperTracker.RemoteBackupRoot, UniquePath)
            Return mBackupTargetPath
        End Get
    End Property

    Private mMessage As String

    ' dgp rev 5/31/2011 Transfer the checksum file to the server
    Private Function TransferChecksumFile() As Boolean

        TransferChecksumFile = True
        Try
            Utility.Create_Tree(RemoteChecksumPath)
            System.IO.File.Copy(LocalChecksumFile, RemoteChecksumFile, True)

        Catch ex As Exception
            TransferChecksumFile = False
        End Try

    End Function

    ' dgp rev 5/31/2011
    Public Function LogExperiment() As Boolean

        Dim LocalValid = False
        LogExperiment = False

        RaiseEvent InfoEvent(String.Format("Log experiment: {0}", LocalLogFile))
        If Utility.Create_Tree(DivaExperTracker.LocalLogPath) Then
            If System.IO.File.Exists(LocalLogFile) Then
                Dim XMLDoc = XDocument.Load(LocalLogFile)
                Dim found = From info In XMLDoc.Descendants("Experiment")
                            Where info.Elements("Date").Value = XMLExperDate AndAlso _
                            info.Elements("Machine").Value = SerialNumber
                If found.Count = 0 Then
                    mMainTree = XElement.Load(LocalLogFile)
                    Dim firstExper As XElement = mMainTree.Element("Experiment")
                    firstExper.AddBeforeSelf(ExperElement)
                    LocalValid = True
                Else
                    LocalValid = mOverWrite
                End If
            Else
                mMainTree = New XElement("Experiments", ExperElement)
                LocalValid = True
            End If
        Else
            mMessage = "Unable to create local path"
        End If


    End Function



    ' dgp rev 5/31/2011
    Public Function RecordDatabase() As Boolean

        Dim LocalValid = False
        RecordDatabase = False
        If Utility.Create_Tree(DivaExperTracker.LocalDatabasePath) Then
            LocalValid = True
            If System.IO.File.Exists(LocalDivaDatabase) Then
                ' dgp rev 10/20/2011 strip out any old reference
                Dim XMLDoc As XDocument = XDocument.Load(LocalDivaDatabase)
                XMLDoc.Descendants("Experiment").Where(Function(X) X.Element("Date").ToString.Contains(XMLExperDate)).Remove()
                XMLDoc.Save(LocalDivaDatabase)

                mMainTree = XElement.Load(LocalDivaDatabase)
                Dim firstExper As XElement = mMainTree.Element("Experiment")
                If firstExper Is Nothing Then
                    mMainTree = New XElement("Experiments", ExperElement)
                Else
                    firstExper.AddBeforeSelf(ExperElement)
                End If
            Else
                mMainTree = New XElement("Experiments", ExperElement)
            End If

            If LocalValid Then
                If Not mOverWrite Then mMainTree.Save(LocalDivaDatabase)
                If Utility.Create_Tree(RemoteMachinePath) Then
                    Dim TargetPath = System.IO.Path.Combine(RemoteMachinePath, System.IO.Path.GetFileName(LocalDivaDatabase))
                    Try
                        System.IO.File.Copy(LocalDivaDatabase, TargetPath, True)
                        RecordDatabase = True
                    Catch ex As Exception

                    End Try
                End If
            Else
                mMessage = "No valid database file"
            End If
        Else
            mMessage = "Unable to create local path"
        End If


    End Function

    ' dgp rev 5/31/2011
    Public Function RecordChecksum() As Boolean

        Dim LocalValid = False
        RecordChecksum = False
        If Valid_Exper Then
            If Utility.Create_Tree(DivaExperTracker.LocalChecksumPath) Then
                If Not System.IO.File.Exists(LocalChecksumFile) Then
                    If CreateChksumXML(LocalChecksumFile, CheckSumList) Then LocalValid = True
                Else
                    Try
                        LocalValid = True
                    Catch ex As Exception

                    End Try
                End If
                If LocalValid Then
                    If TransferChecksumFile() Then
                        RecordChecksum = True
                    Else
                        mMessage = "Error transfering database"
                    End If
                Else
                    mMessage = "Error with local database"
                End If
            Else
                mMessage = "Error creating upload path"
            End If
        Else
            mMessage = "Invalid Experiment"
        End If

    End Function


    Private mLogDoc As XDocument
    ' dgp rev 9/7/2011 Update the log file
    Private Function CreateLogFile() As Boolean

        Dim LogElement As XElement = ExperElement
        mLogDoc =
            New XDocument(
                New XDeclaration("1.0", "utf-8", "yes"), LogElement)
        If Utility.Create_Tree(DivaExperTracker.LocalLogPath) Then
            mLogDoc.Save(LocalLogFile, OverWrite)
        End If
        Try

        Catch ex As Exception
            Return False
        End Try
        Return True

    End Function


    ' dgp rev 5/28/2011
    Public Function RecordExper() As Boolean

        If Valid_Exper Then
            RaiseEvent InfoEvent(String.Format("{0}", "Record checksum"))
            If RecordChecksum() Then
                RaiseEvent InfoEvent(String.Format("{0}", "Create Log"))
                CreateLogFile()
                RaiseEvent InfoEvent(String.Format("{0}", "Record Database"))
                Return RecordDatabase()
            End If
        End If
        Return False

    End Function

    Private mOverWrite As Boolean = False
    Public Property OverWrite As Boolean
        Get
            Return mOverWrite
        End Get
        Set(ByVal value As Boolean)
            mOverWrite = value
        End Set
    End Property

    Private Shared mCurArchive As String

    Private mCurArchivedSpec As String
    Private mCurArchivedExists As Boolean
    Private mNoArchives As Boolean = False


    Public Shared ReadOnly Property ArchivesList As ArrayList
        Get
            ArchivesList = New ArrayList
            For Each item In System.IO.Directory.GetFiles(DivaExperTracker.LocalLogPath)
                ArchivesList.Add(System.IO.Path.GetFileNameWithoutExtension(item))
            Next

        End Get
    End Property
    ' dgp rev 8/24/2011 
    Public Shared ReadOnly Property ArchivesExists As Boolean
        Get
            ArchivesExists = False
            If System.IO.Directory.Exists(DivaExperTracker.LocalLogPath) Then
                If System.IO.Directory.GetFiles(DivaExperTracker.LocalLogPath).Count > 0 Then
                    ArchivesExists = True
                End If
            End If
        End Get
    End Property

    ' dgp rev 8/13/2012
    Public Function BackupExper() As Boolean

        BackupExper = True
        Exit Function

        If Not System.IO.Directory.Exists(ServerConfigLibrary.ServerPaths.NciServerPath) Then Exit Function
        Dim remote = System.IO.Path.Combine(ServerConfigLibrary.ServerPaths.NciServerPath, UniquePath)

        If mOverWrite Then
            If System.IO.Directory.Exists(remote) Then
                System.IO.Directory.Delete(remote, True)
            End If
        End If

        AddHandler Utility.CopyEvent, AddressOf Propragate_Copy
        AddHandler Utility.CopyErrorEvent, AddressOf Propragate_Error

        If (HelperClasses.Utility.Create_Tree(remote)) Then
            Try
                Utility.DirectoryCopy(LocalPath, remote)
                If System.IO.Directory.Exists(remote) Then
                    BackupExper = True
                    mArchiveStatus = True
                End If
            Catch ex As Exception
                mArchiveStatus = False
            End Try
        End If

        If TransferExper Then
            If (mProtocolFlag) Then
                Try
                    RaiseEvent InfoEvent(String.Format("{0}", "Include Protocol"))
                    System.IO.File.Copy(Protocol.FullSpec, System.IO.Path.Combine(remote, Protocol.ProtocolName + ".xml"))
                Catch ex As Exception

                End Try
            End If
        End If

    End Function

    Private mTransferStatusLog As ArrayList = New ArrayList
    Public Property TransferStatusLog() As ArrayList
        Get
            Return mTransferStatusLog
        End Get
        Set(ByVal value As ArrayList)
            mTransferStatusLog = value
        End Set
    End Property


    ' dgp rev 4/29/2011
    ' dgp rev 2020/02/11 Transfer
    Public Function TransferExper() As Boolean

        TransferExper = False

        If ServerConfigLibrary.ServerPaths.ServerExperimentsList.Count = 0 Then Exit Function
        For Each item In ServerConfigLibrary.ServerPaths.ServerExperimentsList
            TransferStatusLog.Add(item)
        Next

        If mOverWrite Then
            If System.IO.Directory.Exists(CurrentFullServerUploadTarget) Then
                System.IO.Directory.Delete(CurrentFullServerUploadTarget, True)
            End If
        End If

        AddHandler Utility.CopyEvent, AddressOf Propragate_Copy
        AddHandler Utility.CopyErrorEvent, AddressOf Propragate_Error


        TransferStatusLog.Add("Last Diva Root Path...")
        TransferStatusLog.Add(DivaScan.LastUploadDivaRunRoot)

        TransferStatusLog.Add("Current Upload Root...")
        TransferStatusLog.Add(CurrentServerUploadRoot)

        TransferStatusLog.Add("Creating Path...")
        TransferStatusLog.Add(CurrentFullServerUploadTarget)
        If (HelperClasses.Utility.Create_Tree(CurrentFullServerUploadTarget)) Then
            TransferStatusLog.Add("Transfer Starting...")
            TransferStatusLog.Add(String.Format("{0} to {1}", LocalPath, CurrentFullServerUploadTarget))
            Try
                Utility.DirectoryCopy(LocalPath, CurrentFullServerUploadTarget)
                If System.IO.Directory.Exists(CurrentFullServerUploadTarget) Then
                    TransferExper = True
                    mArchiveStatus = True
                End If
            Catch ex As Exception
                TransferStatusLog.Add("Trassnfer Error")
                TransferStatusLog.Add(ex.Message)
                mArchiveStatus = False
            End Try
        Else
            TransferStatusLog.Add("Unable to create path...")
            TransferStatusLog.Add(CurrentFullServerUploadTarget)
        End If

        If TransferExper Then
            If (mProtocolFlag) Then
                Try
                    RaiseEvent InfoEvent(String.Format("{0}", "Include Protocol"))
                    System.IO.File.Copy(Protocol.FullSpec, System.IO.Path.Combine(CurrentFullServerUploadTarget, Protocol.ProtocolName + ".xml"))
                Catch ex As Exception

                End Try
            End If
        End If

    End Function

    ' dgp rev 11/2/2011 Rename DVD Path
    ' 
    Private Sub RenameDVDPath()

        Dim newname = DivaExperTracker.CalcDiscName(DivaExperTracker.DVDPath)
        Dim source = System.IO.Path.Combine(DivaDVD.DVDRoot, DivaExperTracker.DVDDisc)
        Dim target = System.IO.Path.Combine(DivaDVD.DVDRoot, newname)
        Try
            System.IO.Directory.Move(source, target)
        Catch ex As Exception

        End Try

    End Sub

    Private mCurDVD As String
    Private mDVDExperPath As String
    Public ReadOnly Property DVDExperPath As String
        Get
            Return System.IO.Path.Combine(DivaExperTracker.DVDPath, UniqueName)
        End Get
    End Property

    ' dgp rev 11/4/2011 Is there sufficient DVD Disc space?
    Private Function DVDDiscSpaceExists() As Boolean

        Dim dvdspace = New DivaScan.PathSize(DivaExperTracker.DVDPath)
        Dim experspace = New DivaScan.PathSize(LocalPath)
        Return dvdspace.FolderSize + experspace.FolderSize < (DivaExperTracker.DVDMax * 1024 ^ 3)

    End Function

    Private ReadOnly Property NewDiscName As String
        Get
            Return String.Format("{0}_{1}_{2}", DivaExperTracker.CytName, DateYYYYMMDD, DateYYYYMMDD)
        End Get
    End Property

    ' dgp rev 11/4/2011 Is there sufficient DVD Disc space?
    Private Function EstablishDVDPath() As Boolean

        EstablishDVDPath = False

        Dim NewFlag As Boolean = False
        If DivaExperTracker.DiscExists Then
            If Not DVDDiscSpaceExists() Then
                RenameDVDPath()
            End If
        End If
        If System.IO.Directory.Exists(DVDExperPath) And OverWrite Then System.IO.Directory.Delete(DVDExperPath, True)
        EstablishDVDPath = Utility.Create_Tree(DVDExperPath)

    End Function

    ' dgp rev 11/4/2011 
    Private Function MoveExper2DVD() As Boolean

        MoveExper2DVD = False
        Dim item
        Dim target
        Dim name
        Dim errors = 0
        For Each item In System.IO.Directory.GetFiles(LocalPath)
            name = System.IO.Path.GetFileName(item)
            target = System.IO.Path.Combine(DVDExperPath, name)
            Try
                System.IO.File.Copy(item, target)
                RaiseEvent CopyEvent(name)
            Catch ex As Exception
                errors += 1
            End Try
        Next
        Try
            If System.IO.Directory.GetFiles(LocalPath).Count = System.IO.Directory.GetFiles(DVDExperPath).Count Then
                MoveExper2DVD = True
                mArchiveStatus = True
            End If
        Catch ex As Exception
            mArchiveStatus = False
            mMessage = ex.Message
        End Try

    End Function

    ' dgp rev 4/29/2011
    Public Function MoveExper() As Boolean

        MoveExper = False

        AddHandler Utility.CopyEvent, AddressOf Propragate_Copy
        AddHandler Utility.CopyErrorEvent, AddressOf Propragate_Error

        If EstablishDVDPath() Then
            If MoveExper2DVD() Then
            End If
        End If

    End Function

    Private mAssignedNCIUser = Nothing
    Private mAssignedNCIFlag As Boolean = False

    Public ReadOnly Property UserAssignedFlag As Boolean
        Get
            If mAssignedNCIUser Is Nothing Then ExtraInfo()
            Return mAssignedNCIFlag
        End Get
    End Property

    Public ReadOnly Property AssignedNCIUser As String
        Get
            If mAssignedNCIUser Is Nothing Then ExtraInfo()
            Return mAssignedNCIUser
        End Get
    End Property

    ' dgp rev 2/22/2012
    Public ReadOnly Property NormalExperDate As Date
        Get
            If mNormExperDate Is Nothing Then ExtraInfo()
            Return mNormExperDate
        End Get
    End Property


    ' dgp rev 8/29/2012 modify specific user keyword
    Public ReadOnly Property AddUser(key As String, newval As String) As Boolean
        Get
            Dim mDivaXMLLinqDoc = XDocument.Load(DivaXMLFile)
            Dim exper = (From item In mDivaXMLLinqDoc.Elements("bdfacs").Elements("experiment") Select item).ToList
            If exper.Count = 0 Then Return False
            Dim nci = (From item In mDivaXMLLinqDoc.Elements("bdfacs").Elements("experiment").Elements("NCI") Select item).ToList
            If nci.Count = 0 Then
                Dim newele As XElement = New XElement("NCI", New XAttribute(key, newval))
                exper(0).Add(newele)
            Else
                exper(0).Elements("NCI").Attributes(key).First.Value = newval
            End If
            mDivaXMLLinqDoc.Save(DivaXMLFile)
            mAssignedNCIUser = Nothing
            Return True
        End Get
    End Property



    ' dgp rev 5/12/2011 Extra Info from XML
    Private Function ExtraInfo() As Boolean

        ExtraInfo = False
        mSerialNumber = "X"
        mNormExperDate = Now()
        mXMLExperDate = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss")
        mExperName = Environment.GetEnvironmentVariable("Username")

        If Not ValidDivaXML Then Exit Function

        Try

            Dim mDivaXMLLinqDoc = XDocument.Load(DivaXMLFile)

            Dim attribute = mDivaXMLLinqDoc.Descendants("NCI").Attributes().SingleOrDefault(Function(xa) String.Equals(xa.Name.LocalName, "User", StringComparison.InvariantCultureIgnoreCase))

            'Dim nci = (From item In DivaXmlDoc.Descendants("NCI").Attributes("user") Select item).ToList
            If attribute Is Nothing Then
                mAssignedNCIFlag = False
                mAssignedNCIUser = ""
            Else
                mAssignedNCIFlag = True
                mAssignedNCIUser = attribute.Value
            End If

            Dim sn = (From cytometer In mDivaXMLLinqDoc.Descendants("data_instrument_serial_number") _
                          Select cytometer).First
            If sn IsNot Nothing Then mSerialNumber = sn.Value

            Dim dates = (From cytometer In mDivaXMLLinqDoc.Descendants("date") _
                          Select cytometer).First
            If dates IsNot Nothing Then
                Try
                    mXMLExperDate = dates.Value
                Catch ex As Exception
                    mXMLExperDate = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss")
                End Try
                Try
                    mNormExperDate = Convert.ToDateTime(mXMLExperDate)
                Catch ex As Exception
                    mNormExperDate = Now()
                End Try
                DivaLogger.Log_Info(String.Format("ExperDate {0}", mXMLExperDate))
                DivaLogger.Log_Info(String.Format("Converted to {0}", mNormExperDate))
            End If

            Dim names = (From cytometer In mDivaXMLLinqDoc.Descendants("experiment").Attributes("name")
                          Select cytometer).First
            If names IsNot Nothing Then
                mExperName = names.Value
            End If

            ExtraInfo = True
        Catch ex As Exception
            ExtraInfo = False

        End Try

    End Function

    ' dgp rev 2/22/2012
    Private mMessages As New ArrayList
    Public ReadOnly Property Messages As ArrayList
        Get
            Return mMessages
        End Get
    End Property

    ' dgp rev 2/22/2012
    Private mMissing As New ArrayList
    Public ReadOnly Property Missing As ArrayList
        Get
            Return mMissing
        End Get
    End Property

    ' dgp rev 2/22/2012
    Private mValidFCSFiles = Nothing
    Public ReadOnly Property ValidFCSFiles As ArrayList
        Get
            If mValidFCSFiles Is Nothing Then ValidFileScan()
            Return mValidFCSFiles
        End Get
    End Property

    ' dgp rev 2/22/2012
    Public ReadOnly Property MissingFCSFiles As ArrayList
        Get
            If mMissing Is Nothing Then ValidFileScan()
            Return mMissing
        End Get
    End Property

    Private Sub ValidFileScan()

        mValidFCSFiles = New ArrayList
        mMissing = New ArrayList
        If (DivaXMLFiles.Count = 0) Then Exit Sub
        If (RealFiles.Count = 0) Then Exit Sub

        Dim CopyReals As ArrayList = RealFiles

        For Each item In DivaXMLFiles
            If (CopyReals.Contains(item)) Then
                mValidFCSFiles.Add(item)
                ' remove valid files from list
                CopyReals.RemoveAt(CopyReals.IndexOf(item))
            Else
                ' add a missing entry if not found
                mMissing.Add(item)
            End If
        Next

    End Sub


    ' dgp rev 5/13/2011 
    Private mExperiment = Nothing
    Public ReadOnly Property Experiment As String
        Get
            If mExperiment Is Nothing Then
                mExperiment = ""
                If ValidDivaXML Then mExperiment = BDFacsNode("experiment").Attributes.GetNamedItem("name").Value
            End If
            Return mExperiment
        End Get
    End Property

    ' dgp rev 2/22/2012
    Public ReadOnly Property ValidDivaXML As Boolean
        Get
            If (BDFacsNode.Name.ToLower = "bdfacs") Then
                Return BDFacsNode("experiment") IsNot Nothing
            End If
            Return False
        End Get
    End Property
    ' dgp rev 4/29/2011 Validate Experiment XML and FCS files
    ' dgp rev 4/29/2011 Add a status member to record validation results
    Private Function Validate_Exp() As Boolean

        Validate_Exp = False
        Try
            ' exit if no valid XML experiment file
            If (ValidDivaXML) Then
                ' make sure no tubes are missing from XML and 
                ' that no actual FCS files are missing from path
                Validate_Exp = (ValidFCSFiles.Count > 0)
                If (Validate_Exp) Then
                    mMessages.Add("XML Validated")
                    mStatus = "XML Validated"
                Else
                    If (mMissing.Count > 0) Then
                        mMessages.Add("Missing FCS files")
                        mStatus = "Missing FCS files"
                    End If
                End If
            Else
                mMessages.Add("No XML experiment file")
                mStatus = "No XML experiment file"
            End If
        Catch ex As Exception
            Validate_Exp = False
        End Try
        Return Validate_Exp

    End Function

    ' dgp rev 11/2/2011 create new disc name
    Private Function CreateNewDisc() As String

        Dim first = DateYYYYMMDD
        Dim name = String.Format("{0}_{1}_{2}", DivaExperTracker.CytName, first, first)
        DivaExperTracker.DVDDisc = name
        Return name

    End Function

    Private mRenameDVD As Boolean = False
    Public ReadOnly Property RenameDVDFlag As Boolean
        Get
            Return mRenameDVD
        End Get
    End Property
    ' dgp rev 11/2/2011 
    Private Function CalculateDiscPath() As String

        Dim path
        Dim disc
        mRenameDVD = False
        If System.IO.Directory.Exists(DivaDVD.DVDRoot) Then
            path = System.IO.Path.Combine(DivaDVD.DVDRoot, DivaExperTracker.DVDDisc)
            If System.IO.Directory.Exists(path) Then
                Dim dvdspace = New DivaScan.PathSize(path)
                Dim experspace = New DivaScan.PathSize(LocalPath)
                If dvdspace.FolderSize + experspace.FolderSize < (DivaExperTracker.DVDMax * 1024) Then
                    mRenameDVD = False
                    Return path
                End If
            End If
        End If
        disc = CreateNewDisc()
        path = System.IO.Path.Combine(DivaDVD.DVDRoot, DivaExperTracker.DVDDisc)
        Utility.Create_Tree(path)
        Return path

    End Function

    ' dgp rev 5/13/2011 Local Experiment Path
    Private mLocalPath As String
    Public ReadOnly Property LocalPath As String
        Get
            Return mLocalPath
        End Get
    End Property

    Private mFileCount As Int16
    Public ReadOnly Property AllFileCount As Int16
        Get
            Return mFileCount
        End Get
    End Property

    ' dgp rev 4/29/2011 Create a new Diva Experiment Instance
    Public Sub New(ByVal path As String)

        If System.IO.Directory.Exists(path) Then
            mFileCount = System.IO.Directory.GetFiles(path).Count
            mLocalPath = path
            mValid_Exper = Validate_Exp()
            mAssignedNCIUser = Nothing
        End If

    End Sub

    ' dgp rev 6/22/2011 
    Private Sub Propragate_Copy(ByVal File As String)

        RaiseEvent CopyEvent(File)

    End Sub
    ' dgp rev 6/22/2011 
    Private Sub Propragate_Error(ByVal File As String)

        RaiseEvent CopyErrorEvent(File)

    End Sub

End Class
