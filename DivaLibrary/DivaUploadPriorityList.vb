Imports FCS_Classes
Imports HelperClasses

Public Class DivaUploadPriorityList

    Private mReadonlyInfo = Nothing
    Public ReadOnly Property ReadOnlyInfo() As ReadOnlyInfoClass
        Get
            If mReadonlyInfo Is Nothing Then mReadonlyInfo = New ReadOnlyInfoClass
            Return mReadonlyInfo
        End Get
    End Property

    Public Class ReadOnlyInfoClass

        ' mytodo 11/19/2014 uploadprioritylist.xml is handled here in UploadPriorityList class
        Private mRemoteAllUploadPriorityXmlFilesList = Nothing
        Public ReadOnly Property RemoteAllUploadPriorityXmlFilesList() As ArrayList
            Get
                If mRemoteAllUploadPriorityXmlFilesList Is Nothing Then
                    mRemoteAllUploadPriorityXmlFilesList = New ArrayList
                    Dim test
                    For Each path In ServerConfigLibrary.ServerPaths.ServerDatabaseList
                        test = System.IO.Path.Combine(path, UploadPriorityXmlFilename)
                        If System.IO.File.Exists(test) Then mRemoteAllUploadPriorityXmlFilesList.add(test)
                    Next
                End If
                Return mRemoteAllUploadPriorityXmlFilesList
            End Get
        End Property

        Private mMostRecentRemoteUploadPriorityXmlFile = Nothing
        Public ReadOnly Property MostRecentRemoteUploadPriorityXmlFile() As String
            Get
                ' 
                If mMostRecentRemoteUploadPriorityXmlFile Is Nothing Then
                    For Each file In RemoteAllUploadPriorityXmlFilesList
                        If mMostRecentRemoteUploadPriorityXmlFile Is Nothing Then
                            mMostRecentRemoteUploadPriorityXmlFile = file
                        Else
                            If System.IO.File.GetLastWriteTime(file) > System.IO.File.GetLastWriteTime(mMostRecentRemoteUploadPriorityXmlFile) Then mMostRecentRemoteUploadPriorityXmlFile = file
                        End If
                    Next
                End If
                Return mMostRecentRemoteUploadPriorityXmlFile
            End Get
        End Property

        Private mUploadPriorityXDoc = Nothing
        Private ReadOnly Property UploadPriorityXDoc As XDocument
            Get
                If mUploadPriorityXDoc Is Nothing Then
                    If System.IO.File.Exists(MostRecentRemoteUploadPriorityXmlFile) Then mUploadPriorityXDoc = XDocument.Load(MostRecentRemoteUploadPriorityXmlFile)
                End If
                Return mUploadPriorityXDoc
            End Get
        End Property

        Private mUploadPointElements = Nothing
        Private mMessage As String
        Private ReadOnly Property UploadPointElements As XElement
            Get
                If mUploadPointElements Is Nothing Then
                    If Not UploadPriorityXDoc Is Nothing Then
                        mUploadPointElements = UploadPriorityXDoc.Element("UploadPoints")
                    End If
                End If
                Return mUploadPointElements
            End Get
        End Property

        Private mXDocRemoteUploadPointsList As XDocument
        Public Function SaveRemoteUploadPriorityListXml() As Boolean

            SaveRemoteUploadPriorityListXml = True
            Dim NewElement As XElement = CreateUploadPointsElements()
            ' humm can this new up be done in a property?
            If NewElement IsNot Nothing Then
                mXDocRemoteUploadPointsList = New XDocument(NewElement)
                For Each path In RemoteDatabasePathList
                    If System.IO.Directory.Exists(path) Then
                        Try
                            Dim file = System.IO.Path.Combine(path, UploadPriorityXmlFilename)
                            mXDocRemoteUploadPointsList.Save(file)
                        Catch ex As Exception
                            SaveRemoteUploadPriorityListXml = False
                        End Try
                    End If
                Next
            End If

        End Function

        Private mMutableUploadPriorityList = Nothing
        Public Property MutableUploadPriorityList() As ArrayList
            Get
                If mMutableUploadPriorityList Is Nothing Then mMutableUploadPriorityList = FixedUploadPriorityList
                Return mMutableUploadPriorityList
            End Get
            Set(ByVal value As ArrayList)
                mMutableUploadPriorityList = value
            End Set
        End Property

        Private mShareMinimum As Integer = 40
        Public Property ShareMinimum() As Integer
            Get
                Return mShareMinimum
            End Get
            Set(ByVal value As Integer)
                mShareMinimum = value
            End Set
        End Property

        Private Function CreateUploadPointsElements() As XElement

            Try
                CreateUploadPointsElements =
                    New XElement("UploadPoints", New XElement("Minimum", ShareMinimum),
                        From sc In MutableUploadPriorityList
                        Select
                        ne = New XElement("UploadPoint", New XAttribute("Path", sc.ToString)))

            Catch ex As Exception
                mMessage = ex.Message
                CreateUploadPointsElements =
                    New XElement("UploadPoints",
                                      New XElement("Timestamp", New XAttribute("modified", DateTime.Now)),
                                      New XElement("Error", ex.Message))
            End Try

        End Function

        Private Sub ReadUploadPriorityList()

            mFixedUploadPriorityList = New ArrayList
            If UploadPointElements IsNot Nothing Then
                Dim list = From n In UploadPointElements.Elements("UploadPoint") Select n.FirstAttribute
                If Not list.Count = 0 Then
                    For Each item In list
                        mFixedUploadPriorityList.add(item.Value)
                    Next
                End If
                Dim min = From n In UploadPointElements.Elements("Minimum") Select n.Value
                If Not min.Count = 0 Then
                    Try
                        mShareMinimum = CInt(min.First)
                    Catch ex As Exception

                    End Try
                End If
            End If

        End Sub

        Private mFixedUploadPriorityList = Nothing
        Public ReadOnly Property FixedUploadPriorityList() As ArrayList
            Get
                If mFixedUploadPriorityList Is Nothing Then
                    If System.IO.File.Exists(MostRecentRemoteUploadPriorityXmlFile) Then ReadUploadPriorityList()
                End If
                Return mFixedUploadPriorityList
            End Get
        End Property

        Private mReady As Boolean
        Public ReadOnly Property Ready() As Boolean
            Get
                Return mReady
            End Get
        End Property

        Public Sub New()

            mReady = Not FixedUploadPriorityList Is Nothing

        End Sub

        Private Sub ScanRemoteDatabasePaths()

            mRemoteDatabasePathList = New ArrayList
            mRemoteDatabasePathsSize = New Hashtable
            For Each server In ServerConfigLibrary.ServersList.ActiveServerList
                For Each item In ServerConfigLibrary.SiteInfo.ServerInfo(server).ShareDeviceInfo
                    Try
                        Dim share = item.key
                        Dim val = item.Value.FreeSpace
                        Dim test = String.Format("\\{0}\{1}", server, share)
                        test = System.IO.Path.Combine(test, "Database")
                        If System.IO.Directory.Exists(test) Then
                            mRemoteDatabasePathsSize.Add(test, val)
                            mRemoteDatabasePathList.add(test)
                        End If
                    Catch ex As Exception

                    End Try
                Next
            Next

        End Sub

        Private mRemoteDatabasePathsSize = Nothing
        Public ReadOnly Property RemoteDatabasePathsSize() As Hashtable
            Get
                If mRemoteDatabasePathsSize Is Nothing Then ScanRemoteDatabasePaths()
                Return mRemoteDatabasePathsSize
            End Get
        End Property

        Private mRemoteDatabasePathList = Nothing
        Public ReadOnly Property RemoteDatabasePathList() As ArrayList
            Get
                If mRemoteDatabasePathList Is Nothing Then ScanRemoteDatabasePaths()
                Return mRemoteDatabasePathList
            End Get
        End Property

        Private mUploadPriorityXmlFilename = "UploadPriorityList.Xml"
        Public ReadOnly Property UploadPriorityXmlFilename As String
            Get
                Return mUploadPriorityXmlFilename
            End Get
        End Property

    End Class

    Private Sub ScanRemoteExperimentPaths()

        mRealRemoteExperimentPathsList = New ArrayList
        mRealRemoteExperimentPathsSize = New Hashtable
        For Each server In ServerConfigLibrary.ServersList.ActiveServerList
            For Each item In ServerConfigLibrary.SiteInfo.ServerInfo(server).ShareDeviceInfo
                Try
                    Dim share = item.key
                    Dim val = item.Value.FreeSpace
                    Dim test = String.Format("\\{0}\{1}", server, share)
                    test = System.IO.Path.Combine(test, "Experiments")
                    If System.IO.Directory.Exists(test) Then
                        mRealRemoteExperimentPathsSize.Add(test, val)
                        mRealRemoteExperimentPathsList.add(test)
                    End If
                Catch ex As Exception

                End Try
            Next
        Next

    End Sub

    Private mRealRemoteExperimentPathsList = Nothing
    Public ReadOnly Property RealRemoteExperimentPathsList() As ArrayList
        Get
            If mRealRemoteExperimentPathsList Is Nothing Then ScanRemoteExperimentPaths()
            Return mRealRemoteExperimentPathsList
        End Get
    End Property

    Private mRealRemoteExperimentPathsSize = Nothing
    Public ReadOnly Property RealRemoteExperimentPathsSize() As Hashtable
        Get
            If mRealRemoteExperimentPathsSize Is Nothing Then ScanRemoteExperimentPaths()
            Return mRealRemoteExperimentPathsSize
        End Get
    End Property

    Public Sub ClearForRescan()

        ScanRemoteExperimentPaths()

    End Sub

End Class
