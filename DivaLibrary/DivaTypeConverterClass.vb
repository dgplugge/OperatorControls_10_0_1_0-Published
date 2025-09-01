Public Class DivaTypeConverterClass

    Public Class EndPoints

        Private mXmlFile As String
        Public ReadOnly Property XmlFile() As String
            Get
                Return mXmlFile
            End Get
        End Property

        Public Sub New(xmlfile As String)

            If System.IO.File.Exists(xmlfile) Then
                mXmlFile = xmlfile
            End If

        End Sub

        Private mEndPointDoc = Nothing
        Private ReadOnly Property EndPointDoc As XDocument
            Get
                If mEndPointDoc Is Nothing Then mEndPointDoc = XDocument.Load(XmlFile)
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

        Private Sub ReadEndPointsXml()

            mEndPointsArray = New ArrayList
            Dim list = From n In EndPointElements.Elements("EndPoint") Select n.FirstAttribute
            If Not list.Count = 0 Then
                For Each item In list
                    mEndPointsArray.add(item.Value)
                Next
            End If

        End Sub

        Private mEndPointsArray = Nothing
        Public ReadOnly Property EndPointsArray() As ArrayList
            Get
                If mEndPointsArray Is Nothing Then ReadEndPointsXml()
                Return mEndPointsArray
            End Get
        End Property

    End Class

    Public Class Overview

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

        Public Class ServerPathInfo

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

            Private mValid As Boolean = False
            Public ReadOnly Property Valid() As Boolean
                Get
                    Return mValid
                End Get
            End Property

            Public Sub New(path)

                Dim root = System.IO.Path.GetPathRoot(path)
                Dim arr = root.Split("\\")
                If arr.Count = 4 Then
                    mValid = True
                    mServer = arr(2)
                    mShare = arr(3)
                End If

            End Sub

        End Class

        Private mXMLDoc As XDocument
        Private Function ExperimentInfo(path As String) As Hashtable

            ExperimentInfo = New Hashtable
            Dim info = New ServerPathInfo(path)

            If info.Valid Then
                Dim spec = DivaDeviceData.Get_BDFacs_XML(path)
                If spec IsNot Nothing Then
                    Try
                        mXMLDoc = XDocument.Load(spec)
                        '                    Dim q = From ident In XMLDoc.Elements("bdfacs") From curexper In ident.Elements("experiment") Select curexper.Attribute("name")
                        Dim q = From ident In mXMLDoc.Elements("bdfacs") From curexper In ident.Elements("experiment") Select curexper
                        If q.Count > 0 Then
                            For Each item In q
                                If item.HasAttributes Then
                                    '                                    name = item.Attributes.ToArray(0).Value
                                    ExperimentInfo = ExtractInfo(item)
                                    '                                If Not mNamesList.Contains(name) Then mNamesList.Add(name)
                                    '                                RaiseEvent ExperNameEvent(name)
                                End If
                            Next
                        End If
                    Catch ex As Exception

                    End Try
                End If

                ExperimentInfo.Add("Path", path)
                ExperimentInfo.Add("Server", info.Server)
                ExperimentInfo.Add("Share", info.Share)
            End If

        End Function

        Private mEndPointArray As ArrayList
        Public ReadOnly Property EndPointArray() As ArrayList
            Get
                Return mEndPointArray
            End Get
        End Property

        Private Sub ScanDivaXmlFiles()

            mOverviewInfo = New Hashtable
            For Each path In EndPointArray

                If System.IO.Directory.Exists(path) Then mOverviewInfo.add(path, ExperimentInfo(path))

            Next

        End Sub

        Private mSearchMatch As String
        Private SearchRun = ""
        Private SearchUser = ""
        Public ReadOnly Property SearchMatch() As String
            Get
                Dim tree = New XElement("Experiments", From info In OverviewDocument.Descendants("Experiment") Select info)
                Dim tmp = (From info In tree.Elements
                           Select info Where info.<Run>.Value = SearchRun And info.<User>.Value = SearchUser).ToArray
                For Each item In tmp
                    mSearchMatch = System.IO.Path.GetDirectoryName(item.Attribute("path").Value)
                Next
                Return mSearchMatch
            End Get
        End Property

        ' dgp rev 11/26/2014
        Private Sub ExtractElements()

            mOverviewInfo = New Hashtable
            Dim tree = New XElement("Experiments", From branch In OverviewDocument.Elements("Experiments").Elements("Experiment") Select branch)
            Dim info = (From branch In tree.Elements
                        Select branch).ToArray
            Dim SingleHash As Hashtable
            Dim Key
            Dim SubElements

            For Each item In info
                Key = item.Attribute("path").Value
                SubElements = item.Elements
                SingleHash = New Hashtable
                For Each vals In SubElements
                    SingleHash.Add(vals.Name, vals.Value)
                Next
                mOverviewInfo.Add(Key, SingleHash)
            Next

        End Sub

        Private mOverviewInfo = Nothing
        Public ReadOnly Property OverviewInfo() As Hashtable
            Get
                If mOverviewInfo Is Nothing Then
                    If OverviewXmlFile IsNot Nothing Then
                        ExtractElements()
                    Else
                        ScanDivaXmlFiles()
                    End If
                End If
                Return mOverviewInfo
            End Get
        End Property

        Private mOverviewDocument = Nothing
        Public ReadOnly Property OverviewDocument() As XDocument
            Get
                If mOverviewDocument Is Nothing Then
                    If OverviewXmlFile IsNot Nothing Then
                        mOverviewDocument = XDocument.Load(OverviewXmlFile)
                    Else
                        BuildElement()
                    End If
                End If
                Return mOverviewDocument
            End Get
        End Property

        Private mOverviewXmlFile = Nothing
        Public ReadOnly Property OverviewXmlFile() As String
            Get
                Return mOverviewXmlFile
            End Get
        End Property

        Public Sub SaveOverviewXml(spec As String)

            OverviewDocument.Save(spec)

        End Sub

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

        Public Sub New(spec As String)

            If System.IO.File.Exists(spec) Then

                mOverviewXmlFile = spec

            End If

        End Sub

        Public Sub New(endpointarray As ArrayList)

            mEndPointArray = endpointarray

        End Sub

    End Class

    Private mDivaXmlFileList As ArrayList
    Public Property DivaXmlFileList() As ArrayList
        Get
            Return mDivaXmlFileList
        End Get
        Set(ByVal value As ArrayList)
            mDivaXmlFileList = value
        End Set
    End Property


End Class
