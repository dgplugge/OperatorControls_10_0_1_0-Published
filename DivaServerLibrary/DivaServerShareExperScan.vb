Imports DivaLibrary
Imports System.Threading

Public Class DivaServerShareExperScan

    Private mSingleServerInfo As DivaSingleServerInfo
    Public Property SingleServerInfo() As DivaSingleServerInfo
        Get
            Return mSingleServerInfo
        End Get
        Set(ByVal value As DivaSingleServerInfo)
            mSingleServerInfo = value
        End Set
    End Property

    Public Sub New(server As String, share As String)

        SingleServerInfo = New DivaSingleServerInfo(server, share)

    End Sub

    Public Sub New(path As String)

        SingleServerInfo = New DivaSingleServerInfo(path)

    End Sub

    ' dgp rev 12/4/2014 Real Remote End Points
    Private mRealRemoteEndPoints = Nothing
    Public ReadOnly Property RealRemoteEndPoints() As ArrayList
        Get
            If mRealRemoteEndPoints Is Nothing Then ScanRemoteEndPoints()
            Return mRealRemoteEndPoints
        End Get
    End Property


    ' dgp rev 12/4/2014
    Private Sub RecursiveEndPointScan(path As String)

        If System.IO.Directory.GetDirectories(path).Count = 0 Then
            mRealRemoteEndPoints.Add(path)
            RaiseEvent ScanFoundEvent(path)
        Else
            For Each item In System.IO.Directory.GetDirectories(path)
                RecursiveEndPointScan(item)
            Next
        End If

    End Sub

    Private mEndPointsToXDoc As XDocument
    Public ReadOnly Property EndPointsToXDoc() As XDocument
        Get
            CreateEndPointElements()
            mEndPointsToXDoc = New XDocument(EndPointElements)
            Return mEndPointsToXDoc
        End Get
    End Property

    Public Event ScanEndPointsDoneEvent()
    Public Event ScanOverviewDoneEvent()
    Public Event ScanFoundEvent(path As String)

    Public Sub LaunchScanRemoteOverview()

        Dim objThread As New Thread(New ThreadStart(AddressOf ScanOverviewInfo))
        objThread.Name = "Diva Scan"
        objThread.Start()

    End Sub

    Public Sub LaunchScanRemoteEndPoints()

        Dim objThread As New Thread(New ThreadStart(AddressOf ScanRemoteEndPoints))
        objThread.Name = "Diva Scan"
        objThread.Start()

    End Sub

    Public Event ScanBeginEvent()
    Public Event ScanProgressEvent(path As String)

    ' dgp rev 12/4/2014 One time scan of remote end points into arraylist 
    Public Sub ScanRemoteEndPoints()

        RaiseEvent ScanBeginEvent()
        mRealRemoteEndPoints = New ArrayList
        If System.IO.Directory.Exists(SingleServerInfo.RemoteRoot) Then RecursiveEndPointScan(SingleServerInfo.RemoteRoot)
        RaiseEvent ScanEndPointsDoneEvent()

    End Sub

    ' dgp rev 12/4/2014 End Points Doc loaded from xml file
    Private mEndPointDoc = Nothing
    Private ReadOnly Property EndPointDoc As XDocument
        Get
            If mEndPointDoc Is Nothing Then
                If SingleServerInfo.ActiveEndPointsXmlFileExists Then mEndPointDoc = XDocument.Load(SingleServerInfo.RemoteEndPointsXmlFile)
            End If
            Return mEndPointDoc
        End Get
    End Property

    ' dgp rev 12/4/2014 convert 
    Private Sub EndPointsXmlToArraylist()

        mRemoteEndPointsList = New ArrayList
        Dim list = From n In EndPointElements.Elements("EndPoint") Select n.FirstAttribute
        If Not list.Count = 0 Then
            For Each item In list
                mRemoteEndPointsList.add(item.Value)
            Next
        End If

    End Sub

    Private Sub EndPointsArraylistToXElement()

    End Sub

    Private mRemoteEndPointsList = Nothing
    Public ReadOnly Property RemoteEndPointsList() As ArrayList
        Get
            If mRemoteEndPointsList Is Nothing Then
                If SingleServerInfo.ActiveEndPointsXmlFileExists Then EndPointsXmlToArraylist()
            End If
            Return mRemoteEndPointsList
        End Get
    End Property

    Private mOverviewInfo = Nothing
    Public ReadOnly Property OverviewInfo() As Hashtable
        Get
            If mOverviewInfo Is Nothing Then
            End If
            Return mOverviewInfo
        End Get
    End Property

    ' dgp rev 12/14/2011 Extract Info from Diva Xml File
    Private Function ExtractInfo(ByVal item As XElement) As Hashtable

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

    Private mOverviewDocument = Nothing
    Public ReadOnly Property OverviewDocument() As XDocument
        Get
            If mOverviewDocument Is Nothing Then
                If SingleServerInfo.RemoteDivaOverviewXmlFile IsNot Nothing Then mOverviewDocument = XDocument.Load(SingleServerInfo.RemoteDivaOverviewXmlFile)
            End If
            Return mOverviewDocument
        End Get
    End Property

    Private Sub CreateEndPointElements()

        Try
            mEndPointElements =
                New XElement("EndPoints",
                    From sc In RealRemoteEndPoints
                    Select
                    ne = New XElement("EndPoint", New XAttribute("Path", sc.ToString))
                    )

        Catch ex As Exception
            Dim mMessage = ex.Message
            mEndPointElements =
                New XElement("EndPoints",
                                  New XElement("Timestamp", New XAttribute("modified", DateTime.Now)),
                                  New XElement("Error", ex.Message))
        End Try

    End Sub

    Private mOverviewInfoToXDoc = Nothing
    Public ReadOnly Property OverviewInfoToXDoc() As XDocument
        Get
            If mOverviewInfoToXDoc Is Nothing Then BuildXDocFromOverviewInfo()
            Return mOverviewInfoToXDoc
        End Get
    End Property

    Private Sub BuildXDocFromOverviewInfo()

        Dim branch As XElement
        Dim path As DictionaryEntry

        For Each path In OverviewInfo

            Dim ht As Hashtable = path.Value

            branch = New XElement("Experiment", New XAttribute("path", path.Key),
              From item In ht
              Select
                ne = New XElement(item.key.ToString, item.value.ToString))
            If mOverviewInfoToXDoc Is Nothing Then
                mOverviewInfoToXDoc = New XDocument
                mOverviewInfoToXDoc.Add(New XElement("Experiments", branch))
            Else
                Dim firstelement = mOverviewInfoToXDoc.Element("Experiments").Element("Experiment")
                firstelement.AddBeforeSelf(branch)
            End If

        Next

    End Sub

    Private mMessage As String
    Private mEndPointElements = Nothing
    Public ReadOnly Property EndPointElements As XElement
        Get
            If mEndPointElements Is Nothing Then
                If EndPointDoc IsNot Nothing Then mEndPointElements = EndPointDoc.Element("EndPoints")
            End If
            Return mEndPointElements
        End Get
    End Property

    Private mActiveEndPointsList As ArrayList
    Public Property ActiveEndPointsList() As ArrayList
        Get
            If mActiveEndPointsList Is Nothing Then mActiveEndPointsList = RemoteEndPointsList
            Return mActiveEndPointsList
        End Get
        Set(value As ArrayList)
            mActiveEndPointsList = value
        End Set
    End Property

    Public Sub ScanOverviewInfo()

        mOverviewInfo = New Hashtable
        If ActiveEndPointsList IsNot Nothing Then
            For Each exper In ActiveEndPointsList
                If System.IO.Directory.Exists(exper) Then
                    Dim spec = DivaDeviceData.Get_BDFacs_XML(exper)
                    If spec IsNot Nothing Then
                        Try
                            RaiseEvent ScanFoundEvent(spec)
                            Dim OriginalDivaXml As XDocument = XDocument.Load(spec)
                            Dim q = From ident In OriginalDivaXml.Elements("bdfacs") From curexper In ident.Elements("experiment") Select curexper
                            If q.Count > 0 Then
                                For Each item In q
                                    If item.HasAttributes Then If Not mOverviewInfo.Contains(spec) Then mOverviewInfo.Add(spec, ExtractInfo(item))
                                Next
                            End If
                        Catch ex As Exception
                        End Try
                    End If
                End If
            Next
        End If
        RaiseEvent ScanOverviewDoneEvent()

    End Sub



End Class
