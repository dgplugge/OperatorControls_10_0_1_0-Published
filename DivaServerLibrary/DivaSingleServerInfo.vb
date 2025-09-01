Imports DivaLibrary

Public Class DivaSingleServerInfo

    Private mServer As String
    Public ReadOnly Property Server() As String
        Get
            Return mServer
        End Get
    End Property

    Private mShare As String
    Public ReadOnly Property Share() As String
        Get
            Return mShare
        End Get
    End Property

    Public Sub New(server As String, share As String)

        mServer = server
        mShare = share

    End Sub

    Public Sub New(path As String)

        Dim root = System.IO.Path.GetPathRoot(path)
        Dim arr = root.Split("\")
        If arr.Count = 4 Then
            mServer = arr(2)
            mShare = arr(3)
        End If

    End Sub

    Private mDivaOverviewXmlFile = Nothing
    Public ReadOnly Property DivaOverviewXmlFile() As String
        Get
            If System.IO.File.Exists(RemoteDivaOverviewXmlFile) Then
                mDivaOverviewXmlFile = RemoteDivaOverviewXmlFile
            Else
                If System.IO.File.Exists(RemoteDivaOverviewXmlFile) Then
                    Try
                        HelperClasses.Utility.Create_Tree(System.IO.Path.GetDirectoryName(RemoteDivaOverviewXmlFile))
                        System.IO.File.Copy(RemoteDivaOverviewXmlFile, RemoteDivaOverviewXmlFile)
                        mDivaOverviewXmlFile = RemoteDivaOverviewXmlFile
                    Catch ex As Exception

                    End Try
                End If
            End If
            Return mDivaOverviewXmlFile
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

    ' dgp rev 12/14/2011 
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

    ' dgp rev 12/13/2011
    Private Function BuildElement() As Boolean

        Dim branch As XElement
        BuildElement = OverviewInfo.Count > 0
        Dim path As DictionaryEntry

        For Each path In OverviewInfo

            Dim ht As Hashtable = path.Value

            branch = New XElement("Experiment", New XAttribute("path", path.Key),
              From item In ht
              Select
                ne = New XElement(item.key.ToString, item.value.ToString))
            If mOverviewDocument Is Nothing Then
                mOverviewDocument = New XDocument
                mOverviewDocument.Add(New XElement("Experiments", branch))
            Else
                Dim firstelement = mOverviewDocument.Element("Experiments").Element("Experiment")
                firstelement.AddBeforeSelf(branch)
            End If

        Next

    End Function

    Private mOverviewDocument = Nothing
    Public ReadOnly Property OverviewDocument() As XDocument
        Get
            If mOverviewDocument Is Nothing Then
                If DivaOverviewXmlFile IsNot Nothing Then
                    mOverviewDocument = XDocument.Load(DivaOverviewXmlFile)
                Else
                    BuildElement()
                End If
            End If
            Return mOverviewDocument
        End Get
    End Property

    Public Sub SaveOverviewInfo()

        OverviewDocument.Save(DivaOverviewXmlFile)

    End Sub

    Public ReadOnly Property RemoteRoot() As String
        Get
            Return String.Format("\\{0}\{1}\Experiments", Server, Share)
        End Get
    End Property

    Private mRemoteDivaOverview = Nothing
    Public ReadOnly Property RemoteDivaOverviewXmlFile() As String
        Get
            If mRemoteDivaOverview Is Nothing Then mRemoteDivaOverview = System.IO.Path.Combine(RemoteRoot, DivaConstaints.DivaOverviewXmlFilename)
            Return mRemoteDivaOverview
        End Get
    End Property

    Private mEndPointDoc = Nothing
    Private ReadOnly Property EndPointDoc As XDocument
        Get
            If mEndPointDoc Is Nothing Then
                If ActiveEndPointsXmlFileExists Then mEndPointDoc = XDocument.Load(ActiveEndPointsXmlfile)
            End If
            Return mEndPointDoc
        End Get
    End Property

    Private mEndPointElements As XElement
    Private ReadOnly Property EndPointElements As XElement
        Get
            If mEndPointElements Is Nothing Then
                If EndPointDoc IsNot Nothing Then
                    mEndPointElements = EndPointDoc.Element("EndPoints")
                End If
            End If
            Return mEndPointElements
        End Get
    End Property

    Private Sub ReadActiveEndPointsXml()

        mActiveEndPointsList = New ArrayList
        Dim list = From n In EndPointElements.Elements("EndPoint") Select n.FirstAttribute
        If Not list.Count = 0 Then
            For Each item In list
                mActiveEndPointsList.add(item.Value)
            Next
        End If

    End Sub

    Private mRemoteEndPointsXmlFile = Nothing
    Public ReadOnly Property RemoteEndPointsXmlFile() As String
        Get
            If mRemoteEndPointsXmlFile Is Nothing Then mRemoteEndPointsXmlFile = System.IO.Path.Combine(RemoteRoot, DivaConstaints.DivaEndPointsListXmlFilename)
            Return mRemoteEndPointsXmlFile
        End Get
    End Property

    Private mActiveEndPointsXmlFile = Nothing
    Public Property ActiveEndPointsXmlfile() As String
        Get
            If mActiveEndPointsXmlFile Is Nothing Then mActiveEndPointsXmlFile = RemoteEndPointsXmlFile
            Return mActiveEndPointsXmlFile
        End Get
        Set(ByVal value As String)
            mActiveEndPointsXmlfile = value
        End Set
    End Property

    Private mActiveEndPointsXmlFileExists As Boolean
    Public ReadOnly Property ActiveEndPointsXmlFileExists() As Boolean
        Get
            Return System.IO.File.Exists(ActiveEndPointsXmlfile)
        End Get
    End Property

    Private mActiveEndPointsList = Nothing
    Public ReadOnly Property ActiveEndPointsList() As ArrayList
        Get
            If mActiveEndPointsList Is Nothing Then
                If ActiveEndPointsXmlFileExists Then ReadActiveEndPointsXml()
            End If
            Return mActiveEndPointsList
        End Get
    End Property

End Class
