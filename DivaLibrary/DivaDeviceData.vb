' Name:     
' Author:   Donald G Plugge
' Date:     12/5/2011
' Purpose:  
' 
Imports System.Threading
Imports FCS_Classes

Public Class DivaDeviceData

    Private Shared mScanArray As ArrayList
    Public Shared Property ScanArray() As ArrayList
        Get
            Return mScanArray
        End Get
        Set(ByVal value As ArrayList)
            mScanArray = value
        End Set
    End Property

    ' dgp rev 12/5/2011
    Public Shared Sub ScanDevice(ByVal drv As String)

        mScanArray = New ArrayList
        mScanArray.Add(drv)
        ScanArrayLauncher()

    End Sub

    ' dgp rev 12/5/2011
    Public Delegate Sub FCSEventHandler(ByVal path As String)
    Public Shared Event FCSEvent As FCSEventHandler
    Public Delegate Sub ExperEventHandler(ByVal path As String)
    Public Shared Event ExperEvent As ExperEventHandler
    Public Delegate Sub DoneEventHandler()
    Public Shared Event DoneEvent As DoneEventHandler
    Public Delegate Sub ExperNameEventHandler(ByVal name As String)
    Public Shared Event ExperNameEvent As ExperNameEventHandler
    Public Delegate Sub ExperNameDoneEventHandler(ByVal count As Integer)
    Public Shared Event ExperNameDoneEvent As ExperNameDoneEventHandler

    ' dgp rev 12/1/2011
    Private Shared mExperElement As XElement = Nothing
    Private Shared ReadOnly Property ExperElement As XElement
        Get
            Try
                mExperElement =
                    New XElement("Experiments",
                                      New XElement("Timestamp", New XAttribute("modified", DateTime.Now)),
                                      New XElement("Experiments",
                                        From sc In DivaExperList
                                        Select
                                            ne = New XElement("Path", sc.ToString)
                                    )
                                )

            Catch ex As Exception
                mExperElement =
                    New XElement("Experiments",
                                      New XElement("Timestamp", New XAttribute("modified", DateTime.Now)),
                                      New XElement("Error", ex.Message))
            End Try

            Return mExperElement
        End Get
    End Property

    ' dgp rev 12/1/2011
    Private Shared mDataPathsElement As XElement = Nothing
    Private Shared ReadOnly Property DataPathsElement As XElement
        Get
            Try
                mDataPathsElement =
                    New XElement("Data",
                                      New XElement("Experiments",
                                        From sc In DivaExperList
                                        Select
                                            ne = New XElement("Path", sc.ToString)
                                    ),
                                      New XElement("Runs",
                From sc In DivaFCSList
                Select
                    ne = New XElement("Path", sc.ToString)
                                    )
                                )

            Catch ex As Exception
                mDataPathsElement =
                    New XElement("Data",
                                      New XElement("Timestamp", New XAttribute("modified", DateTime.Now)),
                                      New XElement("Error", ex.Message))
            End Try

            Return mDataPathsElement
        End Get
    End Property

    ' dgp rev 12/8/2011
    Private Shared mCurExperPath = Nothing
    Public Shared Property CurExperPath As String
        Get
            Return mCurExperPath
        End Get
        Set(ByVal value As String)
            mCurExperPath = value
        End Set
    End Property

    ' dgp rev 12/7/2011 
    Public Shared ReadOnly Property AllExpers() As ArrayList
        Get
            AllExpers = New ArrayList
            Dim name
            If System.IO.Directory.Exists(LocalDatabasePath) Then
                For Each db In System.IO.Directory.GetFiles(LocalDatabasePath, "*.xml")
                    name = String.Format("{0}\:", System.IO.Path.GetFileNameWithoutExtension(db))
                    For Each path In CurExperiments(name)
                        AllExpers.Add(path)
                    Next
                Next
            End If
            Return AllExpers
        End Get
    End Property

    ' dgp rev 12/7/2011 
    Public Shared ReadOnly Property AllRuns() As ArrayList
        Get
            AllRuns = New ArrayList
            Dim name
            If System.IO.Directory.Exists(LocalDatabasePath) Then
                For Each db In System.IO.Directory.GetFiles(LocalDatabasePath, "*.xml")
                    name = String.Format("{0}\:", System.IO.Path.GetFileNameWithoutExtension(db))
                    For Each path In CurRuns(name)
                        AllRuns.Add(path)
                    Next
                Next
            End If
            Return AllRuns
        End Get
    End Property

    ' dgp rev 12/7/2011 
    Public Shared ReadOnly Property CurRuns(ByVal drv As String) As ArrayList
        Get
            Dim spec = System.IO.Path.Combine(LocalDatabasePath, String.Format("{0}.xml", drv.Substring(0, 1)))
            CurRuns = New ArrayList
            If System.IO.File.Exists(spec) Then
                Try
                    Dim XMLDoc = XDocument.Load(spec)
                    Dim q = (From c In XMLDoc.Descendants("Runs") From path In c.Elements("Path") Select path.Value).ToArray
                    If (q.Count > 1) Then
                        For Each item In q
                            CurRuns.Add(item)
                        Next
                    End If
                Catch ex As Exception

                End Try

            End If
            Return CurRuns
        End Get
    End Property

    ' dgp rev 12/8/2011
    Public Shared Sub NamesListLauncher()

        '        Dim objThread As New Thread(New ThreadStart(AddressOf NamesListThread))
        Dim objThread As New Thread(New ThreadStart(AddressOf OverviewThread))
        objThread.Name = "NamesListScan"
        objThread.Start()

    End Sub

    ' dgp rev 12/8/2011
    Private Shared mNamesList As ArrayList
    Public Shared ReadOnly Property NamesList As ArrayList
        Get
            Return mNamesList
        End Get
    End Property

    ' dgp rev 12/8/2011
    Private Shared Sub OverviewThread()

        If CalcOverview() Then

        End If
        RaiseEvent ExperNameDoneEvent(CalcNamesList.Count)

    End Sub

    ' dgp rev 12/8/2011
    Private Shared Sub NamesListThread()

        mNamesList = New ArrayList
        mNamesList = CalcNamesList()
        RaiseEvent ExperNameDoneEvent(CalcNamesList.Count)

    End Sub

    ' dgp rev 12/8/2011
    Private Shared Function CalcNamesList() As ArrayList

        CalcNamesList = New ArrayList
        Dim name = ""
        Dim XMLDoc As XDocument

        For Each exper In DivaDeviceData.AllExpers

            Dim spec = DivaDeviceData.Get_BDFacs_XML(exper)
            If spec IsNot Nothing Then
                Try
                    XMLDoc = XDocument.Load(spec)
                    '                    Dim q = From ident In XMLDoc.Elements("bdfacs") From curexper In ident.Elements("experiment") Select curexper.Attribute("name")
                    Dim q = From ident In XMLDoc.Elements("bdfacs") From curexper In ident.Elements("experiment") Select curexper
                    If q.Count > 0 Then
                        For Each item In q
                            If item.HasAttributes Then
                                name = item.Attributes.ToArray(0).Value
                                If Not CalcNamesList.Contains(name) Then CalcNamesList.Add(name)
                                RaiseEvent ExperNameEvent(name)
                            End If
                        Next
                    End If
                Catch ex As Exception

                End Try
            End If

        Next
        CalcNamesList.Sort()

    End Function

    ' dgp rev 12/14/2011 
    Private Shared Function ExtractInfo(ByVal item As XElement) As Hashtable


        ExtractInfo = New Hashtable
        Dim flag = False

        Dim queryssn = From n In item.Elements("specimen").Elements("tube").Elements("data_instrument_serial_number") Select n
        Try
            For Each r In queryssn
                ExtractInfo.Add("Machine", r.Value)
                flag = True
                Exit For
            Next

            If Not flag Then
                Dim query1 = From n In item.Descendants("keywords").Elements.Attributes("name") Where n.Value = "SERIAL NUMBER" Select n.Parent
                For Each r In query1
                    ExtractInfo.Add("Machine", r.Element("value").Value)
                    Exit For
                Next
            End If

        Catch ex As Exception

        End Try

        Try
            Dim query2 = From n In item.Attributes("name") Select n
            For Each r In query2
                ExtractInfo.Add("User", r.Value)
                Exit For
            Next

        Catch ex As Exception

        End Try


        Try
            Dim query3 = From n In item.Descendants("date") Select n
            For Each r In query3
                ExtractInfo.Add("DateString", Format(Convert.ToDateTime((r.Value)), "MMM-dd-yyyy"))
                ExtractInfo.Add("Date", Format(Convert.ToDateTime((r.Value)), "yyyyMMdd"))
                ExtractInfo.Add("Time", Format(Convert.ToDateTime((r.Value)), "hh:mm:ss"))
                ExtractInfo.Add("Year", Format(Convert.ToDateTime((r.Value)), "yyyy"))
                Exit For
            Next

        Catch ex As Exception

        End Try

        Try
            Dim query4 = From n In item.Descendants("specimen").Attributes("name") Select n
            For Each r In query4
                ExtractInfo.Add("Run", r.Value)
                Exit For
            Next
        Catch ex As Exception

        End Try


    End Function

    Private Shared mOverviewInfo As Hashtable

    ' dgp rev 12/1/2011
    Private Shared mPathElement As XElement = Nothing
    Private Shared ReadOnly Property PathElement(ByVal path) As XElement
        Get
            Dim ht As Hashtable = path.value
            Try
                mPathElement =
                    New XElement("Paths",
                                      New XElement("Timestamp", New XAttribute("modified", DateTime.Now)),
                                      New XElement("Path", path.Key),
                                      New XElement("Info",
                                        From sc In ht
                                        Select
                                            ne = New XElement(sc.key.ToString, sc.value.ToString)
                                    )
                                )

            Catch ex As Exception
                mPathElement =
                    New XElement("Paths",
                                      New XElement("Timestamp", New XAttribute("modified", DateTime.Now)),
                                      New XElement("Error", ex.Message))
            End Try

            Return mPathElement
        End Get
    End Property

    Private Shared mXDoc As XDocument = Nothing

    ' dgp rev 12/14/2011 
    Public Shared Function ReadOverview() As Boolean

        Dim spec
        Try
            mFilteredTree = Nothing
            If (System.Diagnostics.Debugger.IsAttached) Then
                If System.IO.Directory.Exists(LocalDatabasePath) Then
                    spec = System.IO.Path.Combine(LocalDatabasePath, "overview.xml")
                    mXDoc = XDocument.Load(spec)
                End If
            Else
                If System.IO.Directory.Exists(FlowServer.RemoteExperDatabasePath) Then
                    spec = System.IO.Path.Combine(FlowServer.RemoteExperDatabasePath, "overview.xml")
                    mXDoc = XDocument.Load(spec)
                End If
            End If
        Catch ex As Exception
            Return False
        End Try
        Return mXDoc IsNot Nothing

    End Function

    ' dgp rev 12/14/2011 
    Private Shared mMachineList
    Public Shared ReadOnly Property MachineList As Object
        Get
            If mMachineList Is Nothing Then
                Dim tree = New XElement("Experiments", From info In mXDoc.Descendants("Experiment")
                                                       Select info)
                mMachineList = (From info In tree.Elements
                                Select info.<Machine>.Value
                                Distinct).ToArray
            End If
            Return mMachineList
        End Get
    End Property

    ' dgp rev 12/14/2011 
    Private Shared mFilteredTree As XElement = Nothing
    Private Shared ReadOnly Property FilteredTree As XElement
        Get
            If mFilteredTree Is Nothing Then
                mFilteredTree = New XElement("Experiments", From info In mXDoc.Descendants("Experiment")
                                                            Select info)
            End If
            Return mFilteredTree
        End Get
    End Property


    ' dgp rev 11/8/2011 Filter the database entries
    Public Shared Sub FilterDatabase(ByVal Pair As DictionaryEntry)

        '        ClearLists()

        If mXDoc Is Nothing Then Exit Sub
        If mXDoc.Elements.Count = 0 Then Exit Sub
        Dim tmp = FilteredTree.Elements
        Dim results
        results = New XElement("Experiments", From info In tmp
                                              Where CStr(info.Element(XName.Get(Pair.Key))) = Pair.Value
                                              Select info)
        tmp = results.elements
        mFilteredTree = New XElement("Experiments", From info In tmp Select info)

    End Sub

    ' dgp rev 12/14/2011 
    Public Shared ReadOnly Property GetRuns As Object
        Get
            Dim results = (From info In FilteredTree.Descendants("Experiment")
                           Select info.Element("Run").Value).ToArray
            Return results
        End Get
    End Property

    Private Shared Property mSortOrder As Int16 = 0
    Public Shared Property SortOrder As Int16
        Get
            Return mSortOrder
        End Get
        Set(ByVal value As Int16)
            mSortOrder = value
        End Set
    End Property


    ' dgp rev 12/14/2011 
    Public Shared ReadOnly Property FilteredList As Object
        Get
            Dim results
            Select Case mSortOrder
                Case 1
                    results = (From info In FilteredTree.Descendants("Experiment")
                               Order By info.<User>.Value
                               Select info.<User>.Value, info.<Run>.Value, info.<DateString>.Value).ToArray
                Case 2
                    results = (From info In FilteredTree.Descendants("Experiment")
                               Order By info.<Run>.Value
                               Select info.<User>.Value, info.<Run>.Value, info.<DateString>.Value).ToArray
                Case Else
                    results = (From info In FilteredTree.Descendants("Experiment")
                               Order By info.<Date>.Value
                               Select info.<User>.Value, info.<Run>.Value, info.<DateString>.Value).ToArray
            End Select

            Return results
        End Get
    End Property



    ' dgp rev 12/13/2011
    Private Shared Function WriteOverview() As Boolean

        Dim branch As XElement
        WriteOverview = mOverviewInfo.Count > 0
        Dim path As DictionaryEntry
        mXDoc = Nothing

        For Each path In mOverviewInfo

            Dim ht As Hashtable = path.Value

            branch = New XElement("Experiment", New XAttribute("path", path.Key),
              From item In ht
              Select
                ne = New XElement(item.key.ToString, item.value.ToString))
            If mXDoc Is Nothing Then
                mXDoc = New XDocument
                mXDoc.Add(New XElement("Experiments", branch))
            Else
                Dim firstelement = mXDoc.Element("Experiments").Element("Experiment")
                firstelement.AddBeforeSelf(branch)
            End If

        Next
        If (System.Diagnostics.Debugger.IsAttached) Then
            If HelperClasses.Utility.Create_Tree(LocalDatabasePath) Then mXDoc.Save(System.IO.Path.Combine(LocalDatabasePath, "overview.xml"))
        Else
            If HelperClasses.Utility.Create_Tree(FlowServer.RemoteExperDatabasePath) Then mXDoc.Save(System.IO.Path.Combine(FlowServer.RemoteExperDatabasePath, "overview.xml"))
        End If

    End Function
    ' dgp rev 12/8/2011
    Private Shared Function CalcOverview() As Boolean

        Dim name = ""
        Dim XMLDoc As XDocument

        mOverviewInfo = New Hashtable
        mNamesList = New ArrayList
        For Each exper In DivaDeviceData.AllExpers

            Dim spec = DivaDeviceData.Get_BDFacs_XML(exper)
            If spec IsNot Nothing Then
                Try
                    XMLDoc = XDocument.Load(spec)
                    '                    Dim q = From ident In XMLDoc.Elements("bdfacs") From curexper In ident.Elements("experiment") Select curexper.Attribute("name")
                    Dim q = From ident In XMLDoc.Elements("bdfacs") From curexper In ident.Elements("experiment") Select curexper
                    If q.Count > 0 Then
                        For Each item In q
                            If item.HasAttributes Then
                                name = item.Attributes.ToArray(0).Value
                                If Not mOverviewInfo.Contains(name) Then mOverviewInfo.Add(spec, ExtractInfo(item))
                                If Not mNamesList.Contains(name) Then mNamesList.Add(name)
                                RaiseEvent ExperNameEvent(name)
                            End If
                        Next
                    End If
                Catch ex As Exception

                End Try
            End If

        Next
        mNamesList.Sort()
        Return WriteOverview()

    End Function

    ' dgp rev 12/7/2011 
    Public Shared ReadOnly Property CurExperiments(ByVal drv As String) As ArrayList
        Get
            Dim spec = System.IO.Path.Combine(LocalDatabasePath, String.Format("{0}.xml", drv.Substring(0, 1)))
            CurExperiments = New ArrayList
            If System.IO.File.Exists(spec) Then
                Try
                    Dim XMLDoc = XDocument.Load(spec)
                    Dim q = (From c In XMLDoc.Descendants("Experiments") From path In c.Elements("Path") Select path.Value)
                    If (q.Count > 1) Then
                        For Each item In q
                            CurExperiments.Add(item)
                        Next
                    End If
                Catch ex As Exception

                End Try

            End If
            Return CurExperiments
        End Get
    End Property

    ' dgp rev 12/7/2011 
    Public Shared ReadOnly Property CurDrive As String
        Get
            Return mScanArray(0)
        End Get
    End Property

    ' dgp rev 12/7/2011 
    Public Shared ReadOnly Property DriveStatus As ArrayList
        Get
            DriveStatus = New ArrayList
            If System.IO.Directory.Exists(LocalDatabasePath) Then
                If System.IO.Directory.GetFiles(LocalDatabasePath).Count > 0 Then
                    Dim test
                    For Each drv In HelperClasses.Utility.LocalDrives
                        test = System.IO.Path.Combine(LocalDatabasePath, String.Format("{0}.xml", drv.substring(0, 1)))
                        If System.IO.File.Exists(test) Then
                            Dim last = System.IO.File.GetLastWriteTime(test).ToString
                            DriveStatus.Add(last)
                        Else
                            DriveStatus.Add("Unscanned")
                        End If
                    Next
                End If
            End If
            Return DriveStatus
        End Get
    End Property

    ' dgp rev 12/7/2011 
    Public Shared ReadOnly Property GlobalDatabaseFile As String
        Get
            Return System.IO.Path.Combine(LocalDatabasePath, String.Format("{0}.xml", CurDrive.Substring(0, 1)))
        End Get
    End Property

    ' dgp rev 12/7/2011 
    Public Shared ReadOnly Property LocalDatabaseFile As String
        Get
            Return System.IO.Path.Combine(LocalDatabasePath, String.Format("{0}.xml", CurDrive.Substring(0, 1)))
        End Get
    End Property

    ' dgp rev 12/7/2011 
    Private Shared mLocalDatabasePath As String
    Public Shared ReadOnly Property LocalDatabasePath As String
        Get
            Return System.IO.Path.Combine(System.IO.Path.Combine(FlowStructure.FlowRoot, "Databases"), "Paths")
        End Get
    End Property

    ' dgp rev 12/7/2011 
    Private Shared ReadOnly Property ValidDatabasePath As Boolean
        Get
            If System.IO.Directory.Exists(LocalDatabasePath) Then Return True
            Return HelperClasses.Utility.Create_Tree(LocalDatabasePath)
        End Get
    End Property

    Private Shared mScanXmlDynamicSpec = Nothing
    Public Shared Property ScanXmlDynamicSpec() As String
        Get
            mScanXmlDynamicSpec = "tmp.xml"
            Dim compname = Environment.GetEnvironmentVariable("ComputerName")
            '                Dim remotepath = System.IO.Path.Combine(FlowServer.RemoteScanDatabasePath, compname)
            Dim remotepath = FlowServer.RemoteScanDatabasePath
            If HelperClasses.Utility.Create_Tree(remotepath) Then
                Dim tm = Format(Now, "hhmmss")
                Dim dt = Format(Now, "yyyyMMdd")
                If ScanModeState = ScanMode.Local Then
                    remotepath = System.IO.Path.Combine(remotepath, "Local")
                Else
                    remotepath = System.IO.Path.Combine(remotepath, "Shares")
                End If
                mScanXmlDynamicSpec = System.IO.Path.Combine(remotepath, String.Format("{0}-{1}-{2}.xml", dt, tm, compname))
            End If
            Return mScanXmlDynamicSpec
        End Get
        Set(value As String)
            mScanXmlDynamicSpec = value
        End Set
    End Property



    Private Shared mScanXmlFixedSpec = Nothing
    Public Shared Property ScanXmlFixedSpec() As String
        Get
            If mScanXmlFixedSpec Is Nothing Then
                mScanXmlFixedSpec = "tmp.xml"
                Dim compname = Environment.GetEnvironmentVariable("ComputerName")
                '                Dim remotepath = System.IO.Path.Combine(FlowServer.RemoteScanDatabasePath, compname)
                Dim remotepath = FlowServer.RemoteScanDatabasePath
                If HelperClasses.Utility.Create_Tree(remotepath) Then
                    Dim tm = Format(Now, "hhmmss")
                    Dim dt = Format(Now, "yyyyMMdd")
                    If ScanModeState = ScanMode.Local Then
                        remotepath = System.IO.Path.Combine(remotepath, "Local")
                    Else
                        remotepath = System.IO.Path.Combine(remotepath, "Shares")
                    End If
                    mScanXmlFixedSpec = System.IO.Path.Combine(remotepath, String.Format("{0}-{1}-{2}.xml", dt, tm, compname))
                End If
            End If
            Return mScanXmlFixedSpec
        End Get
        Set(value As String)
            mScanXmlFixedSpec = value
        End Set
    End Property


    Public Shared ReadOnly Property MyNewXmlDoc() As XDocument
        Get
            mMyLocalXmlDoc =
                New XDocument(
                    New XDeclaration("1.0", "utf-8", "yes"), New XElement("Experiments"))
            Return mMyLocalXmlDoc
        End Get
    End Property

    Private Shared mMyLocalXmlDoc As XDocument
    Public Shared ReadOnly Property MyLocalXmlDoc() As XDocument
        Get
            If System.IO.File.Exists(ScanXmlFixedSpec) Then
                mMyLocalXmlDoc = XDocument.Load(ScanXmlFixedSpec)
            Else
                mMyLocalXmlDoc =
                New XDocument(
                    New XDeclaration("1.0", "utf-8", "yes"), New XElement("Experiments"))
            End If
            Return mMyLocalXmlDoc
        End Get
    End Property

    Private Shared mMyArrayList As Hashtable
    Public Shared ReadOnly Property MyArrayList() As Hashtable
        Get
            mMyArrayList = New Hashtable
            mMyArrayList.Add("One", 1)
            mMyArrayList.Add("Two", 2)
            mMyArrayList.Add("Three", 3)
            Return mMyArrayList
        End Get
    End Property

    Private Shared mMyDate As DateTime
    Public Shared ReadOnly Property MyDate() As DateTime
        Get
            Return Now.TimeOfDay.ToString()
        End Get
    End Property


    Private Shared mMessage As String
    Private Shared mMyElement As XElement
    Private Shared ReadOnly Property MyElement As XElement
        Get
            Try
                mMyElement =
                    New XElement("Experiment",
                                      New XElement("Timestamp", New XAttribute("modified", DateTime.Now)),
                                      New XElement("Date", Now.TimeOfDay.ToString),
                                      New XElement("Unique", "Unique"),
                                      New XElement("Checksums",
                                        From sc In MyArrayList
                                        Select
                                            ne = New XElement("File", sc.Key.ToString, New XAttribute("id", sc.Value.ToString))
                                    )
                                )

            Catch ex As Exception
                mMessage = ex.Message
                mMyElement =
                    New XElement("Experiment",
                                      New XElement("Timestamp", New XAttribute("modified", DateTime.Now)),
                                      New XElement("Error", ex.Message),
                                      New XElement("Date", MyDate))
            End Try

            Return mMyElement
        End Get
    End Property

    Public Enum ScanMode
        Local = 0
        Share = 1
    End Enum

    Private Shared mScanModeState As ScanMode
    Public Shared Property ScanModeState() As ScanMode
        Get
            Return mScanModeState
        End Get
        Set(ByVal value As ScanMode)
            mScanModeState = value
        End Set
    End Property

    Private Shared mMyNewChild = Nothing
    Public Shared ReadOnly Property MyNewChild() As XElement
        Get
            If mMyNewChild Is Nothing Then mMyNewChild = MyNewXmlDoc.<Experiments>(0)
            Return mMyNewChild
        End Get
    End Property

    Public Shared Sub SaveMyNewChild()

        MyNewChild.Save(ScanXmlDynamicSpec)
        mMyNewChild = Nothing

    End Sub

    Private Shared mMyExistingChild = Nothing
    Public Shared Property MyExistingChild() As XElement
        Get
            If mMyExistingChild Is Nothing Then mMyExistingChild = MyLocalXmlDoc.<Experiments>
            Return mMyExistingChild
        End Get
        Set(ByVal value As XElement)
            mMyExistingChild = value
        End Set
    End Property



    Private Shared Sub MyAddChild(ele As XElement)

        Try
            MyNewChild.Add(ele)
        Catch ex As Exception

        End Try

    End Sub



    ' dgp rev 12/7/2011 
    Private Shared mMainTree As XElement
    ' dgp rev 10/19/2010
    Public Shared Function UpdateDatabaseXML() As Boolean

        UpdateDatabaseXML = False
        If ValidDatabasePath Then
            UpdateDatabaseXML = True
            Try
                mMainTree = New XElement("Device", DataPathsElement)
                mMainTree.Save(LocalDatabaseFile)
            Catch ex As Exception
                UpdateDatabaseXML = False
            End Try
        End If

    End Function

    Private mRootXElement As XElement

    Public Shared Sub ScanArrayLoop()

        For Each item In ScanArray
            ScanTree(item)
            SaveMyNewChild()
        Next

    End Sub

    ' dgp rev 12/6/2011
    Public Shared Sub ScanThread()

        mDivaExperList = New ArrayList
        mDivaFCSList = New ArrayList
        ScanArrayLoop()
        UpdateDatabaseXML()
        RaiseEvent DoneEvent()

    End Sub

    ' dgp rev 12/6/2011
    Public Shared Sub ScanArrayLauncher()

        Dim objThread As New Thread(New ThreadStart(AddressOf ScanThread))
        objThread.Name = "ScanDevice"
        objThread.Start()

    End Sub

    ' dgp rev 12/8/2011 is the XML file a BDFacs
    Public Shared Function Get_BDFacs_XML() As String

        If mCurExperPath Is Nothing Then Return Nothing
        Return Get_BDFacs_XML(mCurExperPath)

    End Function


    ' dgp rev 12/8/2011 is the XML file a BDFacs
    Public Shared Function Get_BDFacs_XML(ByVal path As String) As String

        Dim test = New System.Xml.XmlDocument
        Dim node As System.Xml.XmlNodeList
        If (System.IO.Directory.GetFiles(path, "*.xml").Count > 0) Then
            For Each spec In System.IO.Directory.GetFiles(path, "*.xml")
                Try
                    test.Load(spec)
                    node = test.SelectNodes("bdfacs")
                    If (node.Count > 0) Then Return spec
                Catch ex As Exception

                End Try
            Next
        End If
        Return Nothing

    End Function


    ' dgp rev 6/20/07 is the XML file a BDFacs
    Private Shared Function Chk_BDFacs(ByVal path As String) As Boolean

        Dim test = New System.Xml.XmlDocument
        Dim node As System.Xml.XmlNodeList
        If (System.IO.Directory.GetFiles(path, "*.xml").Count > 0) Then
            For Each spec In System.IO.Directory.GetFiles(path, "*.xml")
                Try
                    test.Load(spec)
                    node = test.SelectNodes("bdfacs")
                    If (node.Count > 0) Then Return True
                Catch ex As Exception

                End Try
            Next
        End If
        Return False

    End Function
    ' dgp rev 4/27/2010 recursive tree delete, replacement for system.io.directory.delete
    ' routine creates scan list, archived list and filtered list
    Public Shared Function ScanTree(ByVal path As String) As Boolean

        If path = "" Then Return False
        path = path.ToLower
        ScanTree = False
        If System.IO.Path.GetFileNameWithoutExtension(path).ToLower.Equals("dvd") Then Return False
        If System.IO.Path.GetFileNameWithoutExtension(path).ToLower.Equals("testexperiments") Then Return False

        Dim mFCSFlag As Boolean = False
        Dim mXMLFlag As Boolean = False

        Try
            'dgp rev 8/29/2010 does path exist
            If Not System.IO.Directory.Exists(path) Then Return False
            'dgp rev 8/29/2010 does path contain .fcs files

            If System.IO.Directory.GetFiles(path, "*.fcs").Count > 0 Then
                If (Chk_BDFacs(path)) Then
                    If Not mDivaExperList.Contains(path) Then
                        mDivaExperList.Add(path)
                        MyAddChild(New DivaXmlApi(path).ExperElement)
                    End If
                    RaiseEvent ExperEvent(path)
                Else
                    If Not mDivaFCSList.Contains(path) Then mDivaFCSList.Add(path)
                    RaiseEvent FCSEvent(path)
                End If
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
    ' dgp rev 12/6/2011
    Private Shared mDivaExperList As ArrayList
    Public Shared ReadOnly Property DivaExperList As ArrayList
        Get
            Return mDivaExperList
        End Get
    End Property

    ' dgp rev 12/6/2011
    Private Shared mDivaFCSList As ArrayList
    Public Shared ReadOnly Property DivaFCSList As ArrayList
        Get
            Return mDivaFCSList
        End Get
    End Property

    Private mUniqueUsers As ArrayList
    Public Property UniqueUsers() As ArrayList
        Get
            Return mUniqueUsers
        End Get
        Set(ByVal value As ArrayList)
            mUniqueUsers = value
        End Set
    End Property

End Class
